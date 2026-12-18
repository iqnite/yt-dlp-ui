using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using System;
using System.Runtime.InteropServices;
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
        private readonly ITaskbarList3 TaskbarList = (ITaskbarList3)new TaskbarListComObject();

        public MainWindow()
        {
            InitializeComponent();
            Marshal.ThrowExceptionForHR(TaskbarList.HrInit());
            RestoreWindowSize();
            AppWindow.Changed += AppWindow_Changed;

            // Hide the default system title bar.
            ExtendsContentIntoTitleBar = true;
            // Replace system title bar with the WinUI TitleBar.
            SetTitleBar(AppTitleBar);
        }

        public void SetTaskbarProgressIndeterminate()
        {
            Marshal.ThrowExceptionForHR(TaskbarList.SetProgressState(GetWindowHandle(), TaskbarProgressState.Indeterminate));
        }

        public void SetTaskbarProgress(ulong completed, ulong total)
        {
            IntPtr windowHandle = GetWindowHandle();
            Marshal.ThrowExceptionForHR(TaskbarList.SetProgressState(windowHandle, TaskbarProgressState.Normal));
            Marshal.ThrowExceptionForHR(TaskbarList.SetProgressValue(windowHandle, completed, total));
        }

        public void ClearTaskbarProgress()
        {
            Marshal.ThrowExceptionForHR(TaskbarList.SetProgressState(GetWindowHandle(), TaskbarProgressState.NoProgress));
        }

        private IntPtr GetWindowHandle() => WinRT.Interop.WindowNative.GetWindowHandle(this);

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

        private enum TaskbarProgressState
        {
            NoProgress,
            Indeterminate,
            Normal
        }

        [ComImport]
        [Guid("EA1AFB91-9E28-4B86-90E9-9E9F8A5EEFAF")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface ITaskbarList3
        {
            [PreserveSig] int HrInit();
            [PreserveSig] int AddTab(IntPtr hwnd);
            [PreserveSig] int DeleteTab(IntPtr hwnd);
            [PreserveSig] int ActivateTab(IntPtr hwnd);
            [PreserveSig] int SetActiveAlt(IntPtr hwnd);
            [PreserveSig] int MarkFullscreenWindow(IntPtr hwnd, [MarshalAs(UnmanagedType.Bool)] bool fullscreen);
            [PreserveSig] int SetProgressValue(IntPtr hwnd, ulong completed, ulong total);
            [PreserveSig] int SetProgressState(IntPtr hwnd, TaskbarProgressState state);
        }

        [ComImport]
        [Guid("56FDF344-FD6D-11D0-958A-006097C9A090")]
        private class TaskbarListComObject
        {
        }
    }
}
