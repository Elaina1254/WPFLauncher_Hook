using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace Mcl.Core.Dotnetdetour.UI.Themes;

/// <summary>Applies the native Windows acrylic/blur backdrop without changing WPF layout or hit testing.</summary>
internal static class WindowBackdrop
{
    private const int DwMwaSystemBackdropType = 38;
    private const int DwmSystemBackdropTransientWindow = 3;
    private const int AccentEnableAcrylicBlurBehind = 4;
    private const int WcaAccentPolicy = 19;

    [StructLayout(LayoutKind.Sequential)]
    private struct AccentPolicy
    {
        public int AccentState;
        public int AccentFlags;
        public int GradientColor;
        public int AnimationId;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct WindowCompositionAttributeData
    {
        public int Attribute;
        public IntPtr Data;
        public int SizeOfData;
    }

    [DllImport("dwmapi.dll", PreserveSig = true)]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SetWindowCompositionAttribute(IntPtr hwnd, ref WindowCompositionAttributeData data);

    internal static void Apply(Window window)
    {
        if (window == null) return;
        var hwnd = new WindowInteropHelper(window).Handle;
        if (hwnd == IntPtr.Zero) return;

        // Windows 11 22H2+: native transient-window backdrop (system acrylic).
        try
        {
            int backdrop = DwmSystemBackdropTransientWindow;
            if (DwmSetWindowAttribute(hwnd, DwMwaSystemBackdropType, ref backdrop, sizeof(int)) == 0)
                return;
        }
        catch (DllNotFoundException) { }
        catch (EntryPointNotFoundException) { }

        // Windows 10 and older Windows 11 builds: use the supported legacy accent blur path.
        IntPtr memory = IntPtr.Zero;
        try
        {
            var policy = new AccentPolicy
            {
                AccentState = AccentEnableAcrylicBlurBehind,
                AccentFlags = 2,
                // ARGB tint; the WPF surface itself is also translucent.
                GradientColor = unchecked((int)0xDDF3F3F3)
            };
            memory = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(AccentPolicy)));
            Marshal.StructureToPtr(policy, memory, false);
            var data = new WindowCompositionAttributeData
            {
                Attribute = WcaAccentPolicy,
                Data = memory,
                SizeOfData = Marshal.SizeOf(typeof(AccentPolicy))
            };
            SetWindowCompositionAttribute(hwnd, ref data);
        }
        catch (DllNotFoundException) { }
        catch (EntryPointNotFoundException) { }
        finally
        {
            if (memory != IntPtr.Zero) Marshal.FreeHGlobal(memory);
        }
    }
}
