using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

[assembly: AssemblyTitle("TCR 指揮官經驗計算機")]
[assembly: AssemblyProduct("TCR 指揮官經驗計算機")]
[assembly: AssemblyVersion("1.3.1.0")]

// 把內嵌的網頁和資源解到使用者資料夾，再用 Edge 的應用程式視窗開啟。
// 路徑固定，瀏覽器才能記住上次輸入的內容。
static class Launcher
{
    [STAThread]
    static void Main()
    {
        try
        {
            string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TCR-Exp-Calculator");
            Directory.CreateDirectory(dir);
            string[] resources = {
                "index.html", "transfer.html", "cyberpunk.css",
                "TCR-transfer-66-70.png", "TCR-unit-exp.png"
            };
            foreach (string name in resources)
                using (Stream src = Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
                using (FileStream dst = File.Create(Path.Combine(dir, name)))
                    src.CopyTo(dst);
            string page = Path.Combine(dir, "index.html");

            string edge = FindEdge();
            if (edge != null)
                Process.Start(edge, "--app=\"" + new Uri(page).AbsoluteUri + "\" --window-size=1200,900");
            else
                Process.Start(page); // 沒有 Edge 就用預設瀏覽器
        }
        catch (Exception ex)
        {
            MessageBox.Show("無法開啟計算機：\n" + ex.Message, "TCR 指揮官經驗計算機", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    static string FindEdge()
    {
        foreach (string v in new[] { "ProgramFiles(x86)", "ProgramFiles", "LocalAppData" })
        {
            string root = Environment.GetEnvironmentVariable(v);
            if (string.IsNullOrEmpty(root)) continue;
            string exe = Path.Combine(root, @"Microsoft\Edge\Application\msedge.exe");
            if (File.Exists(exe)) return exe;
        }
        return null;
    }
}
