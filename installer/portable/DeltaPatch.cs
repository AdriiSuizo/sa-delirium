using System;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;

namespace SAPortable {
    // Self-contained, OS-independent binary delta format (SADP v1).
    // Uses classic BSDIFF4 suffix-array matching with raw RFC 1951 Deflate streams
    // and embedded SHA-256 verification for both input and output.
    // Requires zero native OS patching DLLs (no msdelta.dll), so it runs identically
    // on Windows .NET Framework 4.8 and Wine/Proton.
    public static class DeltaPatch {
        static readonly byte[] Magic = { (byte)'S', (byte)'A', (byte)'D', (byte)'P' };
        const uint FormatVersion = 1;
        const int HeaderLength = 112;
        const long MaxFileBytes = 256L * 1024 * 1024;

        public static bool IsPortablePatch(string patchPath) {
            using (var input = new FileStream(patchPath, FileMode.Open, FileAccess.Read, FileShare.Read)) {
                if (input.Length < HeaderLength) return false;
                var head = new byte[4];
                return input.Read(head, 0, 4) == 4 &&
                    head[0] == Magic[0] && head[1] == Magic[1] && head[2] == Magic[2] && head[3] == Magic[3];
            }
        }

        static byte[] ComputeSha256(byte[] data) {
            using (var sha = SHA256.Create()) return sha.ComputeHash(data);
        }

        static bool BytesEqual(byte[] a, int aOff, byte[] b, int bOff, int len) {
            int diff = 0;
            for (int i = 0; i < len; i++) diff |= a[aOff + i] ^ b[bOff + i];
            return diff == 0;
        }

        static byte[] CompressRawDeflate(byte[] raw) {
            using (var ms = new MemoryStream()) {
                using (var ds = new DeflateStream(ms, CompressionLevel.Optimal, true))
                    ds.Write(raw, 0, raw.Length);
                return ms.ToArray();
            }
        }

        static byte[] DecompressRawDeflate(byte[] patch, int offset, int length, long maxBytes) {
            using (var input = new MemoryStream(patch, offset, length, false))
            using (var ds = new DeflateStream(input, CompressionMode.Decompress))
            using (var output = new MemoryStream()) {
                var buffer = new byte[65536];
                long total = 0;
                int read;
                while ((read = ds.Read(buffer, 0, buffer.Length)) > 0) {
                    total += read;
                    if (total > maxBytes) throw new InvalidDataException("El parche descomprimido excede el tamaño permitido.");
                    output.Write(buffer, 0, read);
                }
                return output.ToArray();
            }
        }

        public static void Apply(string sourcePath, string patchPath, string outputPath) {
            if (File.Exists(outputPath) || Directory.Exists(outputPath))
                throw new IOException("El archivo de salida ya existe: " + outputPath);
            var patch = File.ReadAllBytes(patchPath);
            if (patch.Length < HeaderLength ||
                patch[0] != Magic[0] || patch[1] != Magic[1] || patch[2] != Magic[2] || patch[3] != Magic[3])
                throw new InvalidDataException("Cabecera de parche SADP no válida.");
            uint version = BitConverter.ToUInt32(patch, 4);
            if (version != FormatVersion)
                throw new InvalidDataException("Versión de parche SADP no compatible: " + version);

            long sourceSize = BitConverter.ToInt64(patch, 8);
            long targetSize = BitConverter.ToInt64(patch, 16);
            long ctrlLen = BitConverter.ToInt64(patch, 88);
            long diffLen = BitConverter.ToInt64(patch, 96);
            long extraLen = BitConverter.ToInt64(patch, 104);

            if (sourceSize < 0 || sourceSize > MaxFileBytes || targetSize < 0 || targetSize > MaxFileBytes ||
                ctrlLen < 0 || diffLen < 0 || extraLen < 0 ||
                HeaderLength + ctrlLen + diffLen + extraLen != patch.Length)
                throw new InvalidDataException("Tamaños de parche SADP no válidos.");

            var source = File.ReadAllBytes(sourcePath);
            if (source.LongLength != sourceSize)
                throw new IOException("El archivo de origen no coincide con el tamaño esperado por el parche.");
            var sourceHash = ComputeSha256(source);
            if (!BytesEqual(sourceHash, 0, patch, 24, 32))
                throw new IOException("El archivo de origen no coincide con la huella SHA-256 del parche.");

            int offCtrl = HeaderLength;
            int offDiff = checked(offCtrl + (int)ctrlLen);
            int offExtra = checked(offDiff + (int)diffLen);
            long maxCtrl = Math.Min(MaxFileBytes, checked((targetSize + 1) * 24L));
            var ctrl = DecompressRawDeflate(patch, offCtrl, (int)ctrlLen, maxCtrl);
            var diff = DecompressRawDeflate(patch, offDiff, (int)diffLen, targetSize);
            var extra = DecompressRawDeflate(patch, offExtra, (int)extraLen, targetSize);

            if (ctrl.Length % 24 != 0)
                throw new InvalidDataException("Flujo de control SADP truncado.");

            var target = new byte[targetSize];
            long srcPos = 0, outPos = 0;
            int ctrlPos = 0, diffPos = 0, extraPos = 0;

            while (ctrlPos < ctrl.Length) {
                long addCount = BitConverter.ToInt64(ctrl, ctrlPos);
                long copyCount = BitConverter.ToInt64(ctrl, ctrlPos + 8);
                long seek = BitConverter.ToInt64(ctrl, ctrlPos + 16);
                ctrlPos += 24;

                if (addCount < 0 || copyCount < 0)
                    throw new InvalidDataException("Instrucción SADP negativa.");
                if (outPos + addCount > targetSize || diffPos + addCount > diff.Length)
                    throw new InvalidDataException("Bloque diff fuera de límites.");
                if (addCount > 0 && (srcPos < 0 || srcPos + addCount > sourceSize))
                    throw new InvalidDataException("Lectura de origen fuera de límites.");

                int nAdd = (int)addCount;
                int sIdx = (int)srcPos;
                int oIdx = (int)outPos;
                for (int i = 0; i < nAdd; i++)
                    target[oIdx + i] = unchecked((byte)(source[sIdx + i] + diff[diffPos + i]));
                diffPos += nAdd;
                srcPos += addCount;
                outPos += addCount;

                if (outPos + copyCount > targetSize || extraPos + copyCount > extra.Length)
                    throw new InvalidDataException("Bloque extra fuera de límites.");
                if (copyCount > 0) {
                    Buffer.BlockCopy(extra, extraPos, target, (int)outPos, (int)copyCount);
                    extraPos += (int)copyCount;
                    outPos += copyCount;
                }

                checked { srcPos += seek; }
            }

            if (outPos != targetSize || diffPos != diff.Length || extraPos != extra.Length)
                throw new InvalidDataException("El parche SADP no reconstruyó exactamente el destino.");

            var targetHash = ComputeSha256(target);
            if (!BytesEqual(targetHash, 0, patch, 56, 32))
                throw new IOException("La salida del parche no coincide con la huella SHA-256 verificada.");

            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(outputPath)));
            using (var output = new FileStream(outputPath, FileMode.CreateNew, FileAccess.Write, FileShare.None)) {
                output.Write(target, 0, target.Length);
                output.Flush(true);
            }
        }

        // ---- BSDIFF4 / qsufsort encoder (Colin Percival algorithm) ----
        static void Split(int[] I, int[] V, int start, int len, int h) {
            int i, j, k, x, tmp, jj, kk;
            if (len < 16) {
                for (k = start; k < start + len; k += j) {
                    j = 1; x = V[I[k] + h];
                    for (i = 1; k + i < start + len; i++) {
                        if (V[I[k + i] + h] < x) { x = V[I[k + i] + h]; j = 0; }
                        if (V[I[k + i] + h] == x) { tmp = I[k + j]; I[k + j] = I[k + i]; I[k + i] = tmp; j++; }
                    }
                    for (i = 0; i < j; i++) V[I[k + i]] = k + j - 1;
                    if (j == 1) I[k] = -1;
                }
                return;
            }
            x = V[I[start + len / 2] + h];
            jj = 0; kk = 0;
            for (i = start; i < start + len; i++) {
                if (V[I[i] + h] < x) jj++;
                if (V[I[i] + h] == x) kk++;
            }
            jj += start; kk += jj;
            i = start; j = 0; k = 0;
            while (i < jj) {
                if (V[I[i] + h] < x) { i++; }
                else if (V[I[i] + h] == x) { tmp = I[i]; I[i] = I[jj + j]; I[jj + j] = tmp; j++; }
                else { tmp = I[i]; I[i] = I[kk + k]; I[kk + k] = tmp; k++; }
            }
            while (jj + j < kk) {
                if (V[I[jj + j] + h] == x) { j++; }
                else { tmp = I[jj + j]; I[jj + j] = I[kk + k]; I[kk + k] = tmp; k++; }
            }
            if (jj > start) Split(I, V, start, jj - start, h);
            for (i = 0; i < kk - jj; i++) V[I[jj + i]] = kk - 1;
            if (jj == kk - 1) I[jj] = -1;
            if (start + len > kk) Split(I, V, kk, start + len - kk, h);
        }

        static void Qsufsort(int[] I, int[] V, byte[] oldData) {
            int oldsize = oldData.Length;
            var buckets = new int[256];
            for (int i = 0; i < oldsize; i++) buckets[oldData[i]]++;
            for (int i = 1; i < 256; i++) buckets[i] += buckets[i - 1];
            for (int i = 255; i > 0; i--) buckets[i] = buckets[i - 1];
            buckets[0] = 0;
            for (int i = 0; i < oldsize; i++) I[++buckets[oldData[i]]] = i;
            I[0] = oldsize;
            for (int i = 0; i < oldsize; i++) V[i] = buckets[oldData[i]];
            V[oldsize] = 0;
            for (int i = 1; i < 256; i++) if (buckets[i] == buckets[i - 1] + 1) I[buckets[i]] = -1;
            I[0] = -1;
            for (int h = 1; I[0] != -(oldsize + 1); h += h) {
                int len = 0;
                int i;
                for (i = 0; i < oldsize + 1;) {
                    if (I[i] < 0) { len -= I[i]; i -= I[i]; }
                    else {
                        if (len != 0) I[i - len] = -len;
                        len = V[I[i]] + 1 - i;
                        Split(I, V, i, len, h);
                        i += len;
                        len = 0;
                    }
                }
                if (len != 0) I[i - len] = -len;
            }
            for (int i = 0; i < oldsize + 1; i++) I[V[i]] = i;
        }

        static int MatchLen(byte[] oldData, int oldOff, byte[] newData, int newOff) {
            int max = Math.Min(oldData.Length - oldOff, newData.Length - newOff);
            int i = 0;
            while (i < max && oldData[oldOff + i] == newData[newOff + i]) i++;
            return i;
        }

        static int Compare(byte[] oldData, int oldOff, byte[] newData, int newOff) {
            int max = Math.Min(oldData.Length - oldOff, newData.Length - newOff);
            for (int i = 0; i < max; i++) {
                int d = oldData[oldOff + i] - newData[newOff + i];
                if (d != 0) return d;
            }
            return 0;
        }

        static int Search(int[] I, byte[] oldData, byte[] newData, int newOff, int st, int en, out int pos) {
            while (en - st >= 2) {
                int x = st + (en - st) / 2;
                if (Compare(oldData, I[x], newData, newOff) < 0) st = x;
                else en = x;
            }
            int l1 = MatchLen(oldData, I[st], newData, newOff);
            int l2 = MatchLen(oldData, I[en], newData, newOff);
            if (l1 > l2) { pos = I[st]; return l1; }
            pos = I[en]; return l2;
        }

        public static void Create(string sourcePath, string targetPath, string patchPath) {
            if (File.Exists(patchPath) || Directory.Exists(patchPath))
                throw new IOException("El archivo de parche ya existe: " + patchPath);
            var oldData = File.ReadAllBytes(sourcePath);
            var newData = File.ReadAllBytes(targetPath);
            if (oldData.LongLength > MaxFileBytes || newData.LongLength > MaxFileBytes)
                throw new IOException("El archivo supera el límite soportado por SADP.");

            var sourceHash = ComputeSha256(oldData);
            var targetHash = ComputeSha256(newData);
            var ctrlMs = new MemoryStream();
            var diffMs = new MemoryStream();
            var extraMs = new MemoryStream();

            int oldsize = oldData.Length;
            int newsize = newData.Length;

            if (oldsize == 0 || newsize == 0) {
                if (newsize > 0) {
                    WriteInt64(ctrlMs, 0);
                    WriteInt64(ctrlMs, newsize);
                    WriteInt64(ctrlMs, 0);
                    extraMs.Write(newData, 0, newsize);
                }
            } else {
                var I = new int[oldsize + 1];
                var V = new int[oldsize + 1];
                Qsufsort(I, V, oldData);
                V = null; // allow GC before matching

                int scan = 0, len = 0, pos = 0;
                int lastscan = 0, lastpos = 0, lastoffset = 0;
                while (scan < newsize) {
                    int oldscore = 0;
                    for (int scsc = scan += len; scan < newsize; scan++) {
                        len = Search(I, oldData, newData, scan, 0, oldsize, out pos);
                        for (; scsc < scan + len; scsc++) {
                            if (scsc + lastoffset >= 0 && scsc + lastoffset < oldsize && oldData[scsc + lastoffset] == newData[scsc])
                                oldscore++;
                        }
                        if ((len == oldscore && len != 0) || len > oldscore + 8) break;
                        if (scan + lastoffset >= 0 && scan + lastoffset < oldsize && oldData[scan + lastoffset] == newData[scan])
                            oldscore--;
                    }
                    if (len != oldscore || scan == newsize) {
                        int s = 0, Sf = 0, lenf = 0;
                        for (int i = 0; lastscan + i < scan && lastpos + i < oldsize;) {
                            if (oldData[lastpos + i] == newData[lastscan + i]) s++;
                            i++;
                            if (s * 2 - i > Sf * 2 - lenf) { Sf = s; lenf = i; }
                        }
                        int lenb = 0;
                        if (scan < newsize) {
                            s = 0; int Sb = 0;
                            for (int i = 1; scan >= lastscan + i && pos >= i; i++) {
                                if (oldData[pos - i] == newData[scan - i]) s++;
                                if (s * 2 - i > Sb * 2 - lenb) { Sb = s; lenb = i; }
                            }
                        }
                        if (lastscan + lenf > scan - lenb) {
                            int overlap = (lastscan + lenf) - (scan - lenb);
                            s = 0; int Ss = 0, lens = 0;
                            for (int i = 0; i < overlap; i++) {
                                if (newData[lastscan + lenf - overlap + i] == oldData[lastpos + lenf - overlap + i]) s++;
                                if (newData[scan - lenb + i] == oldData[pos - lenb + i]) s--;
                                if (s > Ss) { Ss = s; lens = i + 1; }
                            }
                            lenf += lens - overlap;
                            lenb -= lens;
                        }
                        for (int i = 0; i < lenf; i++)
                            diffMs.WriteByte(unchecked((byte)(newData[lastscan + i] - oldData[lastpos + i])));
                        int extraCount = (scan - lenb) - (lastscan + lenf);
                        if (extraCount > 0)
                            extraMs.Write(newData, lastscan + lenf, extraCount);

                        WriteInt64(ctrlMs, lenf);
                        WriteInt64(ctrlMs, extraCount);
                        WriteInt64(ctrlMs, (long)(pos - lenb) - (long)(lastpos + lenf));

                        lastscan = scan - lenb;
                        lastpos = pos - lenb;
                        lastoffset = pos - scan;
                    }
                }
            }

            var ctrlComp = CompressRawDeflate(ctrlMs.ToArray());
            var diffComp = CompressRawDeflate(diffMs.ToArray());
            var extraComp = CompressRawDeflate(extraMs.ToArray());

            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(patchPath)));
            using (var output = new FileStream(patchPath, FileMode.CreateNew, FileAccess.Write, FileShare.None)) {
                output.Write(Magic, 0, 4);
                WriteUInt32(output, FormatVersion);
                WriteInt64(output, oldData.LongLength);
                WriteInt64(output, newData.LongLength);
                output.Write(sourceHash, 0, 32);
                output.Write(targetHash, 0, 32);
                WriteInt64(output, ctrlComp.LongLength);
                WriteInt64(output, diffComp.LongLength);
                WriteInt64(output, extraComp.LongLength);
                output.Write(ctrlComp, 0, ctrlComp.Length);
                output.Write(diffComp, 0, diffComp.Length);
                output.Write(extraComp, 0, extraComp.Length);
                output.Flush(true);
            }
        }

        static void WriteUInt32(Stream s, uint v) {
            var b = BitConverter.GetBytes(v);
            s.Write(b, 0, 4);
        }
        static void WriteInt64(Stream s, long v) {
            var b = BitConverter.GetBytes(v);
            s.Write(b, 0, 8);
        }
    }
}
