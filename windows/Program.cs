using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var form = new Form { Text = "Wnr MCP", Width = 1100, Height = 750 };
        var web = new WebView2 { Dock = DockStyle.Fill };
        form.Controls.Add(web);
        form.Load += async (_, _) =>
        {
            try
            {
                await web.EnsureCoreWebView2Async();
                using var stream = typeof(Program).Assembly.GetManifestResourceStream("loader.html")!;
                var loader = new StreamReader(stream).ReadToEnd();
                web.CoreWebView2.NavigationCompleted += (_, e) => { if (!e.IsSuccess) web.NavigateToString(loader); };
                web.NavigateToString(loader);
            }
            catch (Exception error)
            {
                MessageBox.Show("WebView2 gagal: " + error.Message);
                form.Close();
            }
        };
        Application.Run(form);
    }
}
