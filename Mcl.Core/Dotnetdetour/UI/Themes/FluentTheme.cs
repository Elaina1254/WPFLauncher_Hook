using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Mcl.Core.Dotnetdetour.UI.Themes;

namespace Mcl.Core.Dotnetdetour.UI.Themes;

public static class FluentTheme
{
    private static bool _windowHandlerInstalled;

    // Register once so both XAML-created and code-created MCL windows receive the same backdrop.
    public static void EnableWindowBackdrops()
    {
        if (_windowHandlerInstalled) return;
        _windowHandlerInstalled = true;
        EventManager.RegisterClassHandler(typeof(Window), FrameworkElement.LoadedEvent,
            new RoutedEventHandler(OnWindowLoaded));
    }

    private static void OnWindowLoaded(object sender, RoutedEventArgs e)
    {
        if (!(sender is Window window)) return;
        var ns = window.GetType().Namespace ?? string.Empty;
        if (!ns.StartsWith("Mcl.Core.Dotnetdetour.UI", StringComparison.Ordinal)) return;

        // Keep the existing layout and window chrome; only make the shared window surface translucent.
        if (window.TryFindResource("WindowBackgroundBrush") is Brush)
            window.SetResourceReference(Control.BackgroundProperty, "WindowBackgroundBrush");
        WindowBackdrop.Apply(window);
    }

    private static readonly Uri ResourceUri = new Uri(
        "/Mcl.Core;component/Dotnetdetour/UI/Themes/Fluent.xaml", UriKind.Relative);

    public static void Apply(FrameworkElement view)
    {
        if (!view.Resources.MergedDictionaries.Any(dictionary => dictionary.Source == ResourceUri))
            view.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = ResourceUri });
        view.UseLayoutRounding = true;
        view.SnapsToDevicePixels = true;
        if (view is Control control)
        {
            control.SetResourceReference(Control.FontFamilyProperty, "UiFont");
            control.SetResourceReference(Control.ForegroundProperty, "TextBrush");
            control.SetResourceReference(Control.BackgroundProperty, "WindowBackgroundBrush");
            control.FontSize = 14;
        }
    }

    public static Brush Brush(FrameworkElement view, string key) => (Brush)view.FindResource(key);
}