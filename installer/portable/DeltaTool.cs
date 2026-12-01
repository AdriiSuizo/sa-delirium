using System;
using System.IO;
using System.Runtime.InteropServices;

namespace SAPortable {
    // Version/data changes are shipped as deltas against verified owned files.
    // Produces and applies self-contained SADP v1 patches (zero msdelta.dll
    // dependency -> works on Windows and Wine/Proton). Legacy PA30 patches are
    // still supported on native Windows via late-bound msdelta.dll lookup.
    static class DeltaToolMain {
        [DllImport("msdelta.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern bool ApplyDeltaW(long applyFlags, string lpSourceName, string lpDeltaName, string lpTargetName);

        static int ApplyLegacyMsDelta(string source, string patch, string output) {
            try {
                if (!ApplyDeltaW(0, source, patch, output)) {
                    Console.Error.WriteLine("MSDelta error " + Marshal.GetLastWin32Error());
                    return 1;
                }
                return 0;
            } catch (Exception error) {
                Console.Error.WriteLine("Legacy PA30 MSDelta unavailable: " + error.Message);
                return 4;
            }
        }

        static int Main(string[] args) {
            if (args.Length != 4) {
                Console.Error.WriteLine("Usage: DeltaTool make|apply source target-or-delta output");
                return 2;
            }
            var mode = args[0];
            var source = args[1];
            var second = args[2];
            var output = args[3];
            if (File.Exists(output) || Directory.Exists(output)) {
                Console.Error.WriteLine("Output already exists");
                return 3;
            }
            try {
                if (mode == "make") {
                    DeltaPatch.Create(source, second, output);
                    return 0;
                }
                if (mode == "apply") {
                    if (DeltaPatch.IsPortablePatch(second)) {
                        DeltaPatch.Apply(source, second, output);
                        return 0;
                    }
                    return ApplyLegacyMsDelta(source, second, output);
                }
                Console.Error.WriteLine("Usage: DeltaTool make|apply source target-or-delta output");
                return 2;
            } catch (Exception error) {
                Console.Error.WriteLine("DeltaTool error: " + error.Message);
                return 1;
            }
        }
    }
}
