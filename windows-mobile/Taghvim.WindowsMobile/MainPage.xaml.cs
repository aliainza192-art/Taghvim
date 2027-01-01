using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Navigation;

namespace Taghvim.WindowsMobile
{
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            InitializeComponent();
            CalendarWebView.Navigate(new System.Uri("ms-appx-web:///Web/index.html"));
        }

        private void CalendarWebView_NavigationCompleted(WebView sender, WebViewNavigationCompletedEventArgs args)
        {
            if (args.IsSuccess) LoadingPanel.Visibility = Windows.UI.Xaml.Visibility.Collapsed;
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            TileService.UpdateTile();
        }
    }
}