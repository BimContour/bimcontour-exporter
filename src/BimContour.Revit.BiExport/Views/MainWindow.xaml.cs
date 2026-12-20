using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Interop;
using BimContour.Revit.BiExport.Appearance;
using BimContour.Revit.BiExport.Services;
using Wpf.Ui.Controls;

namespace BimContour.Revit.BiExport.Views;

/// <summary>Modeless main window: hides instead of closing, restores and persists its geometry.</summary>
public partial class MainWindow : FluentWindow
{
    private bool _allowClose;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => RestoreGeometry();
        Closing += OnClosing;
    }

    protected override void OnInitialized(EventArgs e)
    {
        base.OnInitialized(e);
        Theme.Apply(this);
    }

    public void ShowOwned(IntPtr ownerHandle)
    {
        try
        {
            if (ownerHandle != IntPtr.Zero) new WindowInteropHelper(this).Owner = ownerHandle;
        }
        catch (Exception)
        {
            // Owner is a convenience for modality/z-order; the window remains usable without it.
        }

        if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal;
        if (IsVisible) Activate();
        else Show();
    }

    public void PersistGeometry()
    {
        if (!IsLoaded) return;
        try
        {
            var store = Host.GetService<SettingsStore>();
            var settings = store.Load();
            var bounds = WindowState == WindowState.Normal
                ? new Rect(Left, Top, Width, Height)
                : RestoreBounds;
            if (bounds.Width >= MinWidth && bounds.Height >= MinHeight)
            {
                settings.WindowLeft = bounds.Left;
                settings.WindowTop = bounds.Top;
                settings.WindowWidth = bounds.Width;
                settings.WindowHeight = bounds.Height;
                store.Save(settings);
            }
        }
        catch (Exception)
        {
            // Geometry persistence must never block closing the plugin window.
        }
    }

    /// <summary>Really closes the window during Revit shutdown or hot-reload replacement.</summary>
    public void CloseForShutdown()
    {
        _allowClose = true;
        PersistGeometry();
        Close();
    }

    private void RestoreGeometry()
    {
        try
        {
            var settings = Host.GetService<SettingsStore>().Load();
            Width = settings.WindowWidth;
            Height = settings.WindowHeight;
            if (settings.WindowLeft is { } left && settings.WindowTop is { } top
                && left + 80 >= SystemParameters.VirtualScreenLeft
                && top + 40 >= SystemParameters.VirtualScreenTop
                && left <= SystemParameters.VirtualScreenLeft + SystemParameters.VirtualScreenWidth - 80
                && top <= SystemParameters.VirtualScreenTop + SystemParameters.VirtualScreenHeight - 40)
            {
                WindowStartupLocation = WindowStartupLocation.Manual;
                Left = left;
                Top = top;
            }
        }
        catch (Exception)
        {
            // Keep XAML/default geometry.
        }
    }

    private void OnClosing(object? sender, CancelEventArgs e)
    {
        if (_allowClose) return;
        e.Cancel = true;
        PersistGeometry();
        Hide();
    }
}
