using Microsoft.Web.WebView2.Core;
using OverlayGlowApp.Services;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;

namespace OverlayGlowApp
{
    public partial class MainWindow : Window
    {
        private bool _webViewReady;
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
            var vm = new OverlayViewModel();
            DataContext = vm;

            vm.RequestGlowReplay += ReplayGlow;
            vm.RequestGlowStop += StopGlow;
            vm.RequestGlowStop += StartGlow;
            
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await InitializeWebView();
            LoadLottie();

        }

        private async Task InitializeWebView()
        {
            await GlowWebView.EnsureCoreWebView2Async();
            GlowWebView.CoreWebView2.Settings.AreDevToolsEnabled = true;
            GlowWebView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
            GlowWebView.CoreWebView2.Settings.IsZoomControlEnabled = false;
            _webViewReady = true;
        }

        private void LoadLottie()
        {
            if (!_webViewReady) return;
            string html = LottieHtmlProvider.GenerateHtml(true);
            string path = Path.Combine(Path.GetTempPath(), "lottie.html");

            File.WriteAllText(path, html);

            GlowWebView.Source = new Uri(path);
        }

        // Called from ViewModel event
        public async void ReplayGlow()
        {
            if (!_webViewReady) return;
            await GlowWebView.ExecuteScriptAsync("replayAnimation();");
        }

        public async void StartGlow()
        {
            if (!_webViewReady) return;
            await GlowWebView.ExecuteScriptAsync("startAnimation();");
        }
        public async void StopGlow()
        {
            if (!_webViewReady) return;
            await GlowWebView.ExecuteScriptAsync("stopAnimation();");
        }
    }
}
