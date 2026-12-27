using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.System32)]

namespace MarginScenes
{
    internal static class Native
    {
        public const int WS_EX_LAYERED = 0x80000, WS_EX_TRANSPARENT = 0x20,
            WS_EX_NOACTIVATE = 0x08000000, WS_EX_TOOLWINDOW = 0x80;
        public const int ExStyle = WS_EX_LAYERED | WS_EX_TRANSPARENT | WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW;
        public const uint Foreground = 3, MoveStart = 10, MoveEnd = 11, MinimizeStart = 22;
        public static readonly IntPtr Topmost = new IntPtr(-1);
        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int left, top, right, bottom;
            public Rectangle Bounds { get { return Rectangle.FromLTRB(left, top, right, bottom); } }
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int x, y;
            public POINT(int a, int b) { x = a; y = b; }
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MONITORINFO
        {
            public int cbSize;
            public RECT monitor, work;
            public uint flags;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct BLEND
        {
            public byte op, flags, opacity, format;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct BITMAPINFO
        {
            public uint size;
            public int width, height;
            public ushort planes, bitCount;
            public uint compression, imageSize;
            public int xppm, yppm;
            public uint used, important, palette;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct LASTINPUTINFO { public uint size, tick; }

        [StructLayout(LayoutKind.Sequential)]
        private struct HIGHCONTRAST { public uint size, flags; public IntPtr scheme; }

        public delegate void EventProc(IntPtr hook, uint evt, IntPtr hwnd, int obj, int child, uint thread, uint ms);
        [DllImport("user32.dll")] public static extern IntPtr SetWinEventHook(uint first, uint last, IntPtr dll, EventProc cb, uint pid, uint tid, uint flags);
        [DllImport("user32.dll")] public static extern bool UnhookWinEvent(IntPtr hook);
        [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
        [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr h);
        [DllImport("user32.dll")] public static extern bool IsZoomed(IntPtr h);
        [DllImport("user32.dll")] public static extern IntPtr GetWindow(IntPtr h, uint kind);
        [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
        [DllImport("user32.dll")] public static extern IntPtr WindowFromPoint(POINT pos);
        [DllImport("user32.dll")] public static extern IntPtr GetAncestor(IntPtr h, uint kind);
        [DllImport("user32.dll", CharSet=CharSet.Unicode)] public static extern int GetClassName(IntPtr h, StringBuilder buf, int n);
        [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int cmd);
        [DllImport("user32.dll", SetLastError=true)] public static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int cx, int cy, uint flags);
        [DllImport("user32.dll")] public static extern uint GetDpiForWindow(IntPtr h);
        [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
        [DllImport("user32.dll")] public static extern IntPtr MonitorFromWindow(IntPtr h, int flags);
        [DllImport("user32.dll", CharSet=CharSet.Unicode)] public static extern bool GetMonitorInfo(IntPtr monitor, ref MONITORINFO info);
        [DllImport("user32.dll")] private static extern bool GetLastInputInfo(ref LASTINPUTINFO input);
        [DllImport("user32.dll", EntryPoint="SystemParametersInfoW")] private static extern bool GetBool(uint action, uint param, out int result, uint update);
        [DllImport("user32.dll", EntryPoint="SystemParametersInfoW")] private static extern bool GetContrast(uint action, uint param, ref HIGHCONTRAST result, uint update);
        [DllImport("dwmapi.dll", EntryPoint="DwmGetWindowAttribute")] public static extern int DwmBounds(IntPtr h, int attr, out RECT r, int cb);
        [DllImport("dwmapi.dll", EntryPoint="DwmGetWindowAttribute")] public static extern int DwmInt(IntPtr h, int attr, out int value, int cb);
        [DllImport("user32.dll", SetLastError=true)] public static extern bool UpdateLayeredWindow(IntPtr h, IntPtr screen, ref POINT pos, ref POINT size, IntPtr dc, ref POINT src, uint key, ref BLEND blend, uint flags);
        [DllImport("gdi32.dll", SetLastError=true)] public static extern IntPtr CreateCompatibleDC(IntPtr h);
        [DllImport("gdi32.dll", SetLastError=true)] public static extern IntPtr CreateDIBSection(IntPtr dc, ref BITMAPINFO bi, uint usage, out IntPtr mem, IntPtr section, uint offset);
        [DllImport("gdi32.dll")] public static extern IntPtr SelectObject(IntPtr dc, IntPtr obj);
        [DllImport("gdi32.dll")] public static extern bool DeleteDC(IntPtr dc);
        [DllImport("gdi32.dll")] public static extern bool DeleteObject(IntPtr obj);
        [DllImport("user32.dll")] public static extern IntPtr SetThreadDpiAwarenessContext(IntPtr context);

        public static uint Idle()
        {
            LASTINPUTINFO info = new LASTINPUTINFO {size = 8};
            return GetLastInputInfo(ref info) ? unchecked((uint)Environment.TickCount - info.tick) : 10000;
        }

        public static bool Reduced()
        {
            int allowed;
            return !GetBool(0x1042, 0, out allowed, 0) || allowed == 0;
        }

        public static bool Contrast()
        {
            HIGHCONTRAST info = new HIGHCONTRAST {size = (uint)Marshal.SizeOf(typeof(HIGHCONTRAST))};
            bool success = GetContrast(0x42, info.size, ref info, 0);
            return HideForContrast(success, info.flags);
        }

        internal static bool HideForContrast(bool success, uint flags)
        {
            // With an unknown accessibility setting, leave the host window clear.
            return !success || (flags & 1) != 0;
        }
    }

    // A single premultiplied DIB backed by one memory DC for its whole lifetime.
    internal sealed class Surface : IDisposable
    {
        public readonly int W, H;
        public readonly IntPtr Bits;
        internal readonly Breeze Wind;
        internal readonly Canopy Shade;
        public readonly IntPtr Dc;
        private readonly IntPtr old, dib;
        private bool disposed;

        public Surface(int w, int h, bool canopy = false, int readingEnd = 0)
        {
            W = w; H = h;
            try {
                Dc = Native.CreateCompatibleDC(IntPtr.Zero);
                if (Dc == IntPtr.Zero) throw new Win32Exception();
                Native.BITMAPINFO info = new Native.BITMAPINFO { size = 40, width = w, height = -h, planes = 1, bitCount = 32 };
                IntPtr bits;
                dib = Native.CreateDIBSection(Dc, ref info, 0, out bits, IntPtr.Zero, 0);
                if (bits == IntPtr.Zero || dib == IntPtr.Zero) throw new Win32Exception();
                old = Native.SelectObject(Dc, dib);
                if (old == IntPtr.Zero || old == new IntPtr(-1)) throw new Win32Exception();
                Bits = bits;
                if (canopy) Shade = new Canopy(w, h, readingEnd);
                else Wind = new Breeze(w, h);
            } catch { Dispose(); throw; }
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            if (Shade != null) Shade.Dispose();
            if (Wind != null) Wind.Dispose();
            if (old != IntPtr.Zero && old != new IntPtr(-1)) Native.SelectObject(Dc, old);
            if (dib != IntPtr.Zero) Native.DeleteObject(dib);
            if (Dc != IntPtr.Zero) Native.DeleteDC(Dc);
        }
    }

    internal sealed class Veil : NativeWindow, IDisposable
    {
        internal bool Visible { get; private set; }
        private Surface frame;
        private Garden garden;
        private byte lastAlpha;
        private Rectangle last;
        private bool wasLeft, lastDark;
        private double lastSway;
        private double lastTime = -1, lastVisit = -1;
        private BirdVisit lastPlan;
        private Sky lastSky;
        public Veil()
        {
            CreateHandle(new CreateParams {Caption="疏影 · Dapple", Width=1, Height=1,
                Style=unchecked((int)0x80000000), ExStyle=Native.ExStyle});
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x84) { m.Result = new IntPtr(-1); return; } // HTTRANSPARENT
            if (m.Msg == 0x21) { m.Result = new IntPtr(3); return; }  // MA_NOACTIVATE
            if (m.Msg == 0x10) { Application.Exit(); return; }
            base.WndProc(ref m);
        }

        public void Hide()
        {
            if (Visible) Native.ShowWindow(Handle, 0);
            Visible = false;
        }

        public void Release()
        {
            Hide();
            if (garden != null) { garden.Dispose(); garden = null; }
            if (frame != null) { frame.Dispose(); frame = null; }
        }

        public bool Present(Rectangle box, Scene mode, int slot, bool left, double phase, byte alpha, IntPtr onlyWhileActive,
                            bool echo = false, bool dark = false, double sway = 1, bool canopy = false, int readingEnd = 0,
                            double visit = -1, BirdVisit plan = null, Sky sky = default(Sky))
        {
            bool invalid = false;
            if (canopy) {
                if (garden != null) { garden.Dispose(); garden = null; }
            } else if (garden == null || mode != garden.Mode || slot != garden.Slot || echo != garden.Echo || dark != garden.Dark || garden.Sway != sway) {
                Garden next = new Garden(mode, slot, echo, dark, sway);
                if (garden != null) garden.Dispose();
                garden = next;
                invalid = true;
            }
            if (frame == null || frame.W != box.Width || frame.H != box.Height || (frame.Shade != null) != canopy
                    || (canopy && frame.Shade.ReadingEnd != readingEnd)) {
                Surface next = new Surface(box.Width, box.Height, canopy, readingEnd);
                if (frame != null) frame.Dispose();
                frame = next;
                invalid = true;
            }
            if (invalid || !sky.Same(lastSky) || (canopy && lastAlpha != alpha) || wasLeft != left || lastTime != phase || lastVisit != visit || lastPlan != plan || lastDark != dark || lastSway != sway) {
                if (canopy) frame.Shade.Render(phase, dark, sway, frame.Bits, visit, plan, alpha, sky);
                else {
                    garden.Sun = sky;
                    frame.Wind.Render(garden, phase, left, frame.Bits);
                }
                lastSky = sky;
                lastTime = phase; lastVisit = visit; lastPlan = plan; wasLeft = left; lastDark = dark; lastSway = sway;
            } else if (Visible && lastAlpha == alpha && last == box) {
                return false;
            }
            // Never publish a stale frame after focus changed while rasterizing.
            if (Native.GetForegroundWindow() != onlyWhileActive) { Hide(); return false; }
            Native.POINT pos = new Native.POINT(box.X, box.Y);
            Native.POINT size = new Native.POINT(frame.W, frame.H);
            Native.POINT zero = new Native.POINT();
            Native.BLEND b = new Native.BLEND { opacity = canopy ? (byte)255 : alpha, format = 1 };
            if (!Native.UpdateLayeredWindow(Handle, IntPtr.Zero, ref pos, ref size, frame.Dc, ref zero, 0, ref b, 2))
                throw new Win32Exception();
            if (!Visible && !Native.SetWindowPos(Handle, Native.Topmost, 0, 0, 0, 0, 0x53))
                throw new Win32Exception(); // NOSIZE | NOMOVE | NOACTIVATE | SHOWWINDOW
            Visible = true; lastAlpha = alpha; last = box;
            return true;
        }

        public void Dispose() { Release(); DestroyHandle(); }
    }
}
