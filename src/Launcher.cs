using System;
using System.IO;
using System.Diagnostics;
using System.Windows.Forms;
using System.Security.Cryptography;
using Microsoft.Win32;
using System.Reflection;
[assembly: AssemblyTitle("Gaea 3 中文启动器（非官方）")]
[assembly: AssemblyVersion("1.0.0.0")]
class Launcher {
    static string Hash(string file) {
        using(var sha=SHA256.Create()) using(var s=File.OpenRead(file))
            return BitConverter.ToString(sha.ComputeHash(s)).Replace("-","");
    }
    static string Find() {
        foreach(var hive in new[]{Registry.LocalMachine,Registry.CurrentUser})
        foreach(var suffix in new[]{"SOFTWARE","SOFTWARE\\WOW6432Node"}) {
            using(var k=hive.OpenSubKey(suffix+@"\Microsoft\Windows\CurrentVersion\Uninstall")) {
                if(k==null) continue;
                foreach(string sub in k.GetSubKeyNames()) using(var u=k.OpenSubKey(sub)) {
                    if(u==null || !Convert.ToString(u.GetValue("DisplayName")).StartsWith("QuadSpinner Gaea 3")) continue;
                    string path=Path.Combine(Convert.ToString(u.GetValue("InstallLocation")),"Gaea.exe");
                    if(Path.IsPathRooted(path) && File.Exists(path)) return path;
                }
            }
        }
        var dlg=new OpenFileDialog{Title="选择原版 Gaea 3.0.0.3000 的 Gaea.exe",Filter="Gaea|Gaea.exe"};
        return dlg.ShowDialog()==DialogResult.OK ? dlg.FileName : null;
    }
    [STAThread] static int Main(string[] args) {
        try {
            string root=AppDomain.CurrentDomain.BaseDirectory;
            var exe=Find(); if(exe==null) return 1;
            string folder=Path.GetDirectoryName(exe);
            string lang=Path.Combine(root,"GaeaZH.dll");
            if(!File.Exists(lang) || !File.Exists(Path.Combine(root,@"lang\zh-CN.tsv")))
                throw new Exception("请完整解压补丁，并把启动器、GaeaZH.dll 和 lang 文件夹放在一起。");
            if(Hash(exe)!="4CC1FA467BC35A7E67964B710FAFE62E35880C9968DA4704AAD17549CF28DA00" ||
                Hash(Path.Combine(folder,"Gaea.dll"))!="9FC43CF4189264573DDE3152D76E38D81D64C94E99061A160D0BFC58D17CB981")
                throw new Exception("此补丁仅适配已验证的 Gaea 3.0.0.3000。当前程序版本或文件不同，请用原版启动。");
            if(args.Length==1 && args[0]=="--check") return 0;
            foreach(var p in Process.GetProcessesByName("Gaea")) if(!p.HasExited)
                throw new Exception("Gaea 正在运行。请先保存并正常关闭，再用中文启动器打开。");
            var start=new ProcessStartInfo(exe){UseShellExecute=false,WorkingDirectory=folder};
            if(!String.IsNullOrEmpty(start.EnvironmentVariables["DOTNET_STARTUP_HOOKS"]))
                throw new Exception("此环境已配置其他 .NET 启动扩展，为避免冲突未继续。");
            if(lang.Contains(";")) throw new Exception("补丁文件夹路径中不能包含分号。");
            start.EnvironmentVariables["DOTNET_STARTUP_HOOKS"]=lang;
            Process.Start(start);
            return 0;
        } catch(Exception e) {if(args.Length==0)MessageBox.Show(e.Message,"Gaea 3 中文启动器",MessageBoxButtons.OK,MessageBoxIcon.Information); return 2;}
    }
}
