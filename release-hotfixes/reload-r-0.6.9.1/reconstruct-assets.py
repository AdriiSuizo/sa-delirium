"""Reconstruct the reviewed ZIPs byte for byte from public v0.6.9.1 assets.

Only Python's standard library is needed on the GitHub-hosted runner. No game
code is executed. The small transfer contains lossless binary ZIP differences.
"""
from pathlib import Path
import argparse
import bz2
import hashlib
import io
import json
import struct
import urllib.request
import zipfile
import zlib

HERE = Path(__file__).resolve().parent
BASE_URL = 'https://github.com/AdriiSuizo/sa-delirium/releases/download/v0.6.9.1/'

def require(condition, message):
    if not condition:
        raise RuntimeError(message)

def sha256(data):
    return hashlib.sha256(data).hexdigest()

def verify(data, spec, label):
    require(len(data) == spec['size'], f'{label}: size mismatch')
    require(sha256(data) == spec['sha256'], f'{label}: SHA256 mismatch')

def signed_offset(data):
    require(len(data) == 8, 'Invalid BSDIFF integer')
    value = int.from_bytes(data, 'little')
    return -(value & ((1 << 63) - 1)) if value >> 63 else value

def apply_delta(old, delta):
    require(delta[:8] == b'BSDIFF40', 'Invalid BSDIFF signature')
    ctrl_size = signed_offset(delta[8:16])
    diff_size = signed_offset(delta[16:24])
    output_size = signed_offset(delta[24:32])
    require(ctrl_size >= 0 and diff_size >= 0 and 0 <= output_size <= 100_000_000, 'Invalid BSDIFF sizes')
    require(32 + ctrl_size + diff_size <= len(delta), 'Truncated BSDIFF')
    control = bz2.decompress(delta[32:32+ctrl_size])
    diff = bz2.decompress(delta[32+ctrl_size:32+ctrl_size+diff_size])
    extra = bz2.decompress(delta[32+ctrl_size+diff_size:])
    output = bytearray(output_size)
    old_pos = new_pos = ctrl_pos = diff_pos = extra_pos = 0
    while new_pos < output_size:
        require(ctrl_pos + 24 <= len(control), 'Truncated BSDIFF control stream')
        x, y, z = (signed_offset(control[ctrl_pos+i:ctrl_pos+i+8]) for i in (0, 8, 16))
        ctrl_pos += 24
        require(x >= 0 and y >= 0 and x + y > 0 and new_pos + x + y <= output_size, 'Invalid BSDIFF control')
        require(diff_pos + x <= len(diff) and extra_pos + y <= len(extra), 'Truncated BSDIFF data')
        block = bytearray(diff[diff_pos:diff_pos+x])
        lo, hi = max(0, -old_pos), min(x, len(old)-old_pos)
        if hi > lo:
            block[lo:hi] = bytes((a+b) & 255 for a, b in zip(block[lo:hi], old[old_pos+lo:old_pos+hi]))
        output[new_pos:new_pos+x] = block
        new_pos += x
        old_pos += x
        diff_pos += x
        output[new_pos:new_pos+y] = extra[extra_pos:extra_pos+y]
        new_pos += y
        extra_pos += y
        old_pos += z
    require(ctrl_pos == len(control) and diff_pos == len(diff) and extra_pos == len(extra), 'Unexpected trailing BSDIFF data')
    return bytes(output)

def download(spec, directory):
    path = directory / spec['name']
    if not path.exists():
        request = urllib.request.Request(BASE_URL + spec['name'], headers={'User-Agent': 'sa-delirium-reload-hotfix-publisher'})
        with urllib.request.urlopen(request, timeout=120) as response:
            data = response.read()
        verify(data, spec, spec['name'])
        path.write_bytes(data)
    data = path.read_bytes()
    verify(data, spec, spec['name'])
    print('Verified original:', spec['name'], spec['sha256'])
    return data

def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--originals', type=Path, default=HERE / 'originals')
    parser.add_argument('--dist', type=Path, default=HERE / 'dist')
    args = parser.parse_args()
    args.originals.mkdir(parents=True, exist_ok=True)
    args.dist.mkdir(parents=True, exist_ok=True)
    manifest = json.loads((HERE / 'transfer-manifest.json').read_text())
    transfer = (HERE / 'transfer.zip').read_bytes()
    require(sha256(transfer) == manifest['transfer_sha256'], 'Transfer payload hash mismatch')
    with zipfile.ZipFile(io.BytesIO(transfer)) as archive:
        require(set(archive.namelist()) == set(manifest['pieces']), 'Unexpected transfer members')
        pieces = {name: archive.read(name) for name in archive.namelist()}
    for name, data in pieces.items():
        verify(data, manifest['pieces'][name], name)
    setup = download(manifest['setup'], args.originals)
    source = download(manifest['source'], args.originals)
    start = manifest['embedded_zip_offset']
    original_zip = setup[start:start+manifest['embedded_zip_size']]
    with zipfile.ZipFile(io.BytesIO(original_zip)) as archive:
        info = archive.getinfo(manifest['embedded_member'])
        require(info.compress_type == zipfile.ZIP_DEFLATED, 'Unexpected original compression')
        header = info.header_offset
        require(original_zip[header:header+4] == b'PK\x03\x04', 'Original ZIP header mismatch')
        name_len, extra_len = struct.unpack_from('<HH', original_zip, header+26)
        payload_pos = header + 30 + name_len + extra_len
        compressed = original_zip[payload_pos:payload_pos+info.compress_size]
        original_asi = archive.read(info)
    require(sha256(compressed) == manifest['compressed_original_sha256'], 'Compressed original member hash mismatch')
    names = list(manifest['outputs'])
    require(sha256(original_asi) == '2b7f36d684fb00829d59abd4e29254a4177e92ca1255ab041f55a0104ec083b6', 'Original ASI hash mismatch')
    patched_data = bytearray(original_asi)
    require(patched_data[0x1EEAE7:0x1EEAE9] == b'\x7f\x19', 'Original ASI instruction mismatch')
    patched_data[0x1EEAE7:0x1EEAE9] = b'\x90\x90'
    compressor = zlib.compressobj(-1, zlib.DEFLATED, -15)
    patched_compressed = compressor.compress(patched_data) + compressor.flush()
    require(sha256(patched_compressed) == manifest['compressed_patched_sha256'], 'Zlib compression differs from reviewed ZIP; refusing a different package')
    hotfix = pieces['hotfix-prefix.bin'] + patched_compressed + pieces['hotfix-suffix.bin']
    outputs = {names[0]: hotfix, names[1]: apply_delta(source, pieces['source-zip.bsdiff'])}
    for name, data in outputs.items():
        verify(data, manifest['outputs'][name], name)
        with zipfile.ZipFile(io.BytesIO(data)) as archive:
            require(archive.testzip() is None, f'{name}: ZIP CRC check failed')
        path = args.dist / name
        if path.exists():
            require(path.read_bytes() == data, f'Refusing to replace different output {name}')
        else:
            path.write_bytes(data)
        print('Reconstructed exact reviewed asset:', name, sha256(data))
    with zipfile.ZipFile(io.BytesIO(hotfix)) as archive:
        patched_asi = archive.read('modloader/SA Delirium/SA-Delirium.asi')
    require(sha256(patched_asi) == 'a8a1fe89eb19d47f93d2e05799c9dce05a3e5575af000c41e0396fa02f6a48bd', 'Patched ASI hash mismatch')
    require(len(original_asi) == len(patched_asi), 'ASI size changed')
    require([i for i, (a, b) in enumerate(zip(original_asi, patched_asi)) if a != b] == [0x1EEAE7, 0x1EEAE8], 'Unexpected ASI changes')
    require(original_asi[0x1EEAE7:0x1EEAE9] == b'\x7f\x19' and patched_asi[0x1EEAE7:0x1EEAE9] == b'\x90\x90', 'ASI instructions mismatch')
    print('Verified exactly two ASI instruction bytes changed; no game execution.')

if __name__ == '__main__':
    main()
