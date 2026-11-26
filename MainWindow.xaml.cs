using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Windows.Graphics;
using Windows.Storage;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace YT_DLP_UI
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        private const string WindowWidthSetting = "MainWindowWidth";
        private const string WindowHeightSetting = "MainWindowHeight";
        private const string WindowMaximizedSetting = "MainWindowMaximized";

        public MainWindow()
        {
            InitializeComponent();
            RestoreWindowSize();
            AppWindow.Changed += AppWindow_Changed;

            // Hide the default system title bar.
            ExtendsContentIntoTitleBar = true;
            // Replace system title bar with the WinUI TitleBar.
            SetTitleBar(AppTitleBar);
        }

        private void RestoreWindowSize()
        {
            var settings = ApplicationData.Current.LocalSettings.Values;
            if (settings.TryGetValue(WindowWidthSetting, out object? widthValue) &&
                widthValue is int width && width >= 320 &&
                settings.TryGetValue(WindowHeightSetting, out object? heightValue) &&
                heightValue is int height && height >= 240)
            {
                AppWindow.Resize(new SizeInt32(width, height));
            }
            if (settings.TryGetValue(WindowMaximizedSetting, out object? isMaximizedValue) &&
                isMaximizedValue is bool isMaximizedBool &&
                isMaximizedBool &&
                AppWindow.Presenter is OverlappedPresenter presenter)
            {
                presenter.Maximize();
            }
        }

        private void AppWindow_Changed(AppWindow sender, AppWindowChangedEventArgs args)
        {
            if (!args.DidSizeChange ||
                sender.Presenter is not OverlappedPresenter presenter ||
                presenter.State == OverlappedPresenterState.Minimized)
            {
                return;
            }

            var settings = ApplicationData.Current.LocalSettings.Values;
            bool isMaximized = presenter.State == OverlappedPresenterState.Maximized;
            settings[WindowMaximizedSetting] = isMaximized;
            if (!isMaximized)
            {
                settings[WindowWidthSetting] = sender.Size.Width;
                settings[WindowHeightSetting] = sender.Size.Height;
            }
        }
    }
}
