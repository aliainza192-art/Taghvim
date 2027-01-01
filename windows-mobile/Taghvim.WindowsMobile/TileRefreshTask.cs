using Windows.ApplicationModel.Background;

namespace Taghvim.WindowsMobile
{
    public sealed class TileRefreshTask : IBackgroundTask
    {
        public void Run(IBackgroundTaskInstance taskInstance)
        {
            TileService.UpdateTile();
        }
    }
}