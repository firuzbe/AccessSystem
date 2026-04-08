using System;
using System.Windows.Forms;

namespace AccessSystem.Forms
{
    public partial class BrowserForm : Form
    {
        public BrowserForm()
        {
            InitializeComponent();
            this.Load += async (s, e) =>
            {
                await webView.EnsureCoreWebView2Async(null);
                webView.CoreWebView2.NewWindowRequested += (sender, args) =>
                {
                    args.Handled = true;
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(args.Uri) { UseShellExecute = true });
                };
                webView.NavigationStarting += (sender, args) =>
                {
                    txtUrl.Text = args.Uri;
                };
                NavigateTo("https://spbiem.tech/");
            };
        }

        private void NavigateTo(string url)
        {
            if (!url.StartsWith("http"))
                url = "https://" + url;
            webView.CoreWebView2?.Navigate(url);
        }

        private void BtnBack_Click(object sender, EventArgs e) => webView?.GoBack();
        private void BtnForward_Click(object sender, EventArgs e) => webView?.GoForward();
        private void BtnRefresh_Click(object sender, EventArgs e) => webView?.Reload();
        private void BtnHome_Click(object sender, EventArgs e) => NavigateTo("https://spbiem.tech/");
        private void TxtUrl_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
                NavigateTo(txtUrl.Text);
        }
        private void BtnSystemBrowser_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(webView?.Source?.ToString()))
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(webView.Source.ToString()) { UseShellExecute = true });
        }
    }
}