using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using MarginScenes;

internal static class Checks
{
    private static int n;
    private static void Require(bool ok, string reason)
    {
        if (!ok) throw new InvalidOperationException("FAIL: " + reason);
        n++;
    }


    private static void Behavior()
    {
        Require(Target.Accept("ChatGPT", false, false) && Target.Accept("CODEX", false, false), "target app");
        Require(!Target.Accept("chrome", true, true) && !Target.Accept("Code", true, true), "unrelated app");
        Require(!Target.Accept("WorkBuddy", false, true) && !Target.Accept("Claude", true, false), "opt in");
        Require(Target.Accept("WorkBuddy", true, false) && Target.Accept("Claude", false, true), "optional apps");
        double value = 1;
        for (int j = 0; j < 100; ++j) Target.Opacity(202, true, 0, value, .05, out value);
        Require(value >= .869 && value < .872, "gentle input fade");
        for (int j = 0; j < 160; ++j) Target.Opacity(202, true, (uint)(j * 50), value, .05, out value);
        Require(value > .99 && value <= 1, "fade back");
        Require(Target.Opacity(255, false, 0, 1, .1, out value) == 255, "no automatic dimming");
        Rectangle screen = new Rectangle(0, 0, 2560, 1528);
        Margins sample = Target.Layout(screen,screen,144,false,false);
        Require(sample.Left == new Rectangle(399,132,290,322), "reference left");
        Require(sample.Right == new Rectangle(2066,132,476,528), "reference right");
        foreach(Rectangle a in new[]{sample.Right,sample.Left}) {
            Require(!a.IntersectsWith(new Rectangle(0,0,389,1528)),"sidebar");
            Require(!a.IntersectsWith(new Rectangle(921,0,1110,1528)),"reading column");
            Require(!a.IntersectsWith(new Rectangle(921,1060,1110,468)),"composer");
            Require(!a.IntersectsWith(new Rectangle(0,0,2560,128)),"top row");
            Require(!a.IntersectsWith(new Rectangle(2544,0,16,1528)),"scrollbar");
        }
        Require(!Target.Layout(new Rectangle(0,0,400,250),screen,96,false,false).Any, "small window");
        Require(!Target.Layout(new Rectangle(20,30,1438,1051),screen,144,false,false).Any, "too narrow for split");
        Require(!Target.Layout(new Rectangle(40,-890,2000,1200),screen,96,false,false).Any, "offscreen top");
        // A tall input box must not touch either bank. Check both hidden and visible sidebar assumptions.
        foreach (Scene mode in new[]{ Scene.Glories, Scene.Grove, Scene.Pond, Scene.Mountains }) {
            bool low = mode == Scene.Mountains || mode == Scene.Pond;
            Margins q = Target.Arrange(Target.Layout(screen,screen,144,false,false,mode),Sides.Both,true);
            Require(!q.Left.IsEmpty && !q.Right.IsEmpty,"reference pair");
            Require(q.Left.Y == q.Right.Y && q.Left.Bottom == q.Right.Bottom,"one bank");
            Require(q.Right.Bottom == (mode==Scene.Mountains?1384:mode==Scene.Pond?1456:660),"reference height");
            foreach (Rectangle box in new[]{q.Left,q.Right}) {
                Require(!box.IntersectsWith(new Rectangle(921,1060,1110,468)),"tall composer");
                Require(!box.IntersectsWith(new Rectangle(725,1060,1110,468)),"centered composer");
                Require(!box.IntersectsWith(new Rectangle(0,0,389,1528)),"sidebar");
                Require(!box.IntersectsWith(new Rectangle(2544,0,16,1528)),"scrollbar");
                Require(low ? box.Top >= 764 : box.Bottom < 764,"reference vertical band");
            }
            Rectangle cutWork=new Rectangle(0,0,2560,1170);
            Require(Target.Layout(screen,cutWork,144,false,false,mode).Any!=low,"taskbar crossing");
            Rectangle partlyAbove = new Rectangle(0,-400,2560,1528);
            Require(Target.Layout(partlyAbove,screen,144,false,false,mode).Any==low,"upper monitor boundary");
            Margins lifted=Target.Layout(screen,screen,144,false,false,mode,HeightBand.Upper);
            Require(lifted.Right==sample.Right && lifted.Left==sample.Left,"manual upper override");
            Console.WriteLine("Scene {0}: L={1}, R={2}",mode,q.Left,q.Right);
        }
        int cases=0, dual=0, single=0, silent=0;
        foreach (int x in new int[]{-4200,0,2560})
        foreach (uint dpi in new uint[]{96,120,144,168,192,240,288})
        foreach (bool collapse in new bool[]{false,true})
        foreach (bool roomy in new bool[]{false,true})
        foreach (int width in new int[]{620,815,959,1060,1218,1270,1355,1600,1707,1960,2180,3100})
        foreach (int height in new int[]{352,540,980}) {
            double k = dpi/96.0;
            Rectangle m = new Rectangle(x,0,11000,3600);
            Rectangle r = new Rectangle(x+13,23,(int)Math.Round(width*k),(int)Math.Round(height*k));
            Margins p = Target.Arrange(Target.Layout(r,m,dpi,collapse,roomy),Sides.Both,true);
            if(!p.Left.IsEmpty && !p.Right.IsEmpty) {
                Require(p.Right.Height==p.Left.Height && p.Left.Top==p.Right.Top,"mismatched scale");
            }
            cases++;
            if (!p.Any) silent++; else if (p.Right.IsEmpty || p.Left.IsEmpty) single++; else dual++;
            Require(!p.Left.IntersectsWith(p.Right),"panels overlap");
            int side = collapse ? 0 : (int)Math.Ceiling(260*k), text = (int)Math.Ceiling((roomy?880:740)*k);
            int middle=r.Left+(r.Width-text)/2;
            int end=r.Left+(r.Width+side+text)/2;
            Rectangle reserve=Rectangle.FromLTRB(middle,r.Top,end,r.Bottom);
            foreach(Rectangle box in new[]{p.Left,p.Right}) {
                if (box.IsEmpty) continue;
                Require(m.Contains(box) && r.Contains(box),"escaped window");
                Require(box.Top>=r.Top+88*k && box.Bottom<=r.Top+.482*r.Height,"vertical bounds");
                Require(box.Left>=r.Left+side && box.Right<=r.Right-12*k,"controls");
                Require(!box.IntersectsWith(reserve),"text overlap");
            }
            foreach (Scene mode in new[]{ Scene.Pond, Scene.Mountains, Scene.Glories }) {
                HeightBand band = mode==Scene.Glories ? HeightBand.Lower : HeightBand.ByScene;
                Margins q = Target.Arrange(Target.Layout(r,m,dpi,collapse,roomy,mode,band),Sides.Both,true);
                if (!q.Left.IsEmpty && !q.Right.IsEmpty)
                    Require(q.Left.Top==q.Right.Top && q.Left.Bottom==q.Right.Bottom,"waterline mismatch");
                foreach (Rectangle box in new[]{q.Left,q.Right}) {
                    if(box.IsEmpty) continue;
                    Require(m.Contains(box) && r.Contains(box),"escaped work area");
                    Require(box.Top>=r.Top+r.Height/2 && box.Bottom<=r.Bottom-48*k,"lower safe band");
                    Require(box.Left>=r.Left+side && box.Right<=r.Right-12*k,"lower controls");
                    Require(box.Right<=middle-40*k || box.Left>=end+40*k,"composer gap");
                }
            }
        }
        Console.WriteLine("Layout {0} cases: two edges {1}, one {2}, hidden {3}. DPI 96..288.",cases,dual,single,silent);
        Require(dual>0 && single>0 && silent>0, "missing layout state");
    }

    [DllImport("user32.dll")] private static extern int GetGuiResources(IntPtr h, uint kind);
    [DllImport("user32.dll", EntryPoint = "GetWindowLongW")] private static extern int Style(IntPtr h, int property);
    [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr h, uint msg, IntPtr w, IntPtr l);
    private static int Gdi()
    {
        using (Process p = Process.GetCurrentProcess()) return GetGuiResources(p.Handle, 0);
    }

    private static void WindowTests()
    {
        using (Veil layer = new Veil()) {
            int style = Style(layer.Handle, -20);
            Require((style & Native.ExStyle) == Native.ExStyle, "missing click-through, no-activate or toolwindow");
            Require(SendMessage(layer.Handle, 0x84, IntPtr.Zero, IntPtr.Zero).ToInt64() == -1, "hit test");
            Require(SendMessage(layer.Handle, 0x21, IntPtr.Zero, IntPtr.Zero).ToInt64() == 3, "no activate");
            Require(!layer.Visible && !Native.IsWindowVisible(layer.Handle), "test window must start hidden");
            Require(!Target.Position(layer.Handle, false, false).Any, "hidden window geometry");
            Require(!new Target().Matches(layer.Handle), "overlay must not attach to itself");
            // Minimize only the hidden test window. Never activate or manipulate a user's app.
            Native.ShowWindow(layer.Handle, 7);
            Require(Native.IsIconic(layer.Handle), "test window is not minimized");
            Require(!Target.Position(layer.Handle, false, false).Any, "minimized target accepted");
            Native.ShowWindow(layer.Handle, 0);
            Rectangle offscreen = new Rectangle(-29000, -29000, 240, 192);
            // A deliberately non-matching HWND triggers the last focus guard; nothing is posted to the display.
            int before = Gdi();
            for (int i = 0; i < 18; ++i) {
                offscreen.Width = 240 + 5 * i; offscreen.Height = 192 + 4 * i;
                Require(!layer.Present(offscreen, (Scene)(i % Garden.Titles.Length), 72, i % 2 == 0, 2.0, 194, layer.Handle), "stale frame published");
                Require(!layer.Visible, "foreground guard");
                layer.Release();
            }
            int after = Gdi();
            Console.WriteLine("Layer: WS_EX=0x{0:X}, HTTRANSPARENT, MA_NOACTIVATE. GDI {1} -> {2}", style, before, after);
            Require(after - before <= 3, "GDI handles leaked");
        }
    }

    private static int[] LivePixels(Surface s, Garden art, double t, bool flip)
    {
        s.Wind.Render(art, t, flip, s.Bits);
        int[] dest = new int[s.W * s.H];
        Marshal.Copy(s.Bits, dest, 0, dest.Length);
        return dest;
    }


    private static void Raster()
    {
        Require(Garden.Titles.Length == Enum.GetValues(typeof(Scene)).Length,"preset count");
        foreach (Scene mode in Enum.GetValues(typeof(Scene))) {
            int highest=0, lowest=100000000, edge=0, minChange=100000000, states=0;
            foreach(bool dark in new[]{false,true})
            foreach(bool echo in new[]{false,true})
            using(Garden garden = new Garden(mode,dark?121:78,echo,dark,echo?1.27:1.0)) {
                foreach(int w in new int[]{165,290,476}) {
                    int h=w*Garden.Height/Garden.Width;
                    using (Surface s = new Surface(w,h)) {
                        int[] a=LivePixels(s,garden,2.43,echo);
                        int[] again=LivePixels(s,garden,2.43,echo);
                        Require(again.Length==w*h && a.Length==w*h, "dimensions");
                        int delta=0;
                        for(int j=0;j<a.Length;j++) if(a[j]!=again[j]) delta++;
                        Require(delta==0,"static output");
                        int[] other=LivePixels(s,garden,2.43,!echo);
                        delta=0;
                        for(int j=0;j<a.Length;j++) if(a[j]!=other[j]) delta++;
                        Require(delta > 100,"mirror unchanged");
                        int changed=0;
                        foreach(double t in new[]{0,1.39,3.48,5.08,7.12,9.24,26.33,45.82}) {
                            int[] b=LivePixels(s,garden,t,echo);
                            int count=0;
                            for (int i=0;i<b.Length;i++) {
                                int p=b[i], opacity=(int)((uint)p >> 24);
                                if((p&255)>opacity || ((p>>8)&255)>opacity || ((p>>16)&255)>opacity)
                                    throw new InvalidOperationException("PArgb " + mode);
                                if (opacity>4) ++count;
                                if(p!=a[i]) changed++;
                                if(i<w || i>=b.Length-w || i%w==0 || i%w==w-1) edge=Math.Max(edge,opacity);
                                highest=Math.Max(highest,opacity);
                            }
                            lowest=Math.Min(lowest,count);
                            Require(count>110 && count<b.Length*.93,"empty or solid field " + mode + " " + count);
                            states++;
                        }
                        minChange=Math.Min(changed,minChange);
                    }
                }
            }
            Console.WriteLine("{0,-10} {1} frames, min painted {2}, max alpha {3}, edge {4}, min change {5}",mode,states,lowest,highest,edge,minChange);
            Require(edge==0,"visible seam: "+mode);
            Require(minChange>20,"frozen mode");
            if(mode==Scene.Leaves) Require(highest<=65,"deep shadow exceeded limit");
        }
    }

    private static void Joint()
    {
        int nCrop=0;
        Require(Garden.Painters.Length==Garden.Titles.Length,"missing artist");
        Rectangle page=new Rectangle(0,0,2560,1528);
        Margins raw=Target.Layout(page,page,144,false,false);
        Margins primary=Target.Arrange(raw,Target.Composition(Scene.Leaves,Sides.ByScene),true);
        Require(primary.Left.IsEmpty && primary.Right==raw.Right,"one canopy");
        foreach(Scene scene in Enum.GetValues(typeof(Scene))) {
            bool two=scene==Scene.Mountains || scene==Scene.Glories || scene==Scene.Grove || scene==Scene.Pond;
            Sides side=Target.Composition(scene,Sides.ByScene);
            Margins pair=Target.Arrange(raw,side,true);
            Require(pair.Right==raw.Right && pair.Left.IsEmpty!=two,"composition "+scene);
            if(two) Require(pair.Left==new Rectangle(399,132,290,528),"same scale");
            Require(Target.Arrange(raw,side,false).Left.IsEmpty,"other host");
            foreach(Sides manual in new[]{Sides.Both,Sides.Left,Sides.Right}) {
                Margins m=Target.Arrange(raw,Target.Composition(scene,manual),true);
                Require((!m.Right.IsEmpty)==(manual!=Sides.Left) && (!m.Left.IsEmpty)==(manual!=Sides.Right),"manual placement");
            }
            foreach(bool dark in new[]{false,true})
            using(Garden art=new Garden(scene,dark?97:64,true,dark,1.27))
            foreach(int width in new[]{158,290,378}) {
                using(Surface panel=new Surface(width,528)) {
                    foreach(double t in new[]{0,2.4,8.33,16.11,20.0,25.68,43.67,61.2,76.41,93.24}) {
                        int[] pixels=LivePixels(panel,art,t,true);
                        int w=panel.W,h=panel.H, occupancy=0;
                        for(int p=0;p<pixels.Length;p++) {
                            int v=pixels[p];
                            if(v==0) continue;
                            if(p<w || p>=w*(h-1) || p%w==0 || p%w==w-1)
                                throw new InvalidOperationException("Cropped edge "+scene+" at "+width+" x "+h+" t="+t+" pixel="+p);
                            int a=(int)((uint)v>>24);
                            if((v&255)>a || (v>>8&255)>a || (v>>16&255)>a)
                                throw new InvalidOperationException("Cropped PArgb "+scene);
                            if(a>3) occupancy++;
                        }
                        Require(occupancy>50,"invisible pair "+scene);
                        nCrop++;
                    }
                }
            }
        }
        Console.WriteLine("Cropped pairs: {0} frames, 158..378 x 528. All edges transparent.",nCrop);
    }

    private static void Bench()
    {
        const int frames=125;
        foreach (Scene mode in Enum.GetValues(typeof(Scene))) {
            using (Surface right=new Surface(476,528))
            using (Surface left=new Surface(290,528))
            using (Garden g=new Garden(mode,72))
            using (Garden l=new Garden(mode,72,true)) {
                double[] times=new double[frames];
                for (int i=-8;i<frames;i++) {
                    long start=Stopwatch.GetTimestamp();
                    right.Wind.Render(g,10+i*.05,false,right.Bits);
                    left.Wind.Render(l,10+i*.05,true,left.Bits);
                    if(i>=0) times[i]=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;
                }
                Array.Sort(times);
                Console.WriteLine("Paired {0,-10} n={1} median {2:F3} ms p95 {3:F3} ms max {4:F3} ms",mode,frames,times[frames/2],times[118],times[124]);
                Require(times[118]<42, "paired raster p95 missed budget " + mode);
            }
        }
    }

    [STAThread]
    public static int Main()
    {
        try {
            Native.SetThreadDpiAwarenessContext(new IntPtr(-4));
            foreach (string[] labels in new[]{ Garden.Titles, Garden.Painters, new[]{"高度随景","靠上","靠下","收起","展开","留白位置"} })
                foreach (string label in labels)
                    Require(MenuText.Translate(label,true)!=label && MenuText.Translate(label,false)==label,"localization "+label);
            using (System.Windows.Forms.ContextMenuStrip popup=new System.Windows.Forms.ContextMenuStrip()) {
                System.Windows.Forms.ToolStripMenuItem group=new System.Windows.Forms.ToolStripMenuItem("留白位置");
                var low=new System.Windows.Forms.ToolStripMenuItem("靠下") { Checked=true };
                group.DropDownItems.Add(low); popup.Items.Add(group);
                MenuText.Apply(popup.Items,true);
                Require(group.Text=="Placement" && low.Text=="Lower margins" && low.Checked,"English menu");
                MenuText.Apply(popup.Items,false);
                Require(group.Text=="留白位置" && low.Text=="靠下" && low.Checked,"Chinese menu");
            }
            Behavior(); Raster(); Joint(); WindowTests(); Bench();
            Console.WriteLine("PASS {0} checks",n); return 0;
        } catch(Exception ex) {
            Console.Error.WriteLine(ex); return 1;
        }
    }
}
