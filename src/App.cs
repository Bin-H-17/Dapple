using System;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

[assembly: AssemblyTitle("疏影 · Dapple")]
[assembly: AssemblyProduct("Dapple")]
[assembly: AssemblyDescription("独立的阅读光影工具，与 OpenAI 无关")]
[assembly: AssemblyVersion("0.5.0.0")]
[assembly: AssemblyFileVersion("0.5.0.0")]
[assembly: AssemblyInformationalVersion("0.5.0-dev")]

namespace MarginScenes
{
    internal static class Program
    {
        private const string Quit = @"Local\DappleForCodex.Exit";
        private const string Toggle = @"Local\DappleForCodex.Pause";
        private const string Cycle = @"Local\DappleForCodex.Next";

        [STAThread]
        public static int Main(string[] args)
        {
            string option = args.Length > 0 ? args[0].ToLowerInvariant() : "";
            if (option != "" && option != "--start" && option != "--exit"
                && option != "--toggle" && option != "--next") return 2;
            bool fresh;
            using (EventWaitHandle quit = new EventWaitHandle(false, EventResetMode.AutoReset, Quit, out fresh)) {
                if (!fresh) {
                    if (option == "--start") return 0;
                    if (option == "--next" || option == "--toggle") {
                        EventWaitHandle signal;
                        if (!EventWaitHandle.TryOpenExisting(option == "--next" ? Cycle : Toggle, out signal)) return 1;
                        using (signal) signal.Set();
                    } else quit.Set(); // double-clicking the app a second time closes it
                    return 0;
                }
                if (option == "--exit" || option == "--toggle" || option == "--next") return 0;
                using (EventWaitHandle pause = new EventWaitHandle(false, EventResetMode.AutoReset, Toggle))
                using (EventWaitHandle next = new EventWaitHandle(false, EventResetMode.AutoReset, Cycle)) {
                    Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);
                    Native.SetThreadDpiAwarenessContext(new IntPtr(-4));
                    using (ShadeApp app = new ShadeApp(quit, pause, next)) Application.Run(app);
                }
            }
            return 0;
        }
    }

    internal sealed class ShadeApp : ApplicationContext
    {
        private static readonly Func<uint> ReadIdle = Native.Idle;
        private readonly Stopwatch clock = Stopwatch.StartNew();
        private readonly Timer timer = new Timer();
        private readonly Target targets = new Target();
        private readonly Veil right = new Veil(), left = new Veil();
        private readonly ContextMenuStrip menu = new ContextMenuStrip();
        private readonly NotifyIcon tray = new NotifyIcon();
        private readonly Icon icon;
        private readonly Native.EventProc events;
        private readonly IntPtr foregroundEvents, movingEvents, minimizeEvents;
        private readonly EventWaitHandle quit, pause, next;
        private readonly ToolStripMenuItem[] scenes = new ToolStripMenuItem[Garden.Titles.Length];
        private readonly ToolStripMenuItem[] levels = new ToolStripMenuItem[3], winds = new ToolStripMenuItem[3], placements = new ToolStripMenuItem[4];
        private readonly int[] strengths = {142, 202, 255};
        private ToolStripMenuItem toggle, soften, frozen, dark, collapsed, roomy, spread;
        private ToolStripMenuItem visitorMenu, recurring, invite;
        private readonly VisitClock visits = new VisitClock(Environment.TickCount);
        private bool english = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName != "zh";
        private Scene mode;
        private int strength = 1, wind = 1;
        private readonly ToolStripMenuItem[] heights = new ToolStripMenuItem[3];
        private HeightBand band = HeightBand.ByScene;
        private Sides sides = Sides.ByScene;
        private readonly double[] rates = { .64, 1.0, 1.31 };
        private readonly double[] sway = { .63, 1.0, 1.27 };
        private readonly ShadeFade shadeFade = new ShadeFade();
        private readonly int windSeed = Environment.TickCount;
        private Sky treeSky;
        private int sunSlot = -1, windowSlot = -1;
        private bool paused, fadingOut, contrast, reduced, closed;
        private IntPtr moving, active;
        private double lastMotion, brightness, refreshed = -100, obscuredCheck, phase, lastTick;
        private double inactiveAt;
        private bool clearR, clearL;
        private Rectangle oldR, oldL;
        private int trouble;

        internal ShadeApp(EventWaitHandle stop, EventWaitHandle hush, EventWaitHandle cycle)
        {
            quit = stop; pause = hush; next = cycle;
            icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            SetupMenu();
            tray.Icon = icon;
            tray.ContextMenuStrip = menu;
            tray.MouseClick += delegate(object sender, MouseEventArgs e) {
                if (e.Button == MouseButtons.Left) Pause();
            };
            SyncMenu();
            tray.Visible = true;
            events = OnForeground;
            // WINEVENT_OUTOFCONTEXT. Only foreground, move/resize and minimize changes.
            foregroundEvents = Native.SetWinEventHook(Native.Foreground, Native.Foreground, IntPtr.Zero, events, 0, 0, 0);
            movingEvents = Native.SetWinEventHook(Native.MoveStart, Native.MoveEnd, IntPtr.Zero, events, 0, 0, 0);
            minimizeEvents = Native.SetWinEventHook(Native.MinimizeStart, Native.MinimizeStart, IntPtr.Zero, events, 0, 0, 0);
            timer.Tick += Tick;
            timer.Interval = 50;
            timer.Start();
        }

        private void SetupMenu()
        {
            menu.ShowImageMargin = false;
            menu.ShowCheckMargin = true;
            menu.ShowItemToolTips = false;
            if (!SystemInformation.HighContrast) {
                menu.Renderer = new PaperMenu();
                menu.Font = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Regular);
                menu.Padding = new Padding(2,5,2,5);
            }
            for (int j=0; j < scenes.Length; ++j) {
                int index = j;
                scenes[j] = new ToolStripMenuItem(Garden.Titles[index], null, delegate { SelectMode((Scene)index); });
                scenes[j].ShortcutKeyDisplayString = Garden.Painters[j];
                menu.Items.Add(scenes[j]);
            }
            menu.Items.Add(new ToolStripSeparator());
            ToolStripMenuItem shades = new ToolStripMenuItem("浓淡");
            ToolStripMenuItem windMenu = new ToolStripMenuItem("风与节奏");
            ToolStripMenuItem layout = new ToolStripMenuItem("留白位置");
            string[] weights = { "更淡", "自然", "清晰" };
            string[] motion = { "轻拂", "自然", "风起" };
            string[] vertical = { "高度随景", "靠上", "靠下" };
            string[] edges = { "两侧合景", "仅右侧", "仅左侧" };
            placements[3] = new ToolStripMenuItem("左右随景", null, delegate { sides = Sides.ByScene; SyncMenu(); });
            layout.DropDownItems.Add(placements[3]);
            for (int j=0;j<3;j++) {
                int k=j;
                levels[j] = new ToolStripMenuItem(weights[j], null, delegate { strength = k; SyncMenu(); });
                winds[j] = new ToolStripMenuItem(motion[j], null, delegate { wind = k; frozen.Checked = false; SyncMenu(); });
                placements[j] = new ToolStripMenuItem(edges[j], null, delegate { spread.Checked = false; sides = (Sides)k; SyncMenu(); });
                heights[j] = new ToolStripMenuItem(vertical[j], null, delegate { if ((HeightBand)k == HeightBand.Lower) spread.Checked = false; band = (HeightBand)k; SyncMenu(); });
                shades.DropDownItems.Add(levels[j]);
                windMenu.DropDownItems.Add(winds[j]);
                layout.DropDownItems.Add(placements[j]);
            }
            soften = Check("操作时稍淡", true);
            frozen = Check("静止", false);
            dark = Check("深色页面", false);
            collapsed = Check("已收起侧栏", false);
            roomy = Check("加宽正文留白", false);
            spread = Check("树影入页", true);
            spread.CheckedChanged += delegate {
                if (spread.Checked) {
                    sides = Sides.ByScene; band = HeightBand.ByScene; roomy.Checked = false;
                }
                SyncMenu();
            };
            roomy.CheckedChanged += delegate { if (roomy.Checked) spread.Checked = false; };
            visitorMenu = new ToolStripMenuItem("枝头来客");
            recurring = Check("偶尔来访", true);
            recurring.CheckedChanged += delegate { if (!recurring.Checked) visits.Cancel(); };
            invite = new ToolStripMenuItem("请它来一次", null, delegate {
                visits.Invite();
                if (paused) Pause();
            });
            visitorMenu.DropDownItems.Add(recurring);
            visitorMenu.DropDownItems.Add(invite);
            frozen.CheckedChanged += delegate { if (frozen.Checked) visits.Cancel(); };
            menu.Items.Add(spread);
            menu.Items.Add(visitorMenu);
            shades.DropDownItems.Add(new ToolStripSeparator());
            shades.DropDownItems.Add(soften);
            shades.DropDownItems.Add(dark);
            layout.DropDownItems.Add(new ToolStripSeparator());
            layout.DropDownItems.AddRange(heights);
            layout.DropDownItems.Add(new ToolStripSeparator());
            layout.DropDownItems.Add(collapsed);
            layout.DropDownItems.Add(roomy);
            menu.Items.Add(shades);
            menu.Items.Add(windMenu);
            menu.Items.Add(layout);
            menu.Items.Add(frozen);
            ToolStripMenuItem apps = new ToolStripMenuItem("也显示在");
            ToolStripMenuItem buddy = Check("WorkBuddy", false);
            ToolStripMenuItem claude = Check("Claude", false);
            buddy.CheckedChanged += delegate { targets.AlsoWorkBuddy = buddy.Checked; };
            claude.CheckedChanged += delegate { targets.AlsoClaude = claude.Checked; };
            apps.DropDownItems.Add(buddy);
            apps.DropDownItems.Add(claude);
            menu.Items.Add(apps);
            menu.Items.Add("English", null, delegate { english = !english; SetLanguage(); SyncMenu(); });
            menu.Items.Add(new ToolStripSeparator());
            toggle = new ToolStripMenuItem("", null, delegate { Pause(); });
            menu.Items.Add(toggle);
            menu.Items.Add("退出疏影", null, delegate { ExitThread(); });
            foreach (ToolStripItem entry in menu.Items)
                if (entry is ToolStripMenuItem) entry.Padding = new Padding(2,3,9,3);
            SetLanguage();
            menu.Opening += delegate {
                right.Hide(); left.Hide(); shadeFade.Reset();
                invite.Enabled = !frozen.Checked && !Native.Reduced() && !Native.Contrast();
            };
            menu.Closed += delegate { if (!closed) timer.Interval = 60; };
        }

        private void SetLanguage()
        {
            MenuText.Apply(menu.Items,english);
            for (int i=0; i<scenes.Length; ++i)
                scenes[i].ShortcutKeyDisplayString=MenuText.Translate(Garden.Painters[i],english);
        }

        private static ToolStripMenuItem Check(string name, bool used)
        {
            return new ToolStripMenuItem(name) { Checked = used, CheckOnClick = true };
        }

        private void SelectMode(Scene value)
        {
            if (mode!=value) {
                shadeFade.Reset();
                sunSlot = windowSlot = -1;
            }
            mode = value; SyncMenu(); timer.Interval = 40;
        }

        private void SyncMenu()
        {
            for (int i = 0; i < scenes.Length; i++) {
                scenes[i].Checked = (int)mode == i;
            }
            for (int i=0;i<3;i++) {
                levels[i].Checked = strength == i;
                winds[i].Checked = wind == i;
                heights[i].Checked = (int)band == i;
                placements[i].Checked = (int)sides == i;
            }
            spread.Available = mode == Scene.Leaves;
            visitorMenu.Available = mode == Scene.Leaves && spread.Checked;
            if (!visitorMenu.Available) visits.Cancel();
            placements[3].Checked = sides == Sides.ByScene;
            tray.Text = english ? (paused ? "Dapple · Click to show" : "Dapple · " + scenes[(int)mode].Text + " · Right-click for options")
                : (paused ? "疏影已收起 · 单击展开" : "疏影 · " + scenes[(int)mode].Text + "   单击收起，右键设置");
            toggle.Text = MenuText.Translate(paused ? "展开" : "收起",english);
        }

        private void Pause()
        {
            paused = !paused;
            fadingOut = paused && mode == Scene.Leaves && !reduced && !frozen.Checked
                        && active != IntPtr.Zero && (right.Visible || left.Visible);
            if (paused && !fadingOut) { right.Release(); left.Release(); }
            SyncMenu(); timer.Interval = 45;
        }

        private void OnForeground(IntPtr hook, uint evt, IntPtr h, int obj, int child, uint thread, uint ms)
        {
            if (closed) return;
            if (evt == Native.MoveStart && h == active) {
                moving = h; lastMotion = clock.Elapsed.TotalSeconds;
            }
            if (evt == Native.MoveEnd || evt == Native.Foreground) moving = IntPtr.Zero;
            if (evt == Native.Foreground || (h == active && evt != Native.MoveEnd)) {
                right.Hide(); left.Hide(); clearR = clearL = false; obscuredCheck = 0;
                shadeFade.Reset();
            }
            if (!paused && timer.Interval > 50) timer.Interval = 40;
        }

        private void SleepUntilChange(double now)
        {
            right.Hide(); left.Hide(); brightness = 0; obscuredCheck = 0;
            shadeFade.Reset();
            if (fadingOut) { fadingOut=false; right.Release(); left.Release(); }
            if (active != IntPtr.Zero) { inactiveAt = now; active = IntPtr.Zero; }
            if (now - inactiveAt > 90) { right.Release(); left.Release(); }
            timer.Interval = foregroundEvents == IntPtr.Zero ? 200 : 640;
        }

        private void Tick(object sender, EventArgs args)
        {
            if (closed) return;
            if (quit.WaitOne(0)) { ExitThread(); return; }
            if (pause.WaitOne(0)) Pause();
            if (next.WaitOne(0)) SelectMode((Scene)(((int)mode + 1) % scenes.Length));
            double now = clock.Elapsed.TotalSeconds;
            try {
                Step(now);
                trouble = 0;
            } catch (System.ComponentModel.Win32Exception) {
                // Desktop/monitor can temporarily go away during lock, sleep or an RDP switch.
                { right.Release(); left.Release(); } timer.Interval = 900;
                if (++trouble >= 6) ExitThread();
            }
        }

        internal static int SunbeamSlot(int previous, bool animate, DateTime now)
        {
            return !animate && previous >= 0 ? previous : now.Hour * 6 + now.Minute / 10;
        }

        private void Step(double now)
        {
            IntPtr h = Native.GetForegroundWindow();
            if (moving != IntPtr.Zero && now - lastMotion > 45) moving = IntPtr.Zero;
            if ((paused && !fadingOut) || menu.Visible || moving != IntPtr.Zero || !targets.Matches(h)) {
                SleepUntilChange(now); return;
            }
            if (now - refreshed > 1.8 || active != h) {
                contrast = Native.Contrast(); reduced = Native.Reduced(); refreshed = now;
            }
            if (contrast) { SleepUntilChange(now); return; }
            if (fadingOut && (active!=h || reduced || frozen.Checked || mode!=Scene.Leaves)) {
                SleepUntilChange(now); return;
            }
            bool canopy = mode == Scene.Leaves && spread.Checked && targets.IsCodex;
            Margins margins = Target.Position(h, collapsed.Checked, roomy.Checked, mode, band, canopy);
            Sides placement = Target.Composition(mode,sides);
            margins = Target.Arrange(margins,placement,targets.IsCodex);
            if (!margins.Any) { SleepUntilChange(now); return; }
            if (active != h || now >= obscuredCheck || oldR != margins.Right || oldL != margins.Left) {
                clearR = !margins.Right.IsEmpty && Target.Uncovered(h,right.Handle,margins.Right);
                clearL = !margins.Left.IsEmpty && Target.Uncovered(h,left.Handle,margins.Left);
                oldR = margins.Right; oldL = margins.Left;
                obscuredCheck = now + .18;
            }
            if (!clearR) right.Hide();
            if (!clearL) left.Hide();
            if (!clearR && !clearL) { SleepUntilChange(now); return; }
            bool animate = !reduced && !frozen.Checked;
            double elapsed = h != active ? .06 : Math.Min(.2,now - lastTick);
            if (h != active) { brightness = .18; shadeFade.Reset(); active = h; }
            lastTick = now;
            if (animate) phase += elapsed * rates[wind];
            byte alpha;
            if (animate && mode == Scene.Leaves) {
                alpha = shadeFade.Advance(strengths[strength],soften.Checked,ReadIdle,elapsed,fadingOut);
                if (fadingOut && alpha==0) { SleepUntilChange(now); return; }
            } else if (animate) {
                alpha = Target.Opacity(strengths[strength], soften.Checked, ReadIdle, brightness, elapsed, out brightness);
            } else {
                alpha = (byte)(strengths[strength] * .93); brightness = .93; shadeFade.Reset(.93);
            }
            // Sunlight follows local clock time even after a long pause. Hold the exact
            // projection when Still or reduced motion is selected. Never query location.
            Sky sky=default(Sky);
            if (mode==Scene.Leaves) {
                if (animate || sunSlot<0) {
                    int sample=(int)(DateTime.Now.TimeOfDay.TotalSeconds/15);
                    if(sample!=sunSlot) {
                        sunSlot=sample;
                        treeSky=new Sky(windSeed,sample/240.0);
                    }
                }
                sky=treeSky;
            }
            int slot = 72;
            if (mode == Scene.Window) {
                windowSlot = SunbeamSlot(windowSlot, animate, DateTime.Now);
                slot = windowSlot;
            }
            bool space = canopy && clearR && Sparrow.Fits(margins.Right.Width,margins.Right.Height);
            double visit = visits.Advance(elapsed,space && animate,recurring.Checked);
            if (clearR) right.Present(margins.Right, mode, slot, false, phase, alpha, h, false, dark.Checked, sway[wind], canopy, margins.ReadingEnd, visit, visits.Current, sky);
            bool echo = placement == Sides.Both && !margins.Right.IsEmpty;
            if (clearL) left.Present(margins.Left, mode, slot, true, phase, echo ? (byte)(alpha * .76) : alpha, h, echo, dark.Checked, sway[wind], sky:sky);
            // Spend the extra frames only on wingbeats, not the minutes between visits.
            bool flying = visit >= 0 && visits.Current.InFlight(visit);
            bool quiet = mode==Scene.Leaves && visit<0 && !fadingOut && shadeFade.Value>.86 && sky.Quiet(phase);
            timer.Interval = !animate ? 240 : flying ? 30 : quiet ? 145 : canopy ? 55 : (mode == Scene.Mountains || mode == Scene.Window || mode == Scene.Grove || mode == Scene.Pond ? 74 : 42);
        }

        protected override void ExitThreadCore()
        {
            Shutdown();
            base.ExitThreadCore();
        }

        private void Shutdown()
        {
            if (closed) return;
            closed = true;
            timer.Stop();
            if (foregroundEvents != IntPtr.Zero) Native.UnhookWinEvent(foregroundEvents);
            if (minimizeEvents != IntPtr.Zero) Native.UnhookWinEvent(minimizeEvents);
            if (movingEvents != IntPtr.Zero) Native.UnhookWinEvent(movingEvents);
            right.Dispose(); left.Dispose();
            tray.Visible = false;
            tray.Dispose(); menu.Dispose(); icon.Dispose(); timer.Dispose();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) Shutdown();
            base.Dispose(disposing);
        }
    }

    // Keep the standard menu hierarchy and keyboard handling; soften only the paint.
    internal sealed class PaperMenu : ToolStripProfessionalRenderer
    {
        private readonly Color leaf = Color.FromArgb(42,95,73);
        internal PaperMenu() { RoundedEdges = false; }
        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            e.Graphics.Clear(Color.FromArgb(250,250,246));
        }
        protected override void OnRenderImageMargin(ToolStripRenderEventArgs e) { }
        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (e.Item.Selected) {
                using (Brush b = new SolidBrush(Color.FromArgb(229,238,229)))
                    e.Graphics.FillRectangle(b, 3,1, e.Item.Width-6, e.Item.Height-2);
            }
        }
        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            ToolStripMenuItem item = e.Item as ToolStripMenuItem;
            bool author=item!=null && item.ShortcutKeyDisplayString==e.Text && item.Text!=e.Text;
            e.TextColor=author?Color.FromArgb(113,120,109):((item!=null && item.Checked) || e.Item.Selected?leaf:Color.FromArgb(48,54,50));
            base.OnRenderItemText(e);
        }
        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            using (Pen p = new Pen(Color.FromArgb(223,228,219)))
                e.Graphics.DrawLine(p,10,e.Item.Height/2,e.Item.Width-10,e.Item.Height/2);
        }
        protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
        {
            int h = e.Item.Height, d = Math.Max(3,h/7);
            int x=e.ImageRectangle.Left+e.ImageRectangle.Width/2, y=h/2;
            var state=e.Graphics.Save();
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using(Pen pen=new Pen(leaf,Math.Max(1.6f,d*.4f)))
                e.Graphics.DrawLines(pen,new[]{new Point(x-d,y),new Point(x-1,y+d-1),new Point(x+d+1,y-d)});
            e.Graphics.Restore(state);
        }
    }
}
