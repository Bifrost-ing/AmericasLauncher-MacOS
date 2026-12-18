// SPDX-License-Identifier: GPL-2.0-only
using System.Runtime.InteropServices;

namespace AmericasLauncher.Mac;

/// <summary>
/// The pixels a fullscreen game gets on a display: the display's own pixels, less the band beside the camera
/// housing (the notch) on MacBooks that have one, which macOS keeps fullscreen windows out of. A 16" MacBook Pro
/// is 3456x2234 pixels, 3456x2160 (16:10) below the notch.
/// </summary>
public static partial class MacScreen
{
    /// <summary>A display's size in pixels (as Avalonia reports it) and its scale (pixels a point), less the notch
    /// band. Null without a size. Never throws: without AppKit's answer the whole display counts.</summary>
    public static (int Width, int Height)? Usable(int pixelWidth, int pixelHeight, double scaling)
    {
        if (pixelWidth <= 0 || pixelHeight <= 0) return null;
        var top = 0.0;
        try { top = NotchPoints(pixelWidth / scaling, pixelHeight / scaling); }
        catch (Exception) { /* AppKit not reachable (tests, another platform): the whole display */ }
        return (pixelWidth, pixelHeight - (int)Math.Round(top * scaling));
    }

    /// <summary>The top safe-area inset in points (the notch band) of the NSScreen of that size in points, else 0.</summary>
    private static double NotchPoints(double widthPoints, double heightPoints)
    {
        if (!OperatingSystem.IsMacOS()) return 0;
        var screens = Send(objc_getClass("NSScreen"), sel_registerName("screens"));
        if (screens == 0) return 0;
        var count = SendCount(screens, sel_registerName("count"));
        for (nuint i = 0; i < count; i++)
        {
            var screen = SendIndex(screens, sel_registerName("objectAtIndex:"), i);
            var frame = SendQuad(screen, sel_registerName("frame"));   // x, y, width, height
            if (Math.Abs(frame.C - widthPoints) > 1 || Math.Abs(frame.D - heightPoints) > 1) continue;
            if (SendBool(screen, sel_registerName("respondsToSelector:"), sel_registerName("safeAreaInsets")) == 0) return 0;
            return Math.Max(0, SendQuad(screen, sel_registerName("safeAreaInsets")).A);   // top, left, bottom, right
        }
        return 0;
    }

    /// <summary>Four doubles: NSRect (x, y, width, height) or NSEdgeInsets (top, left, bottom, right).</summary>
    [StructLayout(LayoutKind.Sequential)]
    private struct Quad { public double A, B, C, D; }

    private const string Objc = "/usr/lib/libobjc.A.dylib";

    [LibraryImport(Objc, StringMarshalling = StringMarshalling.Utf8)]
    private static partial nint objc_getClass(string name);

    [LibraryImport(Objc, StringMarshalling = StringMarshalling.Utf8)]
    private static partial nint sel_registerName(string name);

    [LibraryImport(Objc, EntryPoint = "objc_msgSend")]
    private static partial nint Send(nint receiver, nint selector);

    [LibraryImport(Objc, EntryPoint = "objc_msgSend")]
    private static partial nuint SendCount(nint receiver, nint selector);

    [LibraryImport(Objc, EntryPoint = "objc_msgSend")]
    private static partial nint SendIndex(nint receiver, nint selector, nuint index);

    [LibraryImport(Objc, EntryPoint = "objc_msgSend")]
    private static partial byte SendBool(nint receiver, nint selector, nint argument);

    [LibraryImport(Objc, EntryPoint = "objc_msgSend")]
    private static partial Quad SendQuad(nint receiver, nint selector);
}
