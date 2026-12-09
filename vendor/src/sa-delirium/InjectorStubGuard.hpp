#pragma once
// Compatibility guard for known older injector builds used by supported add-ons.
// It recognizes a narrow instruction pattern and applies the upstream correction.
// Only recognized modules and proven instruction boundaries are eligible.
// Validation is limited to normal startup and gameplay compatibility.




// This guard scans executable PE sections of loaded third-party .asi/.cleo
// modules for the exact 24-byte broken stub, validates that its E8 CALL target
// lies inside an executable section of the same module, and upgrades only the
// two 0x80 opcode bytes to 0x83 (same instruction length, matching upstream
// injector). All patched mods keep working normally alongside Delirium.
#include <windows.h>
#include <tlhelp32.h>
#include <cstdint>
#include <cstring>
#include <mutex>
#include <set>
#include <string>
#include <utility>
#include <vector>

namespace injector_stub_guard {

inline bool endsWithNoCase(const wchar_t* text, const wchar_t* suffix) {
    const size_t n = wcslen(text), m = wcslen(suffix);
    return n >= m && _wcsicmp(text + (n - m), suffix) == 0;
}

inline bool isCandidateModule(const wchar_t* fileName, HMODULE handle, HMODULE selfModule) {
    if (!handle || handle == selfModule || !fileName || !fileName[0]) return false;
    if (!endsWithNoCase(fileName, L".asi") && !endsWithNoCase(fileName, L".cleo")) return false;
    if (_wcsicmp(fileName, L"SA-Delirium.asi") == 0 || _wcsicmp(fileName, L"DeliriumSA.asi") == 0)
        return false;
    return _wcsicmp(fileName, L"FxsFuncs.asi") == 0 ||
           _wcsicmp(fileName, L"FramerateVigilante.SA.asi") == 0 ||
           _wcsicmp(fileName, L"CLEO+.cleo") == 0 ||
           _wcsicmp(fileName, L"Urbanize (Junior_Djjr).asi") == 0 ||
           _wcsicmp(fileName, L"ProperFixes.asi") == 0;
}

inline std::string narrowAscii(const wchar_t* wide) {
    std::string out;
    if (!wide) return out;
    for (const wchar_t* p = wide; *p; ++p)
        out.push_back(*p >= 0x20 && *p < 0x7F ? static_cast<char>(*p) : '?');
    return out;
}

inline bool matchesBrokenStub(const uint8_t* p) {
    return p[0] == 0x60 &&
           p[1] == 0x80 && p[2] == 0x44 && p[3] == 0x24 && p[4] == 0x0C && p[5] == 0x04 &&
           p[6] == 0x9C && p[7] == 0x54 && p[8] == 0xE8 &&
           p[13] == 0x83 && p[14] == 0xC4 && p[15] == 0x04 &&
           p[16] == 0x80 && p[17] == 0x6C && p[18] == 0x24 && p[19] == 0x10 && p[20] == 0x04 &&
           p[21] == 0x9D && p[22] == 0x61 && p[23] == 0xC3;
}

inline unsigned patchModule(HMODULE module, DWORD modBaseSize) {
    const auto base = reinterpret_cast<uintptr_t>(module);
    if (!base || modBaseSize < sizeof(IMAGE_DOS_HEADER) + sizeof(IMAGE_NT_HEADERS32)) return 0;

    MEMORY_BASIC_INFORMATION hdrInfo{};
    if (!VirtualQuery(reinterpret_cast<const void*>(base), &hdrInfo, sizeof(hdrInfo)) ||
        hdrInfo.State != MEM_COMMIT || (hdrInfo.Protect & (PAGE_NOACCESS | PAGE_GUARD)))
        return 0;

    const auto* dos = reinterpret_cast<const IMAGE_DOS_HEADER*>(base);
    if (dos->e_magic != IMAGE_DOS_SIGNATURE) return 0;
    if (dos->e_lfanew < 0 ||
        static_cast<DWORD>(dos->e_lfanew) + sizeof(IMAGE_NT_HEADERS32) > modBaseSize)
        return 0;

    const auto* nt = reinterpret_cast<const IMAGE_NT_HEADERS32*>(base + static_cast<uintptr_t>(dos->e_lfanew));
    if (nt->Signature != IMAGE_NT_SIGNATURE || nt->FileHeader.Machine != IMAGE_FILE_MACHINE_I386)
        return 0;

    const DWORD imageSize = nt->OptionalHeader.SizeOfImage < modBaseSize
                                ? nt->OptionalHeader.SizeOfImage
                                : modBaseSize;
    const WORD sectionCount = nt->FileHeader.NumberOfSections;
    if (sectionCount == 0 || sectionCount > 96) return 0;

    const auto* sections = IMAGE_FIRST_SECTION(nt);
    if (reinterpret_cast<uintptr_t>(sections + sectionCount) > base + imageSize) return 0;

    std::vector<std::pair<uintptr_t, uintptr_t>> execRanges;
    execRanges.reserve(sectionCount);
    for (WORD i = 0; i < sectionCount; ++i) {
        const auto& sec = sections[i];
        if (!(sec.Characteristics & IMAGE_SCN_MEM_EXECUTE)) continue;
        const DWORD rawLen = sec.Misc.VirtualSize ? sec.Misc.VirtualSize : sec.SizeOfRawData;
        if (!rawLen || sec.VirtualAddress >= imageSize) continue;
        const DWORD clamped = (rawLen > imageSize - sec.VirtualAddress)
                                  ? (imageSize - sec.VirtualAddress)
                                  : rawLen;
        if (clamped < 24) continue;
        execRanges.emplace_back(base + sec.VirtualAddress, base + sec.VirtualAddress + clamped);
    }
    if (execRanges.empty()) return 0;

    auto targetInExec = [&](uintptr_t addr) {
        for (const auto& [lo, hi] : execRanges)
            if (addr >= lo && addr < hi) return true;
        return false;
    };

    unsigned patched = 0;
    const HANDLE proc = GetCurrentProcess();

    for (const auto& [secLo, secHi] : execRanges) {
        uintptr_t cursor = secLo;
        while (cursor + 24 <= secHi) {
            MEMORY_BASIC_INFORMATION mbi{};
            if (!VirtualQuery(reinterpret_cast<const void*>(cursor), &mbi, sizeof(mbi)) ||
                mbi.RegionSize == 0)
                break;
            const uintptr_t regionEnd = reinterpret_cast<uintptr_t>(mbi.BaseAddress) + mbi.RegionSize;
            const uintptr_t scanEnd = regionEnd < secHi ? regionEnd : secHi;
            const bool readable = mbi.State == MEM_COMMIT &&
                                  !(mbi.Protect & (PAGE_NOACCESS | PAGE_GUARD));
            if (!readable || scanEnd <= cursor) {
                cursor = regionEnd > cursor ? regionEnd : secHi;
                continue;
            }
            for (uintptr_t addr = cursor; addr + 24 <= scanEnd; ) {
                auto* p = reinterpret_cast<uint8_t*>(addr);
                if (matchesBrokenStub(p)) {
                    int32_t rel32 = 0;
                    std::memcpy(&rel32, p + 9, sizeof(rel32));
                    const uintptr_t target = static_cast<uintptr_t>(addr + 13) +
                                             static_cast<uintptr_t>(static_cast<intptr_t>(rel32));
                    if (targetInExec(target)) {
                        DWORD oldProt = 0;
                        if (VirtualProtect(p, 24, PAGE_EXECUTE_READWRITE, &oldProt)) {
                            p[1] = 0x83;   // add dword ptr [esp+0xC], 4
                            p[16] = 0x83;  // sub dword ptr [esp+0x10], 4
                            FlushInstructionCache(proc, p, 24);
                            DWORD ignored = 0;
                            VirtualProtect(p, 24, oldProt, &ignored);
                            ++patched;
                            addr += 24;
                            continue;
                        }
                    }
                }
                ++addr;
            }
            cursor = scanEnd;
        }
    }
    return patched;
}

inline std::string maintain(const char* pass = "scan") {
    static std::mutex mutex;
    static std::set<std::pair<uintptr_t, DWORD>> scanned;

    std::lock_guard<std::mutex> lock(mutex);
    HMODULE self = nullptr;
    GetModuleHandleExW(GET_MODULE_HANDLE_EX_FLAG_FROM_ADDRESS |
                           GET_MODULE_HANDLE_EX_FLAG_UNCHANGED_REFCOUNT,
                       reinterpret_cast<LPCWSTR>(&maintain), &self);

    const HANDLE snap = CreateToolhelp32Snapshot(TH32CS_SNAPMODULE, GetCurrentProcessId());
    if (snap == INVALID_HANDLE_VALUE) return {};

    unsigned modulesPatched = 0;
    unsigned totalStubs = 0;
    std::string detail;

    MODULEENTRY32W me{};
    me.dwSize = sizeof(me);
    if (Module32FirstW(snap, &me)) {
        do {
            if (!isCandidateModule(me.szModule, me.hModule, self)) continue;
            const auto key = std::make_pair(reinterpret_cast<uintptr_t>(me.hModule), me.modBaseSize);
            if (!scanned.insert(key).second) continue;

            const unsigned count = patchModule(me.hModule, me.modBaseSize);
            if (count > 0) {
                ++modulesPatched;
                totalStubs += count;
                if (!detail.empty()) detail += ',';
                detail += narrowAscii(me.szModule);
                detail += ':';
                detail += std::to_string(count);
            }
        } while (Module32NextW(snap, &me));
    }
    CloseHandle(snap);

    if (totalStubs == 0) return {};
    return std::string("pass=") + (pass ? pass : "scan") +
           " modules=" + std::to_string(modulesPatched) +
           " stubs=" + std::to_string(totalStubs) +
           " detail=" + detail;
}

} // namespace injector_stub_guard
