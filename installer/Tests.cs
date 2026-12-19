using System;
using System.IO;
using System.Linq;
class Tests {
    static void Check(bool success,string label) {
        if(!success) throw new Exception(label);
        Console.WriteLine("OK "+label);
    }
    static int Main() {
        try {
            var root=Path.GetFullPath(".millennium/test-"+Guid.NewGuid().ToString("N"));
            string config=root+@"\millennium\config\config.json";
            string plugin=root+@"\millennium\plugins\local.steam.kzt-rub.star";
            string core=root+@"\millennium\lib\millennium.dll";
            Setup.Install(root);
            Check(File.Exists(core) && File.Exists(root+@"\wsock32.dll") && File.ReadAllBytes(plugin).SequenceEqual(File.ReadAllBytes("dist/local.steam.kzt-rub.star")) && File.ReadAllText(config).Contains("local.steam.kzt-rub"),"fresh install");
            File.WriteAllText(core,"existing");
            File.WriteAllText(config,"{\"themes\":{\"activeTheme\":\"blue\"},\"plugins\":{\"enabledPlugins\":[\"other\"]}}");
            File.WriteAllText(plugin,"old");
            Setup.Install(root);
            var expected=File.ReadAllText(config);
            Check(expected.Contains("blue") && expected.Contains("\"other\",\"local.steam.kzt-rub\"") && File.ReadAllText(core)=="existing" && File.ReadAllBytes(plugin).SequenceEqual(File.ReadAllBytes("dist/local.steam.kzt-rub.star")),"preserve settings and runtime");
            Setup.Install(root);
            Check(expected==File.ReadAllText(config),"repeat");
            var conflict=root+@"\conflict";
            Directory.CreateDirectory(conflict);
            File.WriteAllText(conflict+@"\wsock32.dll","keep");
            bool stopped=false;
            try {Setup.Install(conflict);}catch(IOException){stopped=true;}
            Check(stopped && File.ReadAllText(conflict+@"\wsock32.dll")=="keep","conflict");
            var bad=root+@"\bad";
            Directory.CreateDirectory(bad+@"\millennium\config\config.json");
            stopped=false;
            try {Setup.Install(bad);}catch(IOException){stopped=true;}catch(UnauthorizedAccessException){stopped=true;}
            Check(stopped && !File.Exists(bad+@"\wsock32.dll") && !File.Exists(bad+@"\millennium\plugins\local.steam.kzt-rub.star"),"rollback");
            return 0;
        }catch(Exception e){Console.WriteLine(e);return 1;}
    }
}
