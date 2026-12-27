using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using MarginScenes;

// Read-only local observation. No window titles, client text, typed keys or screenshots.
internal static class Observe
{
    [DllImport("user32.dll")] private static extern bool EnumWindows(Visit visit, IntPtr data);
    private delegate bool Visit(IntPtr h, IntPtr data);
    [DllImport("user32.dll", EntryPoint="GetWindowLongW")] private static extern int Style(IntPtr h, int prop);
    [DllImport("user32.dll")] private static extern int GetGuiResources(IntPtr proc, int kind);

    private sealed class Bucket
    {
        public double Duration, Cpu;
        public int Samples;
    }

    public static int Main(string[] args)
    {
        Native.SetThreadDpiAwarenessContext(new IntPtr(-4));
        string path = Path.GetFullPath(@"desktop\Dapple.exe");
        Process shade = null;
        foreach (Process p in Process.GetProcessesByName("Dapple")) {
            if (!String.Equals(p.MainModule.FileName, path, StringComparison.OrdinalIgnoreCase)) continue;
            if (shade != null) { Console.WriteLine("Multiple instances"); return 2; }
            shade = p;
        }
        if (shade == null) { Console.WriteLine("No matching process"); return 3; }
        List<IntPtr> layers = new List<IntPtr>();
        EnumWindows(delegate(IntPtr h, IntPtr _) {
            uint pid; Native.GetWindowThreadProcessId(h, out pid);
            if (pid == shade.Id && (Style(h, -20) & Native.ExStyle) == Native.ExStyle) layers.Add(h);
            return true;
        }, IntPtr.Zero);
        if (layers.Count != 2) { Console.WriteLine("Expected two panels, found " + layers.Count); return 4; }
        int seconds = args.Length > 0 ? Math.Max(1, Math.Min(300, int.Parse(args[0]))) : 30;
        Dictionary<string,Bucket> sums = new Dictionary<string,Bucket>();
        Target target = new Target {
            AlsoWorkBuddy = Array.IndexOf(args, "--workbuddy") >= 0,
            AlsoClaude = Array.IndexOf(args, "--claude") >= 0
        };
        Stopwatch clock = Stopwatch.StartNew();
        string previous = "";
        double previousTime = 0, cpu = 0, ws = 0, privateMB = 0;
        int badFocus = 0, through = 0, back = 0, badBound = 0, covered = 0, high = 0, low = Int32.MaxValue;
        int activeSamples = 0, awaySamples = 0;
        do {
            if (shade.HasExited) { Console.WriteLine("App closed"); return 5; }
            IntPtr fg = Native.GetForegroundWindow();
            bool eligible = target.Matches(fg);
            List<Rectangle> rects = new List<Rectangle>();
            foreach (IntPtr layer in layers) {
                if (fg == layer) ++badFocus;
                if (!Native.IsWindowVisible(layer)) continue;
                Native.RECT r; Native.GetWindowRect(layer,out r);
                rects.Add(r.Bounds);
            }
            rects.Sort((a,b) => a.X.CompareTo(b.X));
            bool shown = rects.Count>0;
            string status = !shown ? (eligible ? "target-hidden" : "away-hidden") : eligible ? "active" : "switching";
            foreach(Rectangle box in rects) status += "-" + box.Width + "x" + box.Height;
            double now = clock.Elapsed.TotalSeconds;
            shade.Refresh();
            double cost = shade.TotalProcessorTime.TotalSeconds;
            if (status == previous) {
                if (!sums.ContainsKey(status)) sums.Add(status, new Bucket());
                Bucket b = sums[status]; b.Cpu += cost - cpu; b.Duration += now - previousTime; ++b.Samples;
                if (shown && !eligible) ++back;
                if (!shown && !eligible) ++awaySamples;
                if (shown && eligible) ++activeSamples;
                if (shown && eligible) foreach (Rectangle box in rects) {
                    bool valid=false;
                    for (int flags=0; flags<4 && !valid; ++flags) {
                        if (target.IsCodex && flags < 2 && box == Target.Position(fg, flags!=0, false, Scene.Leaves, HeightBand.ByScene, true).Right) {
                            valid = true; break;
                        }
                        foreach (Scene height in new[]{Scene.Leaves,Scene.Pond,Scene.Mountains}) {
                            Margins expected = Target.Position(fg, (flags&1)!=0, (flags&2)!=0, height);
                            valid = box==expected.Left || box==expected.Right || box==Target.Arrange(expected,Sides.Both,true).Left;
                            if (valid) break;
                        }
                    }
                    if (!valid) ++badBound;
                    for (int a = 1; a < 10; a+=2) for (int bRow = 1; bRow < 6; bRow+=2) {
                        IntPtr hit = Native.WindowFromPoint(new Native.POINT(box.Left + box.Width * a / 10, box.Top + box.Height * bRow / 6));
                        if (Native.GetAncestor(hit, 2) == fg) ++through;
                        if (layers.Contains(hit)) ++covered;
                    }
                }
            }
            ws = Math.Max(ws, shade.WorkingSet64 / 1048576.0);
            privateMB = Math.Max(privateMB, shade.PrivateMemorySize64 / 1048576.0);
            int handles = GetGuiResources(shade.Handle, 0);
            high = Math.Max(high, handles); low = Math.Min(low, handles);
            previousTime = now; cpu = cost; previous = status;
            if (now > seconds) break;
            Thread.Sleep(250);
        } while (true);
        foreach (var pair in sums) {
            Bucket b = pair.Value;
            Console.WriteLine("{0,-20} samples={1} elapsed={2:F3}s CPU={3:F5}s machine={4:F4}%",
                pair.Key, b.Samples, b.Duration, b.Cpu, 100 * b.Cpu / (Environment.ProcessorCount * b.Duration));
        }
        Console.WriteLine("Peak WS {0:F2} MiB, private {1:F2} MiB, GDI {2}-{3}", ws, privateMB, low, high);
        Console.WriteLine("Hit target={0} hit overlay={1} overlay focused={2} visible away={3} wrong bounds={4}", through, covered, badFocus, back, badBound);
        Console.WriteLine("Visible target samples={0}, hidden away samples={1}", activeSamples, awaySamples);
        if (covered + badFocus + back + badBound > 0) return 6;
        if (activeSamples == 0 || through == 0) {
            Console.WriteLine("Inconclusive: no visible target hit. Bring the target window to the front.");
            return 7;
        }
        if (awaySamples == 0) Console.WriteLine("Not observed: hiding on switch to another app.");
        return 0;
    }
}
