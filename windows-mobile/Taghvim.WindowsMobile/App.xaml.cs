using System;
using System.Threading.Tasks;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.ApplicationModel;
using Windows.ApplicationModel.Activation;
using Windows.ApplicationModel.Background;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace Taghvim.WindowsMobile
{
    sealed partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            Suspending += OnSuspending;
        }

        protected override async void OnLaunched(LaunchActivatedEventArgs e)
        {
            Frame rootFrame = Window.Current.Content as Frame;
            if (rootFrame == null)
            {
                rootFrame = new Frame();
                Window.Current.Content = rootFrame;
            }

            if (rootFrame.Content == null)
                rootFrame.Navigate(typeof(MainPage), e.Arguments);

            Window.Current.Activate();
            TileService.UpdateTile();
            await RegisterTileRefreshAsync();
        }

        private async Task RegisterTileRefreshAsync()
        {
            try
            {
                var access = await BackgroundExecutionManager.RequestAccessAsync();
                if (access == BackgroundAccessStatus.Denied) return;

                foreach (var task in BackgroundTaskRegistration.AllTasks)
                    if (task.Value.Name == "TaghvimLiveTileRefresh") return;

                var builder = new BackgroundTaskBuilder
                {
                    Name = "TaghvimLiveTileRefresh",
                    TaskEntryPoint = "Taghvim.WindowsMobile.TileRefreshTask"
                };
                builder.SetTrigger(new TimeTrigger(15, false));
                builder.Register();
            }
            catch { }
        }

        private void OnSuspending(object sender, SuspendingEventArgs e)
        {
            var deferral = e.SuspendingOperation.GetDeferral();
            deferral.Complete();
        }
    }
}