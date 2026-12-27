using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;

namespace MarginScenes
{
    internal enum Sides { Both, Right, Left, ByScene }
    internal enum HeightBand { ByScene, Upper, Lower }
    internal struct Margins
    {
        internal Rectangle Right, Left;
        internal int ReadingEnd;
        internal bool Any { get { return !Right.IsEmpty || !Left.IsEmpty; } }
    }

    internal sealed class Target
    {
        private IntPtr cachedHandle;
        private uint cachedPid;
        private string cachedName = "";
        private bool cachedMain;
        public bool AlsoWorkBuddy, AlsoClaude;
        public bool IsCodex { get { return cachedMain && Accept(cachedName,false,false); } }

        public static bool Accept(string name, bool workBuddy, bool claude)
        {
            return String.Equals(name, "ChatGPT", StringComparison.OrdinalIgnoreCase)
                || String.Equals(name, "Codex", StringComparison.OrdinalIgnoreCase)
                || (workBuddy && String.Equals(name, "WorkBuddy", StringComparison.OrdinalIgnoreCase))
                || (claude && String.Equals(name, "Claude", StringComparison.OrdinalIgnoreCase));
        }

        // No titles, client pixels, control values, chat storage or process command lines.
        public bool Matches(IntPtr h)
        {
            uint pid;
            if (h == IntPtr.Zero || Native.GetWindowThreadProcessId(h, out pid) == 0) return false;
            if (h != cachedHandle || pid != cachedPid) {
                cachedHandle = h; cachedPid = pid; cachedName = ""; cachedMain = false;
                if (Native.GetWindow(h, 4) != IntPtr.Zero) return false;  // GW_OWNER
                StringBuilder cls = new StringBuilder(96);
                Native.GetClassName(h, cls, cls.Capacity);
                string c = cls.ToString();
                if (c != "Chrome_WidgetWin_1" && c != "WinUIDesktopWin32WindowClass"
                    && !c.StartsWith("HwndWrapper[ChatGPT", StringComparison.OrdinalIgnoreCase))
                    return false;
                try {
                    using (Process p = Process.GetProcessById((int)pid)) cachedName = p.ProcessName;
                    cachedMain = true;
                } catch (ArgumentException) { }
                  catch (InvalidOperationException) { }
                  catch (System.ComponentModel.Win32Exception) { }
            }
            return cachedMain && Accept(cachedName, AlsoWorkBuddy, AlsoClaude);
        }

        internal static bool IsLow(Scene scene, HeightBand band)
        {
            return band == HeightBand.Lower ||
                (band == HeightBand.ByScene && (scene == Scene.Pond || scene == Scene.Mountains));
        }

        // Window calibration in 96-DPI units. The right edge assumes a 260 DIP
        // sidebar. The left edge also leaves room for the text if the sidebar closes.
        // Taking the union of the two possible text columns needs no screen access.
        public static Margins Layout(Rectangle window, Rectangle screen, uint dpi, bool collapsed, bool roomy,
            Scene scene = Scene.Leaves, HeightBand band = HeightBand.ByScene, bool canopy = false)
        {
            Margins pair = new Margins();
            double scale = Math.Max(1, Math.Min(4, dpi / 96.0));
            if (window.Width < 630 * scale || window.Height < 376 * scale) return pair;
            int side = collapsed ? 0 : (int)Math.Ceiling(260 * scale);
            int text = (int)Math.Ceiling((roomy ? 880 : 740) * scale);
            // Leave extra horizontal space beside the composer and its shadow.
            bool low = IsLow(scene, band);
            int space = (int)Math.Ceiling((low ? 40 : 24) * scale);
            int rail = (int)Math.Ceiling(12 * scale);
            int header = (int)Math.Ceiling(88 * scale);
            int foot = (int)Math.Ceiling((scene == Scene.Mountains ? 96 : 48) * scale);
            int anchor = low ? window.Bottom - foot : window.Top + header;
            // Both banks share one waterline even when the window straddles monitors.
            // Check work-area containment at the actual height, before showing either panel.
            int span = (int)Math.Floor(window.Height * .482) - header;
            if (low) span = Math.Min(span, window.Height / 2 - foot);
            int cap = Math.Min((int)Math.Round(351 * scale), 596);
            int inwardR = window.Left + (int)Math.Ceiling((window.Width + side + text) / 2.0) + space;
            int inwardL = window.Left + (window.Width - text) / 2 - space;
            int xR = window.Right - rail, xL = window.Left + side + (int)Math.Ceiling(6 * scale);
            if (canopy && scene == Scene.Leaves && !low && !roomy) {
                // One faint shadow across the reading area. Reserve toolbar, input and sidebar.
                int w = Math.Min(2100, (int)((xR-xL)*.90));
                int h = Math.Min(850, Math.Min((int)(w*.64), (int)(window.Height*.62)-header));
                h = Math.Min(h, window.Height-header-(int)Math.Ceiling(250*scale));
                w = Math.Min(w, 3*h);
                Rectangle shade = new Rectangle(xR-w, anchor, w, h);
                if (w >= 300*scale && h >= 120*scale && screen.Contains(shade)) {
                    pair.Right = shade;
                    pair.ReadingEnd = Math.Max(0, Math.Min(w, inwardR-shade.X));
                }
                return pair;
            }
            int rightW = Math.Min(xR - inwardR, cap);
            int leftW = Math.Min(inwardL - xL, (int)Math.Round(cap * .78));
            pair.Right = Fit(xR, anchor, span, rightW, scale, true, low, screen);
            pair.Left = Fit(xL, anchor, span, leftW, scale, false, low, screen);
            return pair;
        }

        private static Rectangle Fit(int edge, int anchor, int span, int available, double dpi, bool right, bool low, Rectangle screen)
        {
            int w = Math.Min(available, (int)Math.Floor(span * .9));
            if (w < 105 * dpi) return Rectangle.Empty;
            int h = (int)Math.Floor(w * Garden.Height / (double)Garden.Width);
            Rectangle box = new Rectangle(right ? edge - w : edge, low ? anchor - h : anchor, w, h);
            return screen.Contains(box) && h <= span ? box : Rectangle.Empty;
        }

        public static Sides Composition(Scene mode, Sides choice)
        {
            if(choice!=Sides.ByScene) return choice;
            bool pair=mode==Scene.Mountains || mode==Scene.Glories || mode==Scene.Grove || mode==Scene.Pond;
            return pair ? Sides.Both : Sides.Right;
        }

        // Crop the second panel at the same scale and height. Never squeeze
        // another copy of the plant into the smaller margin.
        public static Margins Arrange(Margins pair, Sides sides, bool paired)
        {
            if(sides==Sides.Left) pair.Right=Rectangle.Empty;
            if(sides==Sides.Right || (sides==Sides.Both && !paired)) pair.Left=Rectangle.Empty;
            if(!pair.Left.IsEmpty && !pair.Right.IsEmpty)
                pair.Left=new Rectangle(pair.Left.X,pair.Right.Y,Math.Min(pair.Left.Width,pair.Right.Width),pair.Right.Height);
            return pair;
        }

        public static Margins Position(IntPtr h, bool collapsed, bool roomy,
            Scene scene = Scene.Leaves, HeightBand band = HeightBand.ByScene, bool canopy = false)
        {
            Margins empty = new Margins();
            if (!Native.IsWindowVisible(h) || Native.IsIconic(h)) return empty;
            int cloaked;
            if (Native.DwmInt(h, 14, out cloaked, 4) == 0 && cloaked != 0) return empty;
            Native.RECT r;
            if (Native.DwmBounds(h, 9, out r, 16) != 0 && !Native.GetWindowRect(h, out r)) return empty;
            Native.MONITORINFO mi = new Native.MONITORINFO { cbSize = Marshal.SizeOf(typeof(Native.MONITORINFO)) };
            if (!Native.GetMonitorInfo(Native.MonitorFromWindow(h, 2), ref mi)) return empty;
            if (!Native.IsZoomed(h) && r.Bounds.Contains(mi.monitor.Bounds)) return empty;
            return Layout(r.Bounds, mi.work.Bounds, Native.GetDpiForWindow(h), collapsed, roomy, scene, band, canopy);
        }

        public static bool Uncovered(IntPtr h, IntPtr overlay, Rectangle area)
        {
            // Avoid drawing over menus, transient dialogs and pinned windows at this corner.
            if (area.Width > area.Height) {
                for (int y=1;y<6;y+=2) for (int x=1;x<10;x+=2)
                    if (!ClearAt(h, overlay, area.Left+area.Width*x/10, area.Top+area.Height*y/6)) return false;
                return true;
            }
            int cy = area.Y + area.Height / 2;
            int cx = area.X + area.Width / 2;
            return ClearAt(h, overlay, cx, cy)
                && ClearAt(h, overlay, area.Right - area.Width / 8, area.Top + area.Height / 4)
                && ClearAt(h, overlay, area.Left + area.Width / 8, area.Top + area.Height / 4)
                && ClearAt(h, overlay, area.Right - area.Width / 8, area.Bottom - area.Height / 4)
                && ClearAt(h, overlay, area.Left + area.Width / 8, area.Bottom - area.Height / 4);
        }

        private static bool ClearAt(IntPtr h, IntPtr overlay, int x, int y)
        {
            IntPtr p = Native.WindowFromPoint(new Native.POINT(x, y));
            return p != IntPtr.Zero && (p == h || p == overlay || Native.GetAncestor(p, 2) == h);
        }

        public static byte Opacity(int strength, bool soften, Func<uint> readIdle, double prior, double dt, out double next)
        {
            // The setting also controls whether Windows is queried at all.
            double target = soften ? .87 + .13 * Garden.Ease((readIdle() - 700.0) / 2900.0) : 1;
            double tau = prior > target ? .79 : .64;
            next = target + (prior - target) * Math.Exp(-Math.Min(2, Math.Max(0, dt)) / tau);
            return (byte)Math.Max(0, Math.Min(255, Math.Round(strength * next)));
        }
    }

    // One pair of state variables for the whole tree, independent of the wind clock.
    // Exact critical damping for a constant target over dt. A new input changes the
    // acceleration, never the current opacity or its velocity.
    internal sealed class ShadeFade
    {
        internal double Value { get; private set; }
        private double velocity;

        internal void Reset(double value=0)
        {
            Value=value;
            velocity=0;
        }

        internal byte Advance(int strength,bool soften,Func<uint> readIdle,double dt,bool hiding=false)
        {
            double target=hiding ? 0 : 1;
            if(soften && !hiding) {
                double u=Math.Max(0,Math.Min(1,(readIdle()-700.0)/2900.0));
                target=.87+.13*u*u*u*(10+u*(-15+6*u));
            }
            dt=Math.Min(2,Math.Max(0,dt));
            double rate=hiding ? 4.7 : 1.95;
            double x=Value-target, k=velocity+rate*x, decay=Math.Exp(-rate*dt);
            double next=target+(x+k*dt)*decay;
            velocity=(velocity-rate*k*dt)*decay;
            Value=Math.Max(0,Math.Min(1,next));
            if(Value!=next) velocity=0;
            return (byte)Math.Max(0,Math.Min(255,Math.Round(strength*Value)));
        }
    }
}
