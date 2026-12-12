#!/usr/bin/env python3
"""Append the approved R-reload hotfix to the existing 0.6.9.1 release.

Uses only the Python standard library and GH_TOKEN. --dry-run performs local
validation and read-only GitHub preflight, including checking any existing
hotfix assets. It does not upload files or update the release description.

This script never creates/moves tags, updates branches, deletes assets, replaces
assets, creates releases, or changes release metadata other than the body.
"""
from __future__ import annotations

import argparse
from dataclasses import dataclass
import hashlib
import json
import os
from pathlib import Path
import re
import sys
import urllib.error
import urllib.parse
import urllib.request


REPOSITORY = "AdriiSuizo/sa-delirium"
RELEASE_ID = 474500838
TAG = "v0.6.9.1"
TAG_COMMIT = "b704372ae91b63f56db23e3172b3a864710f60d9"
RELEASE_TITLE = "DeliriumPlus SA by AdriiSuizo · 0.6.9.1"
TARGET_COMMITISH = "main"
API_ROOT = "https://api.github.com"
RELEASE_PATH = f"/repos/{REPOSITORY}/releases/{RELEASE_ID}"
RELEASE_URL = f"https://github.com/{REPOSITORY}/releases/tag/{TAG}"
HERE = Path(__file__).resolve().parent

ORIGINAL_BODY_SHA256 = "e6cbc361c2d39e1e6b7356d831583fa745dd3cf7e1c3d03f380d70fc0fbde492"
PREPARED_BODY_SHA256 = "ddd902d595b1195cae2a9452cd89b3ad01c1b653cc0572d89af1c550cd3540da"
CHECKSUM_NAME = "SHA256SUMS-Reload-R-Hotfix1.txt"


class PublishError(RuntimeError):
    pass


def require(condition: bool, message: str) -> None:
    if not condition:
        raise PublishError(message)


def sha256(data: bytes) -> str:
    return hashlib.sha256(data).hexdigest()


def emit(event: str, **fields) -> None:
    print(json.dumps({"event": event, **fields}, ensure_ascii=False), flush=True)


@dataclass(frozen=True)
class Asset:
    name: str
    size: int
    sha256: str
    id: int | None = None


ORIGINAL_ASSETS = (
    Asset("DeliriumPlus-SA-by-AdriiSuizo-0.6.9.1-Setup.exe", 61606400,
          "52096d8ce64f944364a02c78579a26bcc8e1f5cf965c6abe0a8d667092490025", 852911773),
    Asset("DeliriumPlus-SA-by-AdriiSuizo-0.6.9.1-Source.zip", 22339591,
          "b32ae085b6ef5fe51ea2a176bc9d3c6b1321401a3257ae29de13112106ccbfe4", 852911774),
    Asset("DeliriumPlus-SA-By-AdriiSuizo.Modloader.extras.rar", 36903865,
          "5935f73ac39130996ac1af6629362c1481a64889ebf04a9803a1148f84a0359a", 852911776),
    Asset("SHA256SUMS.txt", 346,
          "e16ab8609fd365fb1170ebbb9779c6175c8a48ee1adde431fc3f880d509fde63", 852911775),
)

NEW_ASSETS = (
    Asset("DeliriumPlus-SA-0.6.9.1-Reload-R-Hotfix1.zip", 10310235,
          "7d49bdeda48a89bb379cf3568f15daa22d97c490ad4a469a6926a46d041d861d"),
    Asset("DeliriumPlus-SA-0.6.9.1-Reload-R-Hotfix1-Source.zip", 22373834,
          "fa5de1c383b73a008ac3e481935315d0a0c42c345a1c1d31a632158edf51feff"),
    Asset(CHECKSUM_NAME, 229,
          "4828f071115e8602d1be4545d99ef5f2e2719a9f1429c6adc12e50259ad8eac5"),
)


@dataclass(frozen=True)
class Inputs:
    original_body: str
    prepared_body: str
    payloads: dict[str, bytes]


def checked_file(path: Path, expected_sha256: str, expected_size: int | None = None) -> bytes:
    require(path.is_file() and not path.is_symlink(), f"Expected a regular local file: {path}")
    data = path.read_bytes()
    if expected_size is not None:
        require(len(data) == expected_size, f"Unexpected local file size: {path.name}")
    require(sha256(data) == expected_sha256, f"Unexpected local SHA-256: {path.name}")
    return data


def load_inputs(dist: Path, publish_dir: Path = HERE) -> Inputs:
    original = checked_file(publish_dir / "release-original-body.md", ORIGINAL_BODY_SHA256)
    prepared = checked_file(publish_dir / "release-body.md", PREPARED_BODY_SHA256)
    payloads = {}
    for spec in NEW_ASSETS:
        # The publish checksum file deliberately lists only the two public ZIPs.
        # The similarly named dist file is a broader local validation manifest.
        path = (publish_dir if spec.name == CHECKSUM_NAME else dist) / spec.name
        payloads[spec.name] = checked_file(path, spec.sha256, spec.size)
    expected_checksums = "".join(f"{spec.sha256}  {spec.name}\n" for spec in NEW_ASSETS[:2]).encode("ascii")
    require(payloads[CHECKSUM_NAME] == expected_checksums,
            "The publication checksum file must contain exactly the two approved ZIPs")
    return Inputs(original.decode("utf-8"), prepared.decode("utf-8"), payloads)


class SafeRedirects(urllib.request.HTTPRedirectHandler):
    def redirect_request(self, request, fp, code, message, headers, new_url):
        destination = urllib.parse.urlsplit(new_url)
        require(destination.scheme == "https" and not destination.username and not destination.password,
                "Refusing an insecure asset redirect")
        redirected = super().redirect_request(request, fp, code, message, headers, new_url)
        if redirected is not None:
            previous = urllib.parse.urlsplit(request.full_url)
            if (previous.scheme, previous.netloc) != (destination.scheme, destination.netloc):
                # GitHub serves binary assets from a separate CDN. Never forward
                # the Actions token to that host or to any subsequent redirect.
                redirected.remove_header("Authorization")
        return redirected


class GitHub:
    def __init__(self, token: str):
        require(bool(token.strip()), "GH_TOKEN is required")
        self.token = token.strip()
        self.opener = urllib.request.build_opener(SafeRedirects())

    def error_detail(self, error: urllib.error.HTTPError) -> str:
        """Return only bounded, sanitized public JSON diagnostics, never headers."""
        try:
            payload = json.loads(error.read(65536).decode("utf-8"))
        except (OSError, ValueError, UnicodeError):
            return ""
        if not isinstance(payload, dict):
            return ""
        fields = []
        message = payload.get("message")
        if isinstance(message, str):
            fields.append("message=" + message)
        documentation = payload.get("documentation_url")
        if isinstance(documentation, str):
            try:
                url = urllib.parse.urlsplit(documentation)
                if url.scheme == "https" and url.hostname == "docs.github.com" and not url.username and not url.password:
                    # Queries/fragments are unnecessary for the diagnostic and
                    # might contain request data. Keep only the official path.
                    fields.append("documentation_url=" + urllib.parse.urlunsplit(
                        (url.scheme, url.netloc, url.path, "", "")))
            except ValueError:
                pass
        detail = " | ".join(fields).replace(self.token, "[REDACTED]")
        detail = re.sub(r"(?i)Bearer\s+[^\s\"'<>]+", "Bearer [REDACTED]", detail)
        detail = re.sub(r"\b(?:gh[pousr]_[A-Za-z0-9_]+|github_pat_[A-Za-z0-9_]+)", "[REDACTED]", detail)
        detail = " ".join("".join(char if char.isprintable() else " " for char in detail).split())
        return detail[:400]

    def request(self, method: str, url: str, data: bytes | None = None,
                content_type: str | None = None, accept: str = "application/vnd.github+json",
                extra_headers: dict[str, str] | None = None):
        parsed = urllib.parse.urlsplit(url)
        require(parsed.scheme == "https" and parsed.netloc in {"api.github.com", "uploads.github.com"},
                "Initial requests must target the official GitHub API")
        require(parsed.path.startswith(f"/repos/{REPOSITORY}/"), "Unexpected repository endpoint")
        headers = {
            "Authorization": f"Bearer {self.token}",
            "Accept": accept,
            "X-GitHub-Api-Version": "2022-11-28",
            "User-Agent": "sa-delirium-0691-approved-reload-hotfix",
            "Cache-Control": "no-cache",
        }
        if content_type:
            headers["Content-Type"] = content_type
        if extra_headers:
            headers.update(extra_headers)
        request = urllib.request.Request(url, data=data, headers=headers, method=method)
        try:
            return self.opener.open(request, timeout=180)
        except urllib.error.HTTPError as error:
            detail = self.error_detail(error)
            diagnostic = f"; {detail}" if detail else ""
            # A rerun safely verifies any completed partial upload. Only the
            # sanitized message/docs fields are reported, never raw responses.
            raise PublishError(f"GitHub {method} {parsed.path} failed: HTTP {error.code}{diagnostic}; "
                               "no asset will be deleted or replaced") from None
        except urllib.error.URLError as error:
            raise PublishError(f"GitHub {method} {parsed.path} could not complete: "
                               f"{type(error.reason).__name__}; rerun to verify any completed upload") from None

    def get_json(self, path: str):
        with self.request("GET", API_ROOT + path) as response:
            return json.load(response), response.headers.get("ETag")

    def download_hash(self, asset_id: int) -> tuple[int, str]:
        path = f"/repos/{REPOSITORY}/releases/assets/{asset_id}"
        digest = hashlib.sha256()
        size = 0
        with self.request("GET", API_ROOT + path, accept="application/octet-stream") as response:
            require("json" not in response.headers.get("Content-Type", "").lower(),
                    f"GitHub returned metadata instead of asset bytes for asset {asset_id}")
            while block := response.read(1024 * 1024):
                digest.update(block)
                size += len(block)
        return size, digest.hexdigest()

    def upload(self, spec: Asset, data: bytes) -> dict:
        require(spec in NEW_ASSETS, "Only the three approved hotfix assets may be uploaded")
        require(len(data) == spec.size and sha256(data) == spec.sha256, "Upload bytes changed after validation")
        query = urllib.parse.urlencode({"name": spec.name})
        url = f"https://uploads.github.com{RELEASE_PATH}/assets?{query}"
        content_type = "application/zip" if spec.name.endswith(".zip") else "text/plain; charset=utf-8"
        with self.request("POST", url, data, content_type) as response:
            return json.load(response)

    def patch_body(self, body: str, _etag: str | None) -> dict:
        require(sha256(body.encode("utf-8")) == PREPARED_BODY_SHA256,
                "Only the reviewed release body may be published")
        data = json.dumps({"body": body}, ensure_ascii=False).encode("utf-8")
        # GitHub does not support conditional PATCH for this endpoint, so no
        # If-Match header is sent. The immediately preceding preflight and the
        # workflow's serialization reduce conflicts; they are not an atomic
        # compare-and-swap against edits made outside this workflow.
        # https://docs.github.com/en/rest/using-the-rest-api/best-practices-for-using-the-rest-api
        with self.request("PATCH", API_ROOT + RELEASE_PATH, data, "application/json") as response:
            return json.load(response)


def verify_asset(github: GitHub, observed: dict, expected: Asset, download: bool = False) -> None:
    asset_id = observed.get("id")
    require(type(asset_id) is int and asset_id > 0, f"Invalid asset ID: {expected.name}")
    if expected.id is not None:
        require(asset_id == expected.id, f"Original asset ID changed: {expected.name}")
    require(observed.get("name") == expected.name, f"Asset name changed: {expected.name}")
    require(observed.get("size") == expected.size, f"Remote asset size differs: {expected.name}")
    require(observed.get("state") == "uploaded", f"Remote asset upload is incomplete: {expected.name}")
    reported_digest = observed.get("digest")
    if reported_digest:
        require(reported_digest == "sha256:" + expected.sha256,
                f"Remote asset SHA-256 differs: {expected.name}")
    if download or not reported_digest:
        size, digest = github.download_hash(asset_id)
        require(size == expected.size and digest == expected.sha256,
                f"Downloaded asset bytes differ: {expected.name}")


def preflight(github: GitHub, inputs: Inputs):
    release, etag = github.get_json(RELEASE_PATH)
    require(release.get("id") == RELEASE_ID, "Unexpected release ID")
    require(release.get("tag_name") == TAG, "Release tag changed")
    require(release.get("name") == RELEASE_TITLE, "Release title changed")
    require(release.get("target_commitish") == TARGET_COMMITISH, "Release target_commitish changed")
    require(release.get("draft") is False and release.get("prerelease") is False,
            "Release draft/prerelease state changed")
    require(release.get("body") in {inputs.original_body, inputs.prepared_body},
            "The release description changed concurrently; refusing to overwrite it")
    tag, _ = github.get_json(f"/repos/{REPOSITORY}/git/ref/tags/{TAG}")
    require(tag.get("ref") == f"refs/tags/{TAG}", "Unexpected tag reference")
    require(tag.get("object", {}).get("type") == "commit" and
            tag.get("object", {}).get("sha") == TAG_COMMIT, "The original tag commit changed")
    assets = release.get("assets")
    require(isinstance(assets, list), "Release assets are missing")
    by_name = {}
    by_id = {}
    for asset in assets:
        require(isinstance(asset, dict), "Malformed release asset metadata")
        name, asset_id = asset.get("name"), asset.get("id")
        require(isinstance(name, str) and name not in by_name, "Duplicate or invalid asset name")
        require(type(asset_id) is int and asset_id not in by_id, "Duplicate or invalid asset ID")
        by_name[name], by_id[asset_id] = asset, asset
    for expected in ORIGINAL_ASSETS:
        require(expected.id in by_id, f"Original asset is missing: {expected.name}")
        verify_asset(github, by_id[expected.id], expected)
    for expected in NEW_ASSETS:
        if expected.name in by_name:
            verify_asset(github, by_name[expected.name], expected)
    return release, etag, by_name


def publish(github: GitHub, inputs: Inputs, dry_run: bool = False) -> dict:
    _, _, assets = preflight(github, inputs)
    existing = []
    missing = []
    for expected in NEW_ASSETS:
        if expected.name in assets:
            # A matching name alone is never enough for idempotence.
            verify_asset(github, assets[expected.name], expected, download=True)
            existing.append(expected.name)
        else:
            missing.append(expected.name)
    emit("preflight_passed", release=RELEASE_URL, original_assets_verified=len(ORIGINAL_ASSETS),
         existing_hotfix_assets=existing, missing_hotfix_assets=missing, dry_run=dry_run)
    if dry_run:
        return {"status": "dry_run_passed", "mutations": 0, "would_upload": missing,
                "release": RELEASE_URL}

    for expected in NEW_ASSETS:
        # Recheck before every upload. A concurrent upload with this exact name
        # is reused only if its bytes match; a conflicting file is never replaced.
        _, _, assets = preflight(github, inputs)
        if expected.name in assets:
            verify_asset(github, assets[expected.name], expected, download=True)
            emit("asset_already_present", name=expected.name, sha256=expected.sha256)
            continue
        uploaded = github.upload(expected, inputs.payloads[expected.name])
        verify_asset(github, uploaded, expected, download=True)
        emit("asset_uploaded_and_verified", name=expected.name, id=uploaded["id"],
             bytes=expected.size, sha256=expected.sha256)

    # Verify all uploaded bytes before considering the description update.
    _, _, assets = preflight(github, inputs)
    verified_ids = {}
    for expected in NEW_ASSETS:
        require(expected.name in assets, f"Hotfix asset is missing after upload: {expected.name}")
        verify_asset(github, assets[expected.name], expected, download=True)
        verified_ids[expected.name] = assets[expected.name]["id"]

    # Fresh body, original assets and fixed tag checks immediately precede PATCH.
    # This detects concurrent edits during uploads/download verification.
    release, etag, assets = preflight(github, inputs)
    for expected in NEW_ASSETS:
        require(expected.name in assets and assets[expected.name]["id"] == verified_ids[expected.name],
                f"Hotfix asset changed concurrently: {expected.name}")
    if release["body"] == inputs.prepared_body:
        emit("release_body_already_current")
    else:
        updated = github.patch_body(inputs.prepared_body, etag)
        require(updated.get("body") == inputs.prepared_body, "GitHub did not return the expected release body")
        emit("release_body_updated")

    release, _, assets = preflight(github, inputs)
    require(release["body"] == inputs.prepared_body, "Final release body verification failed")
    for expected in NEW_ASSETS:
        require(expected.name in assets and assets[expected.name]["id"] == verified_ids[expected.name],
                f"Final hotfix asset verification failed: {expected.name}")
    return {"status": "published_and_verified", "release": RELEASE_URL,
            "tag_commit": TAG_COMMIT, "original_assets_preserved": len(ORIGINAL_ASSETS),
            "assets": [{"name": spec.name, "id": verified_ids[spec.name], "bytes": spec.size,
                        "sha256": spec.sha256,
                        "url": f"https://github.com/{REPOSITORY}/releases/download/{TAG}/{spec.name}"}
                       for spec in NEW_ASSETS],
            "body_sha256": PREPARED_BODY_SHA256,
            "gameplay_validation": "pending; no in-game or physical-controller test is claimed"}


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--dist", type=Path, default=HERE.parent / "dist",
                        help="Folder containing the two exact approved ZIPs")
    parser.add_argument("--dry-run", action="store_true",
                        help="Validate local files and read-only remote state without publishing")
    args = parser.parse_args()
    try:
        inputs = load_inputs(args.dist)
        emit("local_files_verified", assets=[spec.name for spec in NEW_ASSETS])
        github = GitHub(os.environ.get("GH_TOKEN", ""))
        result = publish(github, inputs, dry_run=args.dry_run)
        emit("result", **result)
        return 0
    except (PublishError, OSError, UnicodeError, ValueError) as error:
        emit("publication_stopped", error=str(error),
             note="No existing asset, branch or tag is deleted or replaced by this script")
        return 1


if __name__ == "__main__":
    raise SystemExit(main())
