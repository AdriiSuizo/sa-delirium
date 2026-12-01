// Package boundary tests only. Synthetic bytes are not gameplay evidence.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Text;
using SASetup;
using SAPortable;

static class PortablePackageTests {
    static void Assert(bool value,string message){if(!value)throw new Exception(message);}
    static void CopyBootstrapFixture(string tools) {
        File.Copy(Assembly.GetExecutingAssembly().Location,Path.Combine(tools,"sa-delirium-bootstrap.exe"));
    }
    static bool ImportBoundary(Exception failure) {
        return failure is IOException && failure.Message.Contains("la importación desde la ISO");
    }
    static void Case(string root,string name,bool contentPin,bool corrupt,bool traversal,bool link,bool duplicate,bool cancel,bool encrypted=false,bool wrongPassword=false) {
        var folder=Path.Combine(root,name);Directory.CreateDirectory(folder);
        var steam=Path.Combine(folder,"steam");Directory.CreateDirectory(steam);
        var exe=Path.Combine(steam,"gta-sa.exe");File.WriteAllText(exe,"owner-stock-sentinel");var stock=Engine.Hash(exe);
        var iso=Path.Combine(folder,"synthetic.iso");File.WriteAllText(iso,"unit fixture, not an owned disc");
        var cache=Path.Combine(folder,"cache");Directory.CreateDirectory(cache);
        var zip=Path.Combine(folder,"source.zip");var data=Encoding.UTF8.GetBytes(link?"../../../steam/gta-sa.exe":"immutable-member");
        var member=traversal?"../../../steam/gta-sa.exe":"nested/part.dat";
        using(var output=File.Create(zip))using(var z=new ZipArchive(output,ZipArchiveMode.Create)) {
            for(int i=0;i<(duplicate?2:1);i++){
                var entry=z.CreateEntry(member);
                if(link)entry.ExternalAttributes=unchecked((int)(0xA1FF0000u));
                using(var stream=entry.Open())stream.Write(data,0,data.Length);
            }
        }
        if(encrypted) {
            File.Delete(zip);
            var input=Path.Combine(folder,"plaintext");Directory.CreateDirectory(Path.Combine(input,"nested"));File.WriteAllBytes(Path.Combine(input,"nested","part.dat"),data);
            using(var process=Process.Start(new ProcessStartInfo(@"C:\Program Files\7-Zip\7z.exe","a -tzip -mem=AES256 -plibertycity \""+zip+"\" nested/part.dat") {UseShellExecute=false,CreateNoWindow=true,WorkingDirectory=input,RedirectStandardOutput=true})) {
                process.StandardOutput.ReadToEnd();process.WaitForExit();Assert(process.ExitCode==0,"Could not build synthetic encrypted fixture");
            }
        }
        var recipe=new Recipe {path="mods/part.dat",sha256=Engine.Hash(data),bytes=data.Length,components=new[]{"fixture"},kind="package",package="original",member=member};
        var package=new Package {id="original",filename="source.zip",sha256=contentPin?null:Engine.Hash(zip),bytes=contentPin?0:new FileInfo(zip).Length,
            member_pins_only=contentPin,max_bytes=1024*1024,url="https://example.invalid/never-contacted"};
        if(encrypted)package.password=wrongPassword?"incorrect-public-password":"libertycity";
        if(corrupt)recipe.sha256=Engine.Hash(Encoding.UTF8.GetBytes("a different immutable input"));
        var exeRecipe = new Recipe { path="gta_sa.exe", kind="steam", source="gta-sa.exe",
            sha256=stock, bytes=new FileInfo(exe).Length };
        var manifest=new Manifest {schema=1,packages=new[]{package},files=new[]{recipe,exeRecipe},profile=new ProfileIndex {schema=1,profile="synthetic package boundary test",stock_steam_executable_sha256=stock}};
        var identity=package.sha256??Engine.Hash(Encoding.UTF8.GetBytes(Json.Serializer().Serialize(package)+Json.Serializer().Serialize(manifest.files.Where(f=>f.package==package.id).OrderBy(f=>f.path).ToArray())));
        var cached=Path.Combine(cache,"downloads",identity);Directory.CreateDirectory(cached);File.Copy(zip,Path.Combine(cached,"source.zip"));
        var tools=Path.Combine(folder,"tools");Directory.CreateDirectory(tools);
        foreach(var file in new[]{"7z.exe","7z.dll"})File.Copy(Path.Combine(@"C:\Program Files\7-Zip",file),Path.Combine(tools,file));
        CopyBootstrapFixture(tools);
        bool reachedIso=false;Exception failure=null;string prepared=null;
        var composer=new Composer(manifest,tools,cache) {Cancelled=delegate{return cancel;},Progress=delegate(long a,long b,string message){if(message.StartsWith("Preparando Delirium"))reachedIso=true;}};
        try{composer.Prepare(steam,iso,out prepared);}catch(Exception e){failure=e;}
        Assert(Engine.Hash(exe)==stock,name+": target Steam bytes changed");
        Assert(failure!=null,name+": fixture must stop before a real ISO importer");
        if(!corrupt&&!traversal&&!link&&!duplicate&&!cancel&&!wrongPassword) {
            Assert(reachedIso && ImportBoundary(failure),name+": ordinary package did not reach the ISO boundary: "+failure);
            Assert(Engine.Hash(Path.Combine(prepared,"mods","part.dat"))==recipe.sha256,name+": selected member not reproduced");
        } else {
            Assert(!reachedIso,name+": rejected input reached runtime preparation");
            Assert(cancel?failure is OperationCanceledException:failure is IOException,name+": unexpected failure: "+failure);
        }
    }
    static byte[] Bytes(string seed,int length) {
        var data=new byte[length];var random=new Random(seed.Length*7919+seed[0]);random.NextBytes(data);
        var text=Encoding.ASCII.GetBytes(seed);Array.Copy(text,data,Math.Min(text.Length,length));return data;
    }
    // Urbanize is optional. An invalid delta after its first file was copied
    // must omit the whole component, not abort the game install or leave debris.
    static void OptionalUrbanizeDeltaFailure(string root,List<string> results) {
        foreach(bool optional in new[] {true,false}) {
            var folder=Path.Combine(root,optional?"optional-urbanize-broken-delta":"required-broken-delta");
            var game=Path.Combine(folder,"game");Directory.CreateDirectory(game);
            var exe=Path.Combine(game,"gta_sa.exe");
            File.WriteAllText(exe,"synthetic game executable");
            var before=Engine.Hash(exe);
            var iso=Path.Combine(folder,"synthetic.iso");
            File.WriteAllText(iso,"unit fixture, not a real GTA IV disc");
            var cache=Path.Combine(folder,"cache");Directory.CreateDirectory(cache);
            var tools=Path.Combine(folder,"tools");Directory.CreateDirectory(tools);
            foreach(var tool in new[] {"7z.exe","7z.dll"})
                File.Copy(Path.Combine(@"C:\Program Files\7-Zip",tool),Path.Combine(tools,tool));
            CopyBootstrapFixture(tools);
            // The same test binary, under this filename, returns the viewer's
            // exact negative DeltaTool error code from Main below.
            File.Copy(Assembly.GetExecutingAssembly().Location,Path.Combine(tools,"DeltaTool.exe"));
            Directory.CreateDirectory(Path.Combine(tools,"patches"));
            File.WriteAllText(Path.Combine(tools,"patches","broken.pa30"),"unusable patch");
            var archive=Path.Combine(folder,"urbanize.zip");
            var dat=Bytes("Urbanize original dat",256);
            var rootCs=Bytes("Urbanize original root cs",480);
            using(var stream=File.Create(archive))using(var zip=new ZipArchive(stream,ZipArchiveMode.Create)) {
                foreach(var pair in new[]{Tuple.Create("Urbanize/Urbanize.dat",dat),
                                          Tuple.Create("Urbanize/Urbanize - Root.cs",rootCs)}) {
                    using(var output=zip.CreateEntry(pair.Item1).Open())output.Write(pair.Item2,0,pair.Item2.Length);
                }
            }
            var urbanize=new Package {id="urbanize-fixture",title="Urbanize",optional=optional,
                filename="urbanize.zip",sha256=Engine.Hash(archive),bytes=new FileInfo(archive).Length,
                format="zip",url="https://example.invalid/urbanize"};
            var manifest=new Manifest {schema=1,packages=new[]{urbanize},
                profile=new ProfileIndex {schema=1,profile="optional delta fixture",
                    stock_steam_executable_sha256=before},
                files=new[] {
                    new Recipe {path="gta_sa.exe",source="gta_sa.exe",kind="steam",sha256=before,
                        bytes=new FileInfo(exe).Length},
                    new Recipe {path="cleo/Urbanize/Urbanize.dat",kind="package",package=urbanize.id,
                        member="Urbanize/Urbanize.dat",sha256=Engine.Hash(dat),bytes=dat.Length},
                    new Recipe {path="cleo/Urbanize/Urbanize - Root.cs",kind="package_delta",package=urbanize.id,
                        member="Urbanize/Urbanize - Root.cs",source_sha256=Engine.Hash(rootCs),
                        source_bytes=rootCs.Length,sha256=Engine.Hash(Bytes("patched output",510)),
                        bytes=510,patch="broken.pa30"}
                }};
            var target=Path.Combine(cache,"downloads",urbanize.sha256);
            Directory.CreateDirectory(target);File.Copy(archive,Path.Combine(target,"urbanize.zip"));
            var composer=new Composer(manifest,tools,cache) {HdModels=true};
            string prepared=null;Exception failure=null;
            try {composer.Prepare(game,iso,out prepared);}catch(Exception e) {failure=e;}
            Assert(Engine.Hash(exe)==before,"Original GTA SA executable must never be changed");
            if(optional) {
                Assert(ImportBoundary(failure),"Optional failed Urbanize delta should reach ISO import: "+failure);
                Assert(composer.Skipped.Contains("Urbanize"),"Urbanize omitted after patch failure");
                Assert(manifest.files.Length==1 && manifest.files[0].path=="gta_sa.exe",
                    "All optional Urbanize outputs removed from the prepared manifest");
                Assert(File.Exists(Path.Combine(prepared,"gta_sa.exe")) &&
                    Engine.Hash(Path.Combine(prepared,"gta_sa.exe"))==before,"Core game output preserved");
                Assert(!File.Exists(Path.Combine(prepared,"cleo","Urbanize","Urbanize.dat")) &&
                    !File.Exists(Path.Combine(prepared,"cleo","Urbanize","Urbanize - Root.cs")),
                    "Optional files already copied and failed output both removed");
            } else {
                Assert(failure is IOException && failure.Message.Contains("cleo/Urbanize/Urbanize - Root.cs"),
                    "Mandatory package delta still reports its failure: "+failure);
                Assert(failure.Data["SetupExitCode"] is int &&
                    (int)failure.Data["SetupExitCode"] == -2147483392,
                    "Mandatory broken delta returns exact simulated user code");
            }
        }
        results.Add("urbanize-optional-failed-delta-rollback");
    }
    static void Edition(string root,string name,Manifest manifest,string launcher,Action<string> fill,string kind,bool accepted) {
        var folder=Path.Combine(root,"editions",name);Directory.CreateDirectory(folder);fill(folder);
        var report=Editions.Identify(folder,manifest,launcher);
        Assert(report.kind==kind && report.accepted==accepted && !String.IsNullOrEmpty(report.message),name+": identified as "+report.kind+" accepted="+report.accepted+" ("+report.message+")");
    }
    static void EditionCases(string root,List<string> results) {
        var stock=Bytes("stock-steam",4096);var launcher=Engine.Hash(Bytes("own-launcher",2048));var future=Bytes("future-steam",4096);
        var exe = new Recipe { path="gta_sa.exe", kind="steam", source="gta-sa.exe", sha256=Engine.Hash(stock), bytes=stock.Length };
        var manifest=new Manifest {schema=1,packages=new Package[0],files=new[]{exe},profile=new ProfileIndex {schema=1,profile="edition identification",stock_steam_executable_sha256=Engine.Hash(stock)}};
        Edition(root,"stock",manifest,launcher,d=>File.WriteAllBytes(Path.Combine(d,"gta-sa.exe"),stock),"unknown",true);
        Edition(root,"unknown-build",manifest,launcher,d=>File.WriteAllBytes(Path.Combine(d,"gta-sa.exe"),future),"unknown",false);
        Edition(root,"launcher-already-installed",manifest,launcher,d=>File.WriteAllBytes(Path.Combine(d,"gta-sa.exe"),Bytes("own-launcher",2048)),"installed",false);
        Edition(root,"pending-journal",manifest,launcher,d=>{File.WriteAllBytes(Path.Combine(d,"gta-sa.exe"),stock);File.WriteAllText(Path.Combine(d,Engine.ReceiptName),"{}");},"installed",false);
        Edition(root,"definitive-edition",manifest,launcher,d=>{Directory.CreateDirectory(Path.Combine(d,"Gameface","Binaries","Win64"));File.WriteAllText(Path.Combine(d,"Gameface","Binaries","Win64","SanAndreas.exe"),"de");},"definitive",false);
        Edition(root,"no-executable",manifest,launcher,d=>{},"missing",false);
        var missingExe = Editions.Identify(Path.Combine(root,"editions","no-executable","gta_sa.exe"),manifest,launcher);
        Assert(missingExe.kind=="missing" && missingExe.message.Contains("Ese ejecutable"),"Missing file selection has specific guidance");
        var missingInFolder = Editions.Identify(Path.Combine(root,"editions","no-executable"),manifest,launcher);
        Assert(missingInFolder.kind=="missing" && missingInFolder.message.Contains("carpeta principal"),"Missing EXE in a directory explains which folder to select");
        Edition(root,"classic-name-only",manifest,launcher,d=>File.WriteAllBytes(Path.Combine(d,"gta_sa.exe"),stock),"unknown",true);
        manifest.profile.accepted_steam_executable_sha256=new[]{Engine.Hash(future)};
        Edition(root,"listed-without-recipe",manifest,launcher,d=>File.WriteAllBytes(Path.Combine(d,"gta-sa.exe"),future),"unknown",false);
        exe.alternatives = new[] { new RecipeSource { source_sha256=Engine.Hash(future), source_bytes=future.Length } };
        Edition(root,"listed-future-build",manifest,launcher,d=>File.WriteAllBytes(Path.Combine(d,"gta-sa.exe"),future),"unknown",true);
        Assert(Editions.IsUnsupportedRetailDisc(Editions.RetailDiscSha256, Editions.RetailDiscMd5),
            "Recognize the known original retail-disc executable");
        Assert(!Editions.IsUnsupportedRetailDisc(Engine.Hash(stock), Editions.RetailDiscMd5),
            "A familiar MD5 alone must not classify an unverified executable as the retail disc");
        Assert(!Editions.IsUnsupportedRetailDisc(Editions.RetailDiscSha256, Engine.Hash(stock)),
            "A familiar SHA alone must not override the version identity");
        results.Add("edition-identification");
    }
    static void ExecutableCompatibility(string root, List<string> results) {
        var game = Path.Combine(root, "variant");
        var cache = Path.Combine(root, "variant-cache");
        var tools = Path.Combine(cache, "tools");
        Directory.CreateDirectory(game);
        Directory.CreateDirectory(tools);
        CopyBootstrapFixture(tools);
        var canonical = new byte[4096];
        canonical[0] = (byte)'M';
        canonical[1] = (byte)'Z';
        canonical[0x3c] = 0x80;
        canonical[0x80] = (byte)'P';
        canonical[0x81] = (byte)'E';
        canonical[0x84] = 0x4c;
        canonical[0x85] = 1;
        canonical[0x98] = 0x0b;
        canonical[0x99] = 1;
        var originalDll = Bytes("owner-vorbis", 1024);
        var manifest = new Manifest { schema=1, packages=new Package[0],
            profile=new ProfileIndex { schema=1, profile="verified header fixture", stock_steam_executable_sha256=Engine.Hash(canonical) },
            files=new[] {
                new Recipe { path="gta_sa.exe", kind="steam", source="gta-sa.exe", sha256=Engine.Hash(canonical), bytes=canonical.Length },
                new Recipe { path="vorbisFileHooked.dll", kind="steam", source="vorbisFile.dll",
                    sha256=Engine.Hash(originalDll), bytes=originalDll.Length }
            }
        };
        var executable = Path.Combine(game, "My GTA.exe");
        var originalAlias = Path.Combine(game, "vorbisHooked.dll");
        File.WriteAllBytes(Path.Combine(game, "vorbisFile.dll"), Bytes("proxy", originalDll.Length));
        File.WriteAllBytes(originalAlias, originalDll);
        File.WriteAllBytes(executable, canonical);
        Func<string, bool> steamLibrary = delegate { return true; };
        Assert(Editions.Identify(executable, manifest, null, steamLibrary).compatibility=="renamed", "Exact executable renamed");
        var variant = (byte[])canonical.Clone();
        variant[0x96] ^= 0x20;
        File.WriteAllBytes(executable, variant);
        var report = Editions.Identify(executable, manifest, null, steamLibrary);
        Assert(report.accepted && report.compatibility=="large-address-aware" && report.mode=="standalone", "Header-only variant accepted outside Steam replacement");
        var scan = Composer.ScanOriginals(manifest, report, delegate { return false; }, delegate {});
        Assert(scan.Missing.Count==0 && scan.Files["vorbisFileHooked.dll"].source=="vorbisHooked.dll", "Original verified behind a proxy");
        var iso = Path.Combine(cache, "synthetic.iso");
        File.WriteAllText(iso, "fixture");
        string prepared = null;
        Exception failure = null;
        try { new Composer(manifest, tools, cache).Prepare(executable, iso, out prepared); }
        catch (Exception error) { failure = error; }
        Assert(ImportBoundary(failure), "Normalized copy reaches the fake ISO import: " + failure);
        Assert(Engine.Hash(Path.Combine(prepared, "gta_sa.exe"))==Engine.Hash(canonical), "Prepared executable exactly matches the manifest");
        Assert(Engine.Hash(executable)==Engine.Hash(variant), "User executable was not edited");
        Assert(!Directory.GetFiles(prepared, ".setup-executable-*.tmp").Any(), "Temporary normalized input was removed");
        var otherAlias = Path.Combine(game, "vorbisFileHooked.dll");
        File.Move(originalAlias, otherAlias);
        scan = Composer.ScanOriginals(manifest, report, delegate { return false; }, delegate {});
        Assert(scan.Missing.Count==0 && scan.Files["vorbisFileHooked.dll"].source=="vorbisFileHooked.dll", "Second verified Vorbis alias");
        File.WriteAllBytes(otherAlias, Bytes("wrong-original", originalDll.Length));
        scan = Composer.ScanOriginals(manifest, report, delegate { return false; }, delegate {});
        Assert(scan.Missing.SequenceEqual(new[] { "vorbisFile.dll" }), "Wrong same-size DLL is refused");
        var rejectedIso = Path.Combine(cache, "rejected.iso");
        File.WriteAllText(rejectedIso, "fixture");
        failure = null;
        try { new Composer(manifest, tools, cache).Prepare(executable, rejectedIso, out prepared); }
        catch (IOException error) { failure = error; }
        Assert(failure != null && failure.Message.Contains("vorbisHooked.dll") &&
            (string)failure.Data["SetupOriginals"]=="vorbisFile.dll", "Vorbis mismatch is diagnosed before the ISO check");
        variant[512] ^= 1;
        File.WriteAllBytes(executable, variant);
        Assert(!Editions.Identify(executable, manifest, null, steamLibrary).accepted, "Header flag cannot hide modified code");
        results.Add("verified-executable-alias-laa-and-vorbis");
    }
    // A copied source is allowed to vary by edition; a patched or executable
    // input is not. These are synthetic files, not a compatibility certification.
    static void UncataloguedCopiedOriginals(string root,List<string> results) {
        var game=Path.Combine(root,"uncatalogued-copies");
        Directory.CreateDirectory(Path.Combine(game,"audio","sfx"));
        Directory.CreateDirectory(Path.Combine(game,"movies"));
        Directory.CreateDirectory(Path.Combine(game,"text"));
        var exe=Bytes("stock executable",4096);
        var other=Bytes("stock critical data",128);
        var audio=Bytes("different edition audio",8192);
        var ini=Bytes("different stream configuration",256);
        var intro=Bytes("localized intro movie",4096);
        var logo=Bytes("localized logo movie",2048);
        var american=Bytes("owner american text",512);
        var french=Bytes("owner french text",512);
        var german=Bytes("owner german text",512);
        var italian=Bytes("owner italian text",512);
        File.WriteAllBytes(Path.Combine(game,"gta_sa.exe"),exe);
        File.WriteAllBytes(Path.Combine(game,"audio","sfx","SCRIPT"),audio);
        File.WriteAllBytes(Path.Combine(game,"stream.ini"),ini);
        File.WriteAllBytes(Path.Combine(game,"movies","GTAtitles.mpg"),intro);
        File.WriteAllBytes(Path.Combine(game,"movies","Logo.mpg"),logo);
        File.WriteAllBytes(Path.Combine(game,"text","american.gxt"),american);
        File.WriteAllBytes(Path.Combine(game,"text","french.gxt"),french);
        File.WriteAllBytes(Path.Combine(game,"text","german.gxt"),german);
        File.WriteAllBytes(Path.Combine(game,"text","italian.gxt"),italian);
        File.WriteAllBytes(Path.Combine(game,"main.scm"),Bytes("wrong critical script",128));
        var files=new[] {
            new Recipe {path="gta_sa.exe",kind="steam",source="gta_sa.exe",sha256=Engine.Hash(exe),bytes=exe.Length},
            new Recipe {path="audio/sfx/SCRIPT",kind="steam",source="audio/sfx/SCRIPT",sha256=Engine.Hash(Bytes("catalogued audio",8192)),bytes=8192},
            new Recipe {path="stream.ini",kind="steam",source="stream.ini",sha256=Engine.Hash(Bytes("catalogued ini",256)),bytes=256},
            new Recipe {path="movies/GTAtitles.mpg",kind="steam",source="movies/GTAtitles.mpg",sha256=Engine.Hash(Bytes("catalogued movie",4096)),bytes=4096},
            new Recipe {path="movies/Logo.mpg",kind="steam",source="movies/Logo.mpg",sha256=Engine.Hash(Bytes("catalogued logo",2048)),bytes=2048},
            new Recipe {path="text/american.gxt",kind="steam",source="text/american.gxt",sha256=Engine.Hash(Bytes("catalogued american",512)),bytes=512},
            new Recipe {path="text/french.gxt",kind="steam",source="text/french.gxt",sha256=Engine.Hash(Bytes("catalogued french",512)),bytes=512},
            new Recipe {path="text/german.gxt",kind="steam",source="text/german.gxt",sha256=Engine.Hash(Bytes("catalogued german",512)),bytes=512},
            new Recipe {path="text/italian.gxt",kind="steam",source="text/italian.gxt",sha256=Engine.Hash(Bytes("catalogued italian",512)),bytes=512},
            new Recipe {path="main.scm",kind="steam",source="main.scm",sha256=Engine.Hash(other),bytes=other.Length}
        };
        var manifest=new Manifest {schema=1,packages=new Package[0],files=files,
            profile=new ProfileIndex{schema=1,profile="copy fixture",stock_steam_executable_sha256=Engine.Hash(exe)}};
        var report=Editions.Identify(game,manifest,null);
        Assert(report.accepted,"fixture executable recognized");
        var scan=Composer.ScanOriginals(manifest,report,delegate{return false;},delegate{});
        Assert(scan.Missing.SequenceEqual(new[]{"main.scm"}),"critical script still requires known hash");
        Assert(scan.Files["audio/sfx/SCRIPT"].sha256==Engine.Hash(audio),"different audio edition copied with its actual hash");
        Assert(scan.Files["stream.ini"].sha256==Engine.Hash(ini),"different stream ini copied with its actual hash");
        Assert(scan.Uncatalogued.Contains("audio/sfx/SCRIPT") && scan.Uncatalogued.Contains("stream.ini"),
            "uncatalogued copies are reported");
        foreach(var input in new[] {
            Tuple.Create("movies/GTAtitles.mpg",intro),Tuple.Create("movies/Logo.mpg",logo),
            Tuple.Create("text/american.gxt",american),Tuple.Create("text/french.gxt",french),
            Tuple.Create("text/german.gxt",german),Tuple.Create("text/italian.gxt",italian)
        }) {
            Assert(scan.Files[input.Item1].sha256==Engine.Hash(input.Item2),
                input.Item1+": unlisted owner media/language file is copied unchanged");
            Assert(scan.Uncatalogued.Contains(input.Item1),
                input.Item1+": unlisted owner file is noted separately from missing files");
        }
        Assert(!Composer.CanCopyUnrecognizedOriginal(files[0]) &&
            !Composer.CanCopyUnrecognizedOriginal(files.Single(x=>x.path=="main.scm")),
            "critical scripts and game executables still need known hashes");
        Assert(!Composer.CanCopyUnrecognizedOriginal(new Recipe {path="text/main.scm",source="text/main.scm",kind="steam"}) &&
            !Composer.CanCopyUnrecognizedOriginal(new Recipe {path="movies/GTAtitles.mpg",source="movies/GTAtitles.mpg",kind="steam_delta"}),
            "only copy-only media/language files may bypass catalogued hashes");
        File.Delete(Path.Combine(game,"stream.ini"));
        File.Delete(Path.Combine(game,"text","german.gxt"));
        scan=Composer.ScanOriginals(manifest,report,delegate{return false;},delegate{});
        Assert(scan.Missing.SequenceEqual(new[]{"stream.ini","main.scm"}),
            "missing language no longer blocks installation; missing configuration and changed script still block");
        Assert(scan.EnglishFallbacks.SequenceEqual(new[]{"text/german.gxt"}) &&
            scan.Files["text/german.gxt"].source=="text/american.gxt" &&
            scan.Files["text/german.gxt"].sha256==Engine.Hash(american),
            "missing translation uses the owner's English file with its measured hash");
        Assert(scan.Files["text/french.gxt"].sha256==Engine.Hash(french),
            "present translation must win over the English fallback");

        File.WriteAllBytes(Path.Combine(game,"text","german.gxt"),new byte[0]);
        scan=Composer.ScanOriginals(manifest,report,delegate{return false;},delegate{});
        Assert(scan.EnglishFallbacks.Contains("text/german.gxt"),"empty translation is replaced in the prepared copy");

        File.Delete(Path.Combine(game,"text","american.gxt"));
        scan=Composer.ScanOriginals(manifest,report,delegate{return false;},delegate{});
        Assert(scan.Missing.Contains("text/american.gxt") && scan.Missing.Contains("text/german.gxt") &&
            scan.EnglishFallbacks.Count==0, "the English file remains required");
        results.Add("uncatalogued-copy-only-originals");
    }
    static void MakeDelta(string tool,string source,string target,string patch) {
        using(var process=Process.Start(new ProcessStartInfo(tool,"make \""+source+"\" \""+target+"\" \""+patch+"\""){UseShellExecute=false,CreateNoWindow=true})){
            process.WaitForExit();Assert(process.ExitCode==0,"Fixture delta not built");
        }
    }
    // One output reached from two Steam builds through two verified deltas.
    static void AlternativeDelta(string root,string deltaTool,string name,bool listed,bool withAlternative,bool sourceIsAlternative,bool expectPrepared) {
        var folder=Path.Combine(root,name);Directory.CreateDirectory(folder);
        var tools=Path.Combine(folder,"tools");Directory.CreateDirectory(Path.Combine(tools,"patches"));
        File.Copy(deltaTool,Path.Combine(tools,"DeltaTool.exe"));
        CopyBootstrapFixture(tools);
        var inputs=Path.Combine(folder,"inputs");Directory.CreateDirectory(inputs);
        var stock=Path.Combine(inputs,"stock.bin");var other=Path.Combine(inputs,"other.bin");var output=Path.Combine(inputs,"one-zero.bin");
        var target=Bytes("one-zero-output",65536);var stockBytes=Bytes("stock-steam-build",49152);var otherBytes=(byte[])stockBytes.Clone();
        for(int i=4096;i<8192;i++)otherBytes[i]^=0x5a;
        File.WriteAllBytes(stock,stockBytes);File.WriteAllBytes(other,otherBytes);File.WriteAllBytes(output,target);
        MakeDelta(deltaTool,stock,output,Path.Combine(tools,"patches","stock.pa30"));
        MakeDelta(deltaTool,other,output,Path.Combine(tools,"patches","other.pa30"));
        var recipe=new Recipe {path="gta_sa.exe",kind="steam_delta",source="gta-sa.exe",source_sha256=Engine.Hash(stock),source_bytes=stockBytes.Length,patch="stock.pa30",sha256=Engine.Hash(output),bytes=target.Length,components=new string[0]};
        if(withAlternative)recipe.alternatives=new[]{new RecipeSource {name="Steam alternativa (prueba)",source_sha256=Engine.Hash(other),source_bytes=otherBytes.Length,patch="other.pa30"}};
        var manifest=new Manifest {schema=1,packages=new Package[0],files=new[]{recipe},profile=new ProfileIndex {schema=1,profile="alternative delta",stock_steam_executable_sha256=Engine.Hash(stock)}};
        if(listed)manifest.profile.accepted_steam_executable_sha256=new[]{Engine.Hash(other)};
        var steam=Path.Combine(folder,"steam");Directory.CreateDirectory(steam);
        var exe=Path.Combine(steam,"gta-sa.exe");File.Copy(sourceIsAlternative?other:stock,exe);var before=Engine.Hash(exe);
        var iso=Path.Combine(folder,"synthetic.iso");File.WriteAllText(iso,"unit fixture, not an owned disc");
        var cache=Path.Combine(folder,"cache");Directory.CreateDirectory(cache);
        bool reachedIso=false;Exception failure=null;string prepared=null;
        var composer=new Composer(manifest,tools,cache){Progress=delegate(long a,long b,string message){if(message.StartsWith("Preparando Delirium"))reachedIso=true;}};
        try{composer.Prepare(steam,iso,out prepared);}catch(Exception e){failure=e;}
        Assert(Engine.Hash(exe)==before,name+": Steam executable changed");
        if(expectPrepared) {
            Assert(reachedIso && ImportBoundary(failure),name+": did not reach the ISO boundary: "+failure);
            Assert(Engine.Hash(Path.Combine(prepared,"gta_sa.exe"))==recipe.sha256,name+": verified output not reproduced");
        } else Assert(!reachedIso && failure is IOException,name+": unexpected result: "+failure);
    }
    // A PC 1.0 copy: different file names and bytes, one game. Files equal
    // in both editions need nothing; differing ones are copied or patched.
    static void ClassicCopy(string root,string deltaTool,List<string> results) {
        var folder=Path.Combine(root,"classic-copy");Directory.CreateDirectory(folder);
        var tools=Path.Combine(folder,"tools");Directory.CreateDirectory(Path.Combine(tools,"patches"));
        File.Copy(deltaTool,Path.Combine(tools,"DeltaTool.exe"));
        CopyBootstrapFixture(tools);
        var inputs=Path.Combine(folder,"inputs");Directory.CreateDirectory(inputs);
        var steamExe=Bytes("steam-exe",40960);var classicExe=Bytes("classic-exe",65536);var output=(byte[])classicExe.Clone();output[60]^=0x20;
        var steamAudio=Bytes("steam-cut-radio",8192);var classicAudio=Bytes("classic-full-radio",12288);var shared=Bytes("shared-map",4096);
        File.WriteAllBytes(Path.Combine(inputs,"steam.exe"),steamExe);File.WriteAllBytes(Path.Combine(inputs,"classic.exe"),classicExe);File.WriteAllBytes(Path.Combine(inputs,"out.exe"),output);
        MakeDelta(deltaTool,Path.Combine(inputs,"steam.exe"),Path.Combine(inputs,"out.exe"),Path.Combine(tools,"patches","steam.pa30"));
        MakeDelta(deltaTool,Path.Combine(inputs,"classic.exe"),Path.Combine(inputs,"out.exe"),Path.Combine(tools,"patches","classic.pa30"));
        Func<byte[],string> h=delegate(byte[] b){return Engine.Hash(b);};
        var exe=new Recipe {path="gta_sa.exe",kind="steam_delta",source="gta-sa.exe",source_sha256=h(steamExe),source_bytes=steamExe.Length,patch="steam.pa30",sha256=h(output),bytes=output.Length,components=new string[0],
            alternatives=new[]{
                new RecipeSource{source="gta_sa.exe",source_sha256=h(classicExe),source_bytes=classicExe.Length,patch="classic.pa30"},
                new RecipeSource{source="gta-sa.exe",source_sha256=h(classicExe),source_bytes=classicExe.Length,patch="classic.pa30"},
                new RecipeSource{source="gta_sa.exe",source_sha256=h(output),source_bytes=output.Length}}};
        var audio=new Recipe {path="audio/streams/CH",kind="steam",source="audio/streams/CH",sha256=h(steamAudio),bytes=steamAudio.Length,components=new string[0],
            alternatives=new[]{new RecipeSource{name="PC 1.0 US",source_sha256=h(classicAudio),source_bytes=classicAudio.Length}}};
        var map=new Recipe {path="data/maps/shared.ipl",kind="steam",source="data/maps/shared.ipl",sha256=h(shared),bytes=shared.Length,components=new string[0]};
        var manifest=new Manifest {schema=1,packages=new Package[0],files=new[]{exe,audio,map},profile=new ProfileIndex {schema=1,profile="classic copy",stock_steam_executable_sha256=h(steamExe)}};
        Action<string,Action<string>,bool,string,string> run=delegate(string name,Action<string> fill,bool expect,string exeOut,string audioOut) {
            var game=Path.Combine(folder,name);Directory.CreateDirectory(Path.Combine(game,"audio","streams"));Directory.CreateDirectory(Path.Combine(game,"data","maps"));
            File.WriteAllBytes(Path.Combine(game,"data","maps","shared.ipl"),shared);fill(game);
            var before=Directory.GetFiles(game,"*",SearchOption.AllDirectories).ToDictionary(x=>x,x=>Engine.Hash(x));
            var report=Editions.Identify(game,manifest,null,delegate(string x){return false;});
            var cache=Path.Combine(folder,name+"-cache");Directory.CreateDirectory(cache);
            var iso=Path.Combine(folder,"synthetic.iso");if(!File.Exists(iso))File.WriteAllText(iso,"unit fixture, not an owned disc");
            bool reachedIso=false;Exception failure=null;string prepared=null;
            var composer=new Composer(manifest,tools,cache){Progress=delegate(long a,long b,string m){if(m.StartsWith("Preparando Delirium"))reachedIso=true;}};
            try{composer.Prepare(game,iso,out prepared);}catch(Exception e){failure=e;}
            foreach(var item in before)Assert(Engine.Hash(item.Key)==item.Value,name+": game file changed "+item.Key);
            if(expect) {
                Assert(report.accepted && report.mode=="standalone",name+": not accepted as standalone: "+report.message);
                Assert(reachedIso && ImportBoundary(failure),name+": did not reach the ISO boundary: "+failure);
                Assert(Engine.Hash(Path.Combine(prepared,"gta_sa.exe"))==exeOut,name+": executable output");
                Assert(Engine.Hash(Path.Combine(prepared,"audio","streams","CH"))==audioOut,name+": audio kept as the owner's edition");
                Assert(Engine.Hash(Path.Combine(prepared,"data","maps","shared.ipl"))==h(shared),name+": shared file");
            } else Assert(!reachedIso && failure is IOException,name+": unexpected: "+failure);
            results.Add(name);
        };
        run("classic-pc-copy",g=>{File.WriteAllBytes(Path.Combine(g,"gta_sa.exe"),classicExe);File.WriteAllBytes(Path.Combine(g,"audio","streams","CH"),classicAudio);},true,h(output),h(classicAudio));
        run("classic-already-output",g=>{File.WriteAllBytes(Path.Combine(g,"gta_sa.exe"),output);File.WriteAllBytes(Path.Combine(g,"audio","streams","CH"),classicAudio);},true,h(output),h(classicAudio));
        run("mixed-steam-data-classic-exe",g=>{File.WriteAllBytes(Path.Combine(g,"gta_sa.exe"),classicExe);File.WriteAllBytes(Path.Combine(g,"audio","streams","CH"),steamAudio);},true,h(output),h(steamAudio));
        var unlistedAudio=Bytes("someone-else-radio",12288);
        run("different-audio-edition",g=>{File.WriteAllBytes(Path.Combine(g,"gta_sa.exe"),classicExe);File.WriteAllBytes(Path.Combine(g,"audio","streams","CH"),unlistedAudio);},true,h(output),h(unlistedAudio));
        run("modified-critical-map",g=>{File.WriteAllBytes(Path.Combine(g,"gta_sa.exe"),classicExe);File.WriteAllBytes(Path.Combine(g,"audio","streams","CH"),steamAudio);File.WriteAllBytes(Path.Combine(g,"data","maps","shared.ipl"),Bytes("altered shared map",4096));},false,null,null);
        run("missing-data-file",g=>{File.WriteAllBytes(Path.Combine(g,"gta_sa.exe"),classicExe);},false,null,null);
        // Downgraded Steam folder: 1.0 bytes under the Steam name.
        var downgraded=Path.Combine(folder,"downgraded-steam");Directory.CreateDirectory(downgraded);File.WriteAllBytes(Path.Combine(downgraded,"gta-sa.exe"),classicExe);
        Assert(Editions.AcceptedExecutables(manifest).Contains(h(classicExe)),"Downgraded Steam executable can be journaled and restored");
        Assert(Editions.Identify(downgraded,manifest,null,delegate(string x){return true;}).mode=="steam","Downgraded copy inside a Steam library keeps the Steam button");
        results.Add("downgraded-steam-folder");
    }
    static void StandaloneCases(string root,List<string> results) {
        var folder=Path.Combine(root,"standalone");Directory.CreateDirectory(folder);
        var game=Path.Combine(folder,"game");Directory.CreateDirectory(game);File.WriteAllText(Path.Combine(game,"gta_sa.exe"),"owner game, only read");
        var prepared=Path.Combine(folder,"prepared");Directory.CreateDirectory(Path.Combine(prepared,"modloader"));
        File.WriteAllText(Path.Combine(prepared,"gta_sa.exe"),"prepared executable");File.WriteAllText(Path.Combine(prepared,"modloader","mod.asi"),"prepared mod");
        var index=new ProfileIndex {schema=1,profile="standalone fixture",native_save_path_limit_bytes=104,stock_steam_executable_sha256=new string('0',64),
            files=new[]{"gta_sa.exe","modloader/mod.asi"}.Select(x=>new ProfileFile{path=x,sha256=Engine.Hash(Path.Combine(prepared,x)),bytes=new FileInfo(Path.Combine(prepared,x)).Length,components=new string[0]}).ToArray()};
        index.total_bytes=index.files.Sum(x=>x.bytes);
        Directory.CreateDirectory(Path.Combine(prepared,"userfiles"));File.WriteAllText(Path.Combine(prepared,"userfiles","GTASAsf2.b"),"carried save");
        var links=Path.Combine(folder,"desktop");Directory.CreateDirectory(links);
        var destination=Path.Combine(folder,"SA-Delirium");
        var gameHash=Engine.Hash(Path.Combine(game,"gta_sa.exe"));
        bool refused=false;try{Standalone.Install(index,prepared,game,Path.Combine(game,"mod"),new[]{links},delegate{},delegate{return false;});}catch(IOException){refused=true;}
        Assert(refused,"Destination inside the game folder refused");
        var receipt=Standalone.Install(index,prepared,game,destination,new[]{links},delegate{},delegate{return false;});
        Assert(receipt.State=="installed" && receipt.Mode=="standalone","Standalone install committed");
        foreach(var f in index.files)Assert(Engine.Hash(Path.Combine(destination,"SA",f.path))==f.sha256,"Exact profile file "+f.path);
        Assert(File.Exists(Path.Combine(links,Standalone.ShortcutName)) && receipt.Shortcuts.Length==1,"Shortcut created");
        Assert(File.ReadAllText(Path.Combine(destination,"SA","userfiles","GTASAsf2.b"))=="carried save","Carried save installed with the profile");
        Assert(Engine.Hash(Path.Combine(game,"gta_sa.exe"))==gameHash && Directory.GetFiles(game).Length==1,"Game folder only read");
        refused=false;try{Standalone.Install(index,prepared,game,destination,new[]{links},delegate{},delegate{return false;});}catch(IOException){refused=true;}
        Assert(refused,"Second install over an existing one refused");
        File.WriteAllText(Path.Combine(destination,"SA","userfiles.txt"),"new progress");
        var restored=Standalone.Restore(destination);
        Assert(restored.State=="restored" && !File.Exists(Path.Combine(links,Standalone.ShortcutName)),"Restore removes our shortcut");
        Assert(File.ReadAllText(Path.Combine(restored.RetainedProfile,"userfiles.txt"))=="new progress","Restore keeps the profile and its progress");
        Assert(!Directory.Exists(Path.Combine(destination,"SA")) && !Standalone.Installed(destination),"Journal archived after restore");
        // A shortcut with the same name that is not ours is never touched.
        File.WriteAllText(Path.Combine(links,Standalone.ShortcutName),"not a shortcut of ours");
        var other=Path.Combine(folder,"SA-Delirium-2");
        refused=false;try{Standalone.Install(index,prepared,game,other,new[]{links},delegate{},delegate{return false;});}catch(Exception){refused=true;}
        Assert(File.ReadAllText(Path.Combine(links,Standalone.ShortcutName))=="not a shortcut of ours","Foreign file with our shortcut name untouched");
        results.Add("standalone-install-restore");
    }
    static void ShortcutENotImplFallback(string root,List<string> results) {
        var folder=Path.Combine(root,"shortcut-e-notimpl");var game=Path.Combine(folder,"game");
        var prepared=Path.Combine(folder,"prepared");var links=Path.Combine(folder,"desktop");
        var destination=Path.Combine(folder,"SA-Delirium");
        Directory.CreateDirectory(game);Directory.CreateDirectory(prepared);Directory.CreateDirectory(links);
        File.WriteAllText(Path.Combine(game,"gta_sa.exe"),"owner game, read only");
        var exe=Path.Combine(prepared,"gta_sa.exe");File.WriteAllText(exe,"prepared gta executable");
        var bytes=new FileInfo(exe).Length;var hash=Engine.Hash(exe);
        var index=new ProfileIndex {schema=1,profile="shortcut fallback",native_save_path_limit_bytes=0,
            stock_steam_executable_sha256=new string('0',64),
            files=new[]{new ProfileFile{path="gta_sa.exe",bytes=bytes,sha256=hash,components=new string[0]}},
            total_bytes=bytes};
        var prior=Standalone.ShortcutWriter;
        Receipt receipt=null;
        try {
            Standalone.ShortcutWriter=delegate(string link,string target,string working) {
                throw new NotImplementedException("Synthetic WScript.Shell E_NOTIMPL");
            };
            receipt=Standalone.Install(index,prepared,game,destination,new[]{links},delegate{},delegate{return false;});
        } finally { Standalone.ShortcutWriter=prior; }
        Assert(receipt!=null && receipt.State=="installed","E_NOTIMPL while creating a shortcut must not abort the installation");
        Assert(receipt.FallbackLaunchers!=null && receipt.FallbackLaunchers.Length==1,"Fallback launcher is recorded in receipt");
        var launcher=receipt.FallbackLaunchers[0];
        Assert(File.Exists(launcher) && Path.GetFileName(launcher)==Standalone.FallbackLauncherName,
            "Fallback command launcher is created in the selected shortcut folder");
        var script=File.ReadAllText(launcher);
        Assert(script.Contains("cd /d \""+Path.Combine(destination,"SA")+"\"") &&
            script.Contains("start \"\" \"gta_sa.exe\""),"Fallback launcher uses the prepared profile as working directory");
        var restored=Standalone.Restore(destination);
        Assert(restored.State=="restored" && !File.Exists(launcher),
            "Restore removes only the recorded fallback launcher");
        Assert(File.Exists(Path.Combine(restored.RetainedProfile,"gta_sa.exe")),
            "Restore retains the installed game profile");
        // Pre-existing shortcut file when WScript.Shell returns E_NOTIMPL must neither
        // abort Install nor break Restore, and must leave the pre-existing file untouched.
        var existingLink=Path.Combine(links,Standalone.ShortcutName);
        File.WriteAllText(existingLink,"pre-existing link");
        var destination2=Path.Combine(folder,"SA-Delirium-ExistingLink");
        var priorReader=Standalone.ShortcutReader;
        Receipt receipt2=null;
        try {
            Standalone.ShortcutReader=delegate(string link) {
                throw new NotImplementedException("Synthetic WScript.Shell E_NOTIMPL on read");
            };
            Standalone.ShortcutWriter=delegate(string link,string target,string working) {
                throw new NotImplementedException("Synthetic WScript.Shell E_NOTIMPL on write");
            };
            receipt2=Standalone.Install(index,prepared,game,destination2,new[]{links},delegate{},delegate{return false;});
            Assert(receipt2!=null && receipt2.State=="installed","E_NOTIMPL while inspecting an existing shortcut must not abort install");
            Assert(File.ReadAllText(existingLink)=="pre-existing link","Pre-existing shortcut file remains untouched");
            Assert(receipt2.FallbackLaunchers!=null && receipt2.FallbackLaunchers.Length==1,"Fallback launcher created despite pre-existing link E_NOTIMPL");
            receipt2.Shortcuts=new[]{existingLink};
            Json.Write(Path.Combine(destination2,Engine.ReceiptName),receipt2);
            var restored2=Standalone.Restore(destination2);
            Assert(restored2.State=="restored" && File.ReadAllText(existingLink)=="pre-existing link",
                "Restore tolerates E_NOTIMPL on ShortcutReader without deleting unverified link");
        } finally {
            Standalone.ShortcutReader=priorReader;
            Standalone.ShortcutWriter=prior;
        }
        // Wine/stripped COM environments may also throw COMException REGDB_E_CLASSNOTREG (0x80040154).
        var destination3=Path.Combine(folder,"SA-Delirium-ClassNotReg");
        var links3=Path.Combine(folder,"desktop3");Directory.CreateDirectory(links3);
        Receipt receipt3=null;
        try {
            Standalone.ShortcutWriter=delegate(string link,string target,string working) {
                throw new System.Runtime.InteropServices.COMException("Synthetic REGDB_E_CLASSNOTREG", unchecked((int)0x80040154));
            };
            receipt3=Standalone.Install(index,prepared,game,destination3,new[]{links3},delegate{},delegate{return false;});
        } finally { Standalone.ShortcutWriter=prior; }
        Assert(receipt3!=null && receipt3.State=="installed" && receipt3.FallbackLaunchers!=null && receipt3.FallbackLaunchers.Length==1,
            "REGDB_E_CLASSNOTREG while creating shortcut falls back to command launcher without rollback");
        results.Add("standalone-shortcut-e-notimpl-fallback");
    }
    // Self-contained SADP v1 patches must apply in-process without calling DeltaTool.exe or msdelta.dll,
    // fixing -2147483392 (0x80000100 EXCEPTION_WINE_STUB) on Wine/Proton for both steam_delta and package_delta.
    static void PortableDeltaWithoutMsDelta(string root,List<string> results) {
        var folder=Path.Combine(root,"sadp-no-msdelta");
        var game=Path.Combine(folder,"game");
        var tools=Path.Combine(folder,"tools");
        var patches=Path.Combine(tools,"patches");
        var cache=Path.Combine(folder,"cache");
        var inputs=Path.Combine(folder,"inputs");
        Directory.CreateDirectory(game);Directory.CreateDirectory(patches);Directory.CreateDirectory(cache);Directory.CreateDirectory(inputs);
        foreach(var tool in new[]{"7z.exe","7z.dll"})
            File.Copy(Path.Combine(@"C:\Program Files\7-Zip",tool),Path.Combine(tools,tool));
        CopyBootstrapFixture(tools);
        // Install a deliberately failing DeltaTool.exe returning -2147483392 (0x80000100) to prove SADP never calls it.
        File.Copy(Assembly.GetExecutingAssembly().Location,Path.Combine(tools,"DeltaTool.exe"));

        var hoodlum=Bytes("hoodlum-1.0-us-pe",65536);
        var laa=(byte[])hoodlum.Clone();laa[0x156]^=0x20;
        var srcExe=Path.Combine(inputs,"hoodlum.exe");var dstExe=Path.Combine(inputs,"laa.exe");
        File.WriteAllBytes(srcExe,hoodlum);File.WriteAllBytes(dstExe,laa);
        DeltaPatch.Create(srcExe,dstExe,Path.Combine(patches,"hoodlum.sadelta"));

        // Shifted/inserted/deleted binary file for steam_delta + package_delta
        var origDat=Bytes("original-script-img",8192);
        var modDat=new byte[9000];
        Array.Copy(origDat,0,modDat,0,3000);
        var ins=Bytes("inserted-block",808);Array.Copy(ins,0,modDat,3000,ins.Length);
        Array.Copy(origDat,3000,modDat,3000+ins.Length,origDat.Length-3000);
        modDat[7500]^=0x55;
        var srcDat=Path.Combine(inputs,"orig.dat");var dstDat=Path.Combine(inputs,"mod.dat");
        File.WriteAllBytes(srcDat,origDat);File.WriteAllBytes(dstDat,modDat);
        DeltaPatch.Create(srcDat,dstDat,Path.Combine(patches,"script.sadelta"));

        // Corrupt/wrong-source rejection unit checks on DeltaPatch directly
        var wrongSrc=Path.Combine(inputs,"wrong.exe");
        var badBytes=(byte[])hoodlum.Clone();badBytes[10]^=1;File.WriteAllBytes(wrongSrc,badBytes);
        bool rejectedWrong=false;
        try{DeltaPatch.Apply(wrongSrc,Path.Combine(patches,"hoodlum.sadelta"),Path.Combine(inputs,"bad1.out"));}catch(IOException){rejectedWrong=true;}
        Assert(rejectedWrong && !File.Exists(Path.Combine(inputs,"bad1.out")),"SADP rejects wrong source SHA-256");

        var corruptPatch=Path.Combine(inputs,"corrupt.sadelta");
        var pBytes=File.ReadAllBytes(Path.Combine(patches,"hoodlum.sadelta"));
        pBytes[112]^=0xff;File.WriteAllBytes(corruptPatch,pBytes);
        bool rejectedCorrupt=false;
        try{DeltaPatch.Apply(srcExe,corruptPatch,Path.Combine(inputs,"bad2.out"));}catch(Exception){rejectedCorrupt=true;}
        Assert(rejectedCorrupt && !File.Exists(Path.Combine(inputs,"bad2.out")),"SADP rejects corrupted patch stream");

        // End-to-end Composer.Prepare with failing DeltaTool.exe (-2147483392) MUST succeed through SADP!
        File.WriteAllBytes(Path.Combine(game,"gta_sa.exe"),hoodlum);
        File.WriteAllBytes(Path.Combine(game,"script.img"),origDat);
        var iso=Path.Combine(folder,"synthetic.iso");File.WriteAllText(iso,"unit fixture");
        var manifest=new Manifest {
            schema=1, packages=new Package[0],
            profile=new ProfileIndex{schema=1,profile="sadp fixture",stock_steam_executable_sha256=Engine.Hash(hoodlum)},
            files=new[]{
                new Recipe{path="gta_sa.exe",kind="steam_delta",source="gta_sa.exe",source_sha256=Engine.Hash(hoodlum),source_bytes=hoodlum.Length,
                    patch="hoodlum.sadelta",sha256=Engine.Hash(laa),bytes=laa.Length,components=new string[0]},
                new Recipe{path="script.img",kind="steam_delta",source="script.img",source_sha256=Engine.Hash(origDat),source_bytes=origDat.Length,
                    patch="script.sadelta",sha256=Engine.Hash(modDat),bytes=modDat.Length,components=new string[0]}
            }
        };
        string prepared=null;Exception failure=null;
        try{new Composer(manifest,tools,cache).Prepare(game,iso,out prepared);}catch(Exception e){failure=e;}
        Assert(ImportBoundary(failure),"SADP steam_delta reached ISO boundary despite broken DeltaTool (-2147483392): "+failure);
        Assert(Engine.Hash(Path.Combine(prepared,"gta_sa.exe"))==Engine.Hash(laa),"SADP prepared exact gta_sa.exe without msdelta");
        Assert(Engine.Hash(Path.Combine(prepared,"script.img"))==Engine.Hash(modDat),"SADP prepared exact script.img without msdelta");
        Assert(Engine.Hash(Path.Combine(game,"gta_sa.exe"))==Engine.Hash(hoodlum),"Owner gta_sa.exe untouched");
        results.Add("sadp-portable-delta-without-msdelta");
    }
    // Full preparation with test doubles for the ISO importer and probe:
    // the profile index must record the edition actually used, and a
    // missing DirectX runtime must stop an unattended install clearly.
    static void FullPreparation(string root,List<string> results) {
        foreach(var name in new[]{"full-preparation-index","directx-missing-unattended","invalid-iso-before-preparation"}) {
            var missing=name=="directx-missing-unattended";
            var invalid=name=="invalid-iso-before-preparation";
            var folder=Path.Combine(root,name);var tools=Path.Combine(folder,"tools");Directory.CreateDirectory(tools);
            CopyBootstrapFixture(tools);File.Copy(Assembly.GetExecutingAssembly().Location,Path.Combine(tools,"RendererProbe.exe"));
            var steamAudio=Bytes("steam-cut-radio",8192);var classicAudio=Bytes("classic-full-radio",12288);var exeBytes=Bytes("game-exe",20480);
            var exe=new Recipe{path="gta_sa.exe",kind="steam",source="gta-sa.exe",sha256=Engine.Hash(exeBytes),bytes=exeBytes.Length,components=new string[0],
                alternatives=new[]{new RecipeSource{source="gta_sa.exe",source_sha256=Engine.Hash(exeBytes),source_bytes=exeBytes.Length}}};
            var audio=new Recipe{path="audio/streams/CH",kind="steam",source="audio/streams/CH",sha256=Engine.Hash(steamAudio),bytes=steamAudio.Length,components=new string[0],
                alternatives=new[]{new RecipeSource{name="PC 1.0 US",source_sha256=Engine.Hash(classicAudio),source_bytes=classicAudio.Length}}};
            var englishBytes=Bytes("owner english",1024);
            const string english="text/american.gxt";
            var languages=new[]{"text/french.gxt","text/german.gxt","text/italian.gxt","text/spanish.gxt"};
            var textRecipes=languages.Concat(new[]{english}).Select(path=>new Recipe {
                path=path,kind="steam",source=path,sha256=Engine.Hash(Bytes(path,1100)),bytes=1100,components=new string[0]
            });
            var manifest=new Manifest{schema=1,packages=new Package[0],
                files=new[]{exe,audio}.Concat(textRecipes).ToArray(),prepare_legacy_directx=true,
                profile=new ProfileIndex{schema=1,profile="full preparation",stock_steam_executable_sha256=new string('a',64)}};
            var game=Path.Combine(folder,"game");Directory.CreateDirectory(Path.Combine(game,"audio","streams"));
            Directory.CreateDirectory(Path.Combine(game,"text"));
            File.WriteAllBytes(Path.Combine(game,english),englishBytes);
            File.WriteAllBytes(Path.Combine(game,"gta_sa.exe"),exeBytes);File.WriteAllBytes(Path.Combine(game,"audio","streams","CH"),classicAudio);
            var iso=Path.Combine(folder,invalid?"rejected.iso":"synthetic.iso");File.WriteAllText(iso,"unit fixture");
            var cache=Path.Combine(folder,"cache");Directory.CreateDirectory(cache);
            Environment.SetEnvironmentVariable("FAKE_DIRECTX_MISSING",missing?"1":null);
            Environment.SetEnvironmentVariable("FAKE_BOOTSTRAP_IMPORT","1");
            Exception failure=null;string prepared=null;ProfileIndex index=null;
            try{index=new Composer(manifest,tools,cache){Unattended=true}.Prepare(game,iso,out prepared);}catch(Exception e){failure=e;}
            finally {
                Environment.SetEnvironmentVariable("FAKE_DIRECTX_MISSING",null);
                Environment.SetEnvironmentVariable("FAKE_BOOTSTRAP_IMPORT",null);
            }
            if(invalid) {
                Assert(failure is IOException && failure.Message.Contains("la comprobación de la ISO") &&
                    failure.Message.Contains("Imagen de prueba rechazada"),name+": missing ISO diagnostic: "+failure);
                Assert(!Directory.GetDirectories(cache,"prepared-*").Any(),name+": staged files before verifying the ISO");
                Assert(Directory.GetFiles(cache,"iso-check-*.log").Length==1,name+": missing log");
            }
            else if(missing) Assert(failure is IOException && failure.Message.Contains("DirectX"),name+": unexpected "+failure);
            else {
                Assert(failure==null,name+": "+failure);
                var ch=index.files.Single(f=>f.path=="audio/streams/CH");
                Assert(ch.sha256==Engine.Hash(classicAudio) && ch.bytes==classicAudio.Length,name+": index records the PC 1.0 audio actually prepared");
                Assert(index.files.Any(f=>f.path=="DeliriumSA-local-v3/generated.bin"),name+": ISO output indexed");
                var summary=File.ReadAllText(Path.Combine(prepared,"portable-preparation.json"));
                Assert(summary.Contains(Engine.Hash(classicAudio)),name+": preparation summary records the real output");
                foreach(var language in languages) {
                    var entry=index.files.Single(f=>f.path==language);
                    Assert(entry.sha256==Engine.Hash(englishBytes) && entry.bytes==englishBytes.Length &&
                        Engine.Hash(Path.Combine(prepared,language))==entry.sha256,
                        language+": fallback is written and indexed as the owner's English text");
                    Assert(!File.Exists(Path.Combine(game,language)),language+": source install is untouched");
                }
            }
            results.Add(name);
        }
    }
    static void TrainerCompatibility(string root,List<string> results) {
        var folder=Path.Combine(root,"trainer-compatibility");
        Directory.CreateDirectory(folder);
        var trainer=Path.Combine(folder,"GrinchTrainerSA.asi");
        var bytes=Bytes("grinch-fixture",1536);
        File.WriteAllBytes(trainer,bytes);
        var originalHash=Engine.Hash(trainer);
        var files=new List<ProfileFile> {
            new ProfileFile {path="GrinchTrainerSA.asi",sha256=originalHash,bytes=bytes.Length,components=new[]{"trainer"}},
            new ProfileFile {path="scripts/DeliriumSA.asi",sha256=originalHash,bytes=bytes.Length,components=new[]{"delirium"}}
        };
        Composer.QuarantineTrainer(folder,files);
        var disabled=Path.Combine(folder,"Documentation","Optional","GrinchTrainerSA.asi.disabled");
        Assert(!File.Exists(trainer) && File.Exists(disabled),"incompatible trainer is unloaded by default");
        Assert(Engine.Hash(disabled)==originalHash,"disabled original trainer bytes remain unchanged");
        Assert(files.Single(x=>x.path.EndsWith("GrinchTrainerSA.asi.disabled")).sha256==originalHash,
            "prepared index points at the same verified trainer in optional storage");
        Assert(files.Any(x=>x.path=="scripts/DeliriumSA.asi"),"core physics is unaffected");
        var notes=Path.Combine(folder,"Documentation","Optional","GrinchTrainer-compatibility.txt");
        Assert(File.Exists(notes) && File.ReadAllText(notes).Contains("DESACTIVADO"),
            "owner has clear instructions and can opt back in");
        Composer.QuarantineTrainer(folder,files);
        Assert(files.Count==3,"reapplying compatibility pass does not duplicate trainer or notes");

        var badFolder=Path.Combine(root,"trainer-corrupt");
        Directory.CreateDirectory(badFolder);
        var bad=Path.Combine(badFolder,"GrinchTrainerSA.asi");
        File.WriteAllBytes(bad,Bytes("different-trainer",1536));
        bool rejected=false;
        try { Composer.QuarantineTrainer(badFolder,new List<ProfileFile> {
            new ProfileFile {path="GrinchTrainerSA.asi",sha256=originalHash,bytes=bytes.Length}
        }); } catch(IOException) { rejected=true; }
        Assert(rejected && File.Exists(bad) &&
            !File.Exists(Path.Combine(badFolder,"Documentation","Optional","GrinchTrainerSA.asi.disabled")),
            "unverified trainer is never silently moved or installed");
        results.Add("trainer-disabled-by-default-without-data-loss");
    }
    static void SoloCases(string root,List<string> results) {
        var folder=Path.Combine(root,"solo");
        var game=Path.Combine(folder,"game");
        var prepared=Path.Combine(folder,"prepared");
        Directory.CreateDirectory(Path.Combine(game,"modloader"));
        var existing=Path.Combine(game,"modloader","keep.ini");
        File.WriteAllText(existing,"existing mod");
        // Preserve a different pre-existing loader without treating its hash
        // as proof of compatibility or replacing it with a second loader.
        var unknownVorbis=Path.Combine(game,"vorbisFile.dll");
        File.WriteAllBytes(unknownVorbis,Bytes("unrecognized existing loader",512));
        var unknownHash=Engine.Hash(unknownVorbis);
        var warnings=new List<string>();
        Assert(!Solo.NeedsLoader(game,warnings.Add) && warnings.Count==1,
            "unknown loader is preserved with a compatibility warning");
        Assert(Engine.Hash(unknownVorbis)==unknownHash,"unknown loader unchanged");
        File.Delete(unknownVorbis);
        bool missingVorbisRejected=false;
        try { Solo.NeedsLoader(game); } catch(IOException) { missingVorbisRejected=true; }
        Assert(missingVorbisRejected,"missing Vorbis library still rejected");
        File.WriteAllBytes(unknownVorbis,new byte[0]);
        bool emptyVorbisRejected=false;
        try { Solo.NeedsLoader(game); } catch(IOException) { emptyVorbisRejected=true; }
        Assert(emptyVorbisRejected,"empty Vorbis file is not accepted as a loader");
        File.WriteAllBytes(unknownVorbis,Bytes("unrecognized existing loader",512));
        var files=new[]{"scripts/DeliriumSA.asi","DeliriumSA.ini","DeliriumSA-local-v3/fixture.bin"}
            .Select(path=>{
                var local=Path.Combine(prepared,path);
                Directory.CreateDirectory(Path.GetDirectoryName(local));
                File.WriteAllText(local,path);
                return new ProfileFile {path=path,bytes=new FileInfo(local).Length,sha256=Engine.Hash(local)};
            }).ToArray();
        var index=new ProfileIndex {schema=1,profile="solo fixture",files=files,total_bytes=files.Sum(f=>f.bytes)};
        var otherProfile=Path.Combine(folder,"full-pack-destination");
        Directory.CreateDirectory(otherProfile);
        File.WriteAllText(Path.Combine(otherProfile,Engine.ReceiptName),"{\"mode\":\"standalone\"}");
        Assert(Program.SelectRestoreTarget(true,game,otherProfile)==null,
            "Solo mode must never restore a different full-pack profile");
        Assert(Program.SelectRestoreTarget(false,game,otherProfile)==otherProfile,
            "Full mode can restore its separate destination");
        // Permission preflight must not touch the game or leave probe folders.
        Solo.CheckLocations(game,new Recipe[0]);
        Assert(!Directory.GetDirectories(game,".SA-Solo-access-*").Any(),
            "Solo write-permission probe cleans up its temporary directory");
        Assert(File.ReadAllText(existing)=="existing mod",
            "Solo preflight does not modify existing mods");
        var receipt=Solo.Install(index,prepared,game,delegate{},delegate{return false;});
        Assert(receipt.Mode=="solo" && receipt.State=="installed","Solo install committed");
        Assert(Program.SelectRestoreTarget(true,game,otherProfile)==game,
            "Solo restore selects the game folder with its own journal");
        var ini=Path.Combine(game,"DeliriumSA.ini");
        File.WriteAllText(ini,"player changed settings");
        Assert(File.ReadAllText(existing)=="existing mod","Solo preserved an existing mod");
        var restored=Program.Restore(new Manifest {schema=1},game);
        Assert(restored.State=="restored" && !File.Exists(ini),"Solo restored managed files");
        Assert(!File.Exists(Path.Combine(game, Engine.ReceiptName)),
            "Successful restore archives the active journal");
        Assert(Program.SelectRestoreTarget(true,game,otherProfile)==null,
            "Solo mode does not offer to restore the full destination after success");
        Assert(File.ReadAllText(Path.Combine(game,restored.BackupDirectory,"DeliriumSA.ini"))=="player changed settings",
            "Solo preserved the player's settings in the backup");
        File.WriteAllText(ini,"another mod's file");
        bool blocked=false;
        try{Solo.Install(index,prepared,game,delegate{},delegate{return false;});}catch(IOException){blocked=true;}
        Assert(blocked && File.ReadAllText(ini)=="another mod's file","Solo never overwrites an existing path");
        results.Add("solo-additive-install-restore");
    }
    static void SavesCarry(string root,List<string> results) {
        var folder=Path.Combine(root,"saves-carry");var backups=Path.Combine(folder,"SA-Delirium-backups");
        foreach(var item in new[]{Tuple.Create("20261101-100000-aaaaaaaa","old"),Tuple.Create("20261105-100000-bbbbbbbb","new")}) {
            var user=Path.Combine(backups,item.Item1,"retained-profile","userfiles");Directory.CreateDirectory(user);
            File.WriteAllText(Path.Combine(user,"GTASAsf1.b"),item.Item2+"-save");File.WriteAllText(Path.Combine(user,"notes.txt"),"not a save");
        }
        Directory.CreateDirectory(Path.Combine(backups,"20261106-100000-cccccccc","retained-profile","userfiles"));
        var prepared=Path.Combine(folder,"prepared");Directory.CreateDirectory(prepared);
        var from=Saves.Carry(folder,prepared);
        Assert(from!=null && from.Contains("20261105-100000-bbbbbbbb"),"Latest backup with saves chosen");
        Assert(File.ReadAllText(Path.Combine(prepared,"userfiles","GTASAsf1.b"))=="new-save","Save copied unchanged");
        Assert(!File.Exists(Path.Combine(prepared,"userfiles","notes.txt")),"Only save files copied");
        Assert(File.ReadAllText(Path.Combine(backups,"20261105-100000-bbbbbbbb","retained-profile","userfiles","GTASAsf1.b"))=="new-save","Backup left as it was");
        Assert(Saves.Carry(Path.Combine(folder,"none"),prepared)==null,"No backup, nothing carried");
        results.Add("saves-carry");
    }
    static int Main(string[] args) {
        Paths.EnableLongPaths();
        var executable=Path.GetFileName(Assembly.GetExecutingAssembly().Location);
        if(executable=="DeltaTool.exe")return -2147483392;
        if(executable=="RendererProbe.exe")return Environment.GetEnvironmentVariable("FAKE_DIRECTX_MISSING")=="1"?1:0;
        if(executable=="sa-delirium-bootstrap.exe") {
            if(args[0]=="--check-iso") {
                if(Path.GetFileName(args[1])!="rejected.iso")return 0;
                Console.Error.WriteLine("Imagen de prueba rechazada");
                return 1;
            }
            if(Environment.GetEnvironmentVariable("FAKE_BOOTSTRAP_IMPORT")!="1")return 1;
            var generated=Path.Combine(args[0],"DeliriumSA-local-v3");
            Directory.CreateDirectory(generated);File.WriteAllText(Path.Combine(generated,"generated.bin"),"synthetic import");
            return 0;
        }
        string root=Path.GetFullPath(args[0]);Directory.CreateDirectory(root);var results=new List<string>();
        try {
            Action<string,bool,bool,bool,bool,bool,bool> run=delegate(string name,bool content,bool corrupt,bool traversal,bool link,bool duplicate,bool cancel){Case(root,name,content,corrupt,traversal,link,duplicate,cancel);results.Add(name);};
            run("pinned-original",false,false,false,false,false,false);
            run("member-pinned-original",true,false,false,false,false,false);
            run("changed-member",false,true,false,false,false,false);
            run("changed-member-optional-container-hash",true,true,false,false,false,false);
            run("parent-traversal",false,false,true,false,false,false);
            run("symbolic-link",false,false,false,true,false,false);
            run("duplicate-member",false,false,false,false,true,false);
            run("cancel-before-extraction",false,false,false,false,false,true);
            Case(root,"public-password-encrypted-original",false,false,false,false,false,false,true,false);results.Add("public-password-encrypted-original");
            Case(root,"wrong-public-password",false,false,false,false,false,false,true,true);results.Add("wrong-public-password");
            EditionCases(root,results);
            OptionalUrbanizeDeltaFailure(root,results);
            PortableDeltaWithoutMsDelta(root,results);
            ExecutableCompatibility(root,results);
            UncataloguedCopiedOriginals(root,results);
            StandaloneCases(root,results);
            ShortcutENotImplFallback(root,results);
            SoloCases(root,results);
            TrainerCompatibility(root,results);
            SavesCarry(root,results);
            FullPreparation(root,results);
            if(args.Length>1) {
                var tool=Path.GetFullPath(args[1]);
                Action<string,bool,bool,bool,bool> delta=delegate(string name,bool listed,bool alternative,bool fromAlternative,bool prepared){AlternativeDelta(root,tool,name,listed,alternative,fromAlternative,prepared);results.Add(name);};
                delta("stock-delta-with-alternative-present",true,true,false,true);
                delta("alternative-edition-delta",true,true,true,true);
                delta("alternative-accepted-by-its-recipe",false,true,true,true);
                delta("listed-without-delta",true,false,true,false);
                ClassicCopy(root,tool,results);
            }
            Json.Write(Path.Combine(root,"results.json"),new {status="passed",purpose="package_boundary_not_gameplay",cases=results});
            Console.WriteLine("Passed "+results.Count+" package boundary and edition cases");return 0;
        } catch(Exception error){Json.Write(Path.Combine(root,"results.json"),new{status="failed",passed=results,error=error.ToString()});Console.Error.WriteLine(error);return 1;}
    }
}
