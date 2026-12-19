using System;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Diagnostics;
using System.Collections.Generic;
using System.Threading;
using System.Text;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Microsoft.Win32;
using Map = System.Collections.Generic.Dictionary<string,object>;

class Setup {
    const string Title = "Тенге в рублях  •  Steam";
    const string Id = "local.steam.kzt-rub";
    const string Config = @"millennium\config\config.json";
    const string Star = @"millennium\plugins\" + Id + ".star";
    static readonly string[] Runtime = {
        @"millennium\bin\millennium.luavm64.exe", @"millennium\bin\millennium.crashhandler64.exe",
        @"millennium\lib\millennium.hhx64.dll", @"millennium\lib\millennium.dll", "wsock32.dll"
    };
    static byte[] Read(Stream source) {
        using(source) using(var data = new MemoryStream()) {
            source.CopyTo(data);
            return data.ToArray();
        }
    }
    static Stream Resource(string name) {
        return Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
    }
    static byte[] Enable(string path) {
        var json = new JavaScriptSerializer();
        var data = File.Exists(path) ? json.Deserialize<Map>(File.ReadAllText(path)) : new Map();
        if (!data.ContainsKey("plugins")) data["plugins"] = new Map();
        var plugins = (Map)data["plugins"];
        var list = plugins.ContainsKey("enabledPlugins") ?
            new List<object>(System.Linq.Enumerable.Cast<object>((System.Collections.IList)plugins["enabledPlugins"])) : new List<object>();
        if (list.Contains(Id)) return null;
        list.Add(Id);
        plugins["enabledPlugins"] = list;
        return Encoding.UTF8.GetBytes(json.Serialize(data));
    }
    static bool Existing(string root) {
        bool loader = File.Exists(Path.Combine(root,Runtime[4]));
        bool core = File.Exists(Path.Combine(root,Runtime[3]));
        if (loader && core && File.Exists(Path.Combine(root,Runtime[0]))) return true;
        foreach(string name in Runtime)
            if (File.Exists(Path.Combine(root,name)))
                throw new IOException("Обнаружена неполная установка Millennium или конфликт файлов. Проверьте Millennium через официальный установщик. Файлы не заменены.");
        return false;
    }
    static void CheckPath(string root, string name) {
        string p = root;
        foreach(string part in name.Split('\\')) {
            p = Path.Combine(p,part);
            if ((Directory.Exists(p) || File.Exists(p)) && (File.GetAttributes(p) & FileAttributes.ReparsePoint)!=0)
                throw new IOException("Путь содержит ссылку: " + p);
        }
    }
    public static void Install(string root) {
        var files = new List<KeyValuePair<string,byte[]>>();
        if (!Existing(root)) {
            using(var zip = new ZipArchive(Resource("runtime"),ZipArchiveMode.Read)) {
                foreach(string name in Runtime)
                    files.Add(new KeyValuePair<string,byte[]>(name,Read(zip.GetEntry(name.Replace('\\','/')).Open())));
            }
            files.Add(new KeyValuePair<string,byte[]>(@"millennium\Millennium-LICENSE.txt",Read(Resource("license"))));
        }
        files.Add(new KeyValuePair<string,byte[]>(Star,Read(Resource("plugin"))));
        CheckPath(root,Config);
        var config = Enable(Path.Combine(root,Config));
        if (config!=null) files.Add(new KeyValuePair<string,byte[]>(Config,config));
        var undo = new Stack<Action>();
        string suffix = "." + Guid.NewGuid().ToString("N");
        try {
            foreach(var pair in files) {
                CheckPath(root,pair.Key);
                string target = Path.Combine(root,pair.Key);
                Directory.CreateDirectory(Path.GetDirectoryName(target));
                string temp = target + suffix + ".tmp";
                string backup = target + suffix + ".bak";
                try {
                    File.WriteAllBytes(temp,pair.Value);
                    if (File.Exists(target)) {
                        if (pair.Key!=Config && pair.Key!=Star) throw new IOException("Файл уже существует: " + target);
                        if (System.Linq.Enumerable.SequenceEqual(File.ReadAllBytes(target),pair.Value)) continue;
                        File.Replace(temp,target,backup);
                        undo.Push(delegate { File.Replace(backup,target,null); });
                    } else {
                        File.Move(temp,target);
                        undo.Push(delegate { File.Delete(target); });
                    }
                } finally { if (File.Exists(temp)) File.Delete(temp); }
            }
        } catch {
            bool failed=false;
            while(undo.Count>0) try { undo.Pop()(); } catch { failed=true; }
            if(failed) throw new IOException("Откат выполнен не полностью. Проверьте файлы .bak в папке Millennium.");
            throw;
        }
    }
    static bool IsSteam(string path) {
        return File.Exists(path) && FileVersionInfo.GetVersionInfo(path).CompanyName=="Valve Corporation"
            && String.Equals(Path.GetFileName(path),"steam.exe",StringComparison.OrdinalIgnoreCase);
    }
    static bool Running() { return Process.GetProcessesByName("steam").Length!=0; }
    [STAThread]
    static void Main() {
        Application.EnableVisualStyles();
        bool installed=false;
        try {
            if(!Environment.Is64BitOperatingSystem) throw new Exception("Требуется 64-разрядная Windows.");
            string exe = Path.GetFullPath(Path.Combine((string)Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam","SteamPath",null) ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),"Steam"),"steam.exe"));
            if(!IsSteam(exe)) {
                using(var dialog=new OpenFileDialog { Title="Укажите steam.exe", Filter="Steam|steam.exe" }) {
                    if(dialog.ShowDialog()!=DialogResult.OK) return;
                    exe=dialog.FileName;
                    if(!IsSteam(exe)) throw new Exception("Не удалось распознать Steam.");
                }
            }
            string root=Path.GetDirectoryName(exe);
            string plan=Existing(root) ? "Установленная версия Millennium сохранится." : "Будет установлен Millennium 3.7.0 — стороннее дополнение для Steam.";
            if(MessageBox.Show("Установить и включить плагин «Тенге в рублях»?\n\n"+plan+"\n"+root+"\n\nСохраните игру и закройте её перед продолжением. Steam закроется и запустится снова. Плагин получает курс с сайта ЦБ РФ.",Title,MessageBoxButtons.OKCancel,MessageBoxIcon.Information)!=DialogResult.OK) return;
            if(Running()) {
                if(Convert.ToInt64(Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam","RunningAppID",0))!=0)
                    throw new Exception("Закройте игру и повторите установку.");
                Process.Start(exe,"-shutdown");
                for(int i=0;i<120 && Running();i++) Thread.Sleep(500);
                if(Running()) throw new Exception("Steam ещё работает. Выйдите из Steam через меню и повторите установку.");
            }
            Install(root);
            installed=true;
            Process.Start(exe);
            MessageBox.Show("Плагин установлен и включён. Откройте раздел «Скидки» в магазине Steam. Рядом с ценами в ₸ появятся суммы в ₽.",Title);
        } catch(Exception e) {
            MessageBox.Show((installed ? "Установка завершена. Запустите Steam вручную.\n" : "Установка остановлена.\n")+e.Message,Title,MessageBoxButtons.OK,MessageBoxIcon.Warning);
        }
    }
}
