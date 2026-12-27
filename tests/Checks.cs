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
        Require(Native.HideForContrast(false,0) && Native.HideForContrast(true,1)
            && !Native.HideForContrast(true,0), "unknown or active high contrast hides the overlay");
        DateTime day = new DateTime(2026, 12, 1, 23, 59, 59);
        int slot = ShadeApp.SunbeamSlot(-1, false, day);
        Require(slot == 143, "first still frame uses local time");
        Require(ShadeApp.SunbeamSlot(slot, false, day.AddSeconds(1)) == slot, "still sunbeam at midnight");
        Require(ShadeApp.SunbeamSlot(slot, true, day.AddSeconds(1)) == 0, "resume sunbeam after midnight");
        using (Surface layer = new Surface(108,120)) { layer.Dispose(); }
        Require(Target.Accept("ChatGPT", false, false) && Target.Accept("CODEX", false, false), "target app");
        Require(!Target.Accept("chrome", true, true) && !Target.Accept("Code", true, true), "unrelated app");
        Require(!Target.Accept("WorkBuddy", false, true) && !Target.Accept("Claude", true, false), "opt in");
        Require(Target.Accept("WorkBuddy", true, false) && Target.Accept("Claude", false, true), "optional apps");
        double value = 1;
        int queries = 0;
        uint idle = 0;
        Func<uint> readIdle = delegate { queries++; return idle; };
        Require(Target.Opacity(255, false, readIdle, 1, .1, out value) == 255, "no automatic dimming");
        Require(queries == 0, "no input timestamp query when dimming is off");
        for (int j = 0; j < 100; ++j) Target.Opacity(202, true, readIdle, value, .05, out value);
        Require(queries == 100, "one input query per active step");
        Require(value >= .869 && value < .872, "gentle input fade");
        for (int j = 0; j < 160; ++j) {
            idle = (uint)(j * 50);
            Target.Opacity(202, true, readIdle, value, .05, out value);
        }
        Require(value > .99 && value <= 1, "fade back");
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
            if (!roomy) {
                Margins canopy=Target.Layout(r,m,dpi,collapse,false,Scene.Leaves,HeightBand.ByScene,true);
                Rectangle shade=canopy.Right;
                Require(canopy.Left.IsEmpty,"duplicate canopy");
                if (!shade.IsEmpty) {
                    Require(m.Contains(shade) && r.Contains(shade) && shade.Width<=2100 && shade.Height<=850,"canopy bounds");
                    Require(shade.Left>=r.Left+side && shade.Right<=r.Right-12*k,"canopy controls");
                    Require(shade.Top>=r.Top+88*k && shade.Bottom<=r.Bottom-250*k && shade.Bottom<=r.Top+.62*r.Height,"canopy vertical bounds");
                    Require(shade.X+canopy.ReadingEnd>=Math.Min(shade.Right,end),"deep shadow in reading column");
                }
            }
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
                Require(!layer.Present(offscreen,Scene.Leaves,72,false,2.0,202,layer.Handle,false,false,1,true,184),"stale canopy published");
                Require(!layer.Present(offscreen,Scene.Leaves,72,false,2.0,202,layer.Handle),"canopy to corner");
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

    private static double Linear(double channel)
    {
        double c=channel/255;
        return c<=.04045 ? c/12.92 : Math.Pow((c+.055)/1.055,2.4);
    }

    // The sample uses solid ink, link and diagram colors. Test independent extremes:
    // the paper can be shadowed while a nearby letter or line remains unshadowed.
    private static double Luminance(Color c,int pixel,double strength)
    {
        double keep=1-strength*((uint)pixel>>24)/255;
        return .2126*Linear(keep*c.R+strength*((pixel>>16)&255))+
               .7152*Linear(keep*c.G+strength*((pixel>>8)&255))+
               .0722*Linear(keep*c.B+strength*(pixel&255));
    }

    private static void ReadingContrast()
    {
        const int w=545,h=293;
        int[] pixels=new int[w*h], previous=new int[w*h];
        Color[] inks={Color.FromArgb(65,71,68),Color.FromArgb(61,91,68),Color.FromArgb(80,84,75)};
        double dimmest=1;
        double[] lightest=new double[inks.Length];
        bool[] seen=new bool[15];
        using(Surface sheet=new Surface(w,h,true,w)) {
            for(int f=0;f<72;f++) {
                double t=f/18.0;
                sheet.Shade.Render(t,false,1,sheet.Bits);
                Marshal.Copy(sheet.Bits,pixels,0,pixels.Length);
                for(int i=0;i<pixels.Length;i++) {
                    int p=pixels[i],a=(int)((uint)p>>24);
                    if(a>14) throw new InvalidOperationException("Reading cap exceeded");
                    if(seen[a]) continue;
                    seen[a]=true;
                    dimmest=Math.Min(dimmest,Luminance(Color.FromArgb(243,235,214),p,1));
                    for(int j=0;j<inks.Length;j++) lightest[j]=Math.Max(lightest[j],Luminance(inks[j],p,1));
                }
            }
            sheet.Shade.Render(71/18.0,true,1,sheet.Bits);
            Marshal.Copy(sheet.Bits,previous,0,previous.Length);
            bool tint=false;
            for(int i=0;i<pixels.Length;i++) {
                if((pixels[i]>>24)!=(previous[i]>>24)) throw new InvalidOperationException("Night mask shifted");
                if((pixels[i]&255)<(previous[i]&255)) tint=true;
            }
            Require(tint,"night tint");
            sheet.Shade.Render(71/18.0,false,1,sheet.Bits);
            Marshal.Copy(sheet.Bits,previous,0,previous.Length);
            for(int i=0;i<pixels.Length;i++)
                if(pixels[i]!=previous[i]) throw new InvalidOperationException("Still frame changed");
        }
        foreach(bool used in seen) Require(used,"unexercised alpha level");
        for(int j=0;j<inks.Length;j++) {
            double ratio=(dimmest+.05)/(lightest[j]+.05);
            Console.WriteLine("Paper contrast {0}: {1:F2}:1",new[]{"type","link","figure"}[j],ratio);
            Require(ratio>=4.5,"synthetic paper contrast");
        }
    }

    private static void WideShade()
    {
        Rectangle page=new Rectangle(0,0,2560,1528);
        Margins wide=Target.Layout(page,page,144,false,false,Scene.Leaves,HeightBand.ByScene,true);
        Rectangle box=wide.Right;
        Require(wide.Left.IsEmpty && box.Width>=1700 && box.Height>=700,"single wide canopy");
        Require(box.X>=390 && box.Y>=120 && box.Right<=2544 && box.Bottom<=960,"wide canopy controls");
        Require(box.Left<=925 && box.Right>2028,"canopy spans reading column");
        foreach (Scene mode in Enum.GetValues(typeof(Scene)))
        foreach (HeightBand band in new[]{HeightBand.ByScene,HeightBand.Lower})
        foreach (bool roomy in new[]{false,true}) {
            if(mode==Scene.Leaves && band==HeightBand.ByScene && !roomy) continue;
            Margins old=Target.Layout(page,page,144,false,roomy,mode,band);
            Margins actual=Target.Layout(page,page,144,false,roomy,mode,band,true);
            Require(actual.Left==old.Left && actual.Right==old.Right,"preserve margins " + mode);
        }

        // Natural strength on simulated paper. Pixels are already premultiplied.
        const double paper=(.2126*243+.7152*235+.0722*214)/255;
        const int frames=20;
        int[] pixels=new int[box.Width*box.Height];
        float[] previous=new float[pixels.Length];
        int[] samples=new int[2], covered=new int[2], moved=new int[2], alpha=new int[2];
        double[] peak=new double[2];
        Stopwatch timer=new Stopwatch();
        using(Surface s=new Surface(box.Width,box.Height,true,wide.ReadingEnd)) {
            for(int frame=0;frame<frames;frame++) {
                timer.Start();
                s.Shade.Render(frame*.75,false,1,s.Bits);
                timer.Stop();
                Marshal.Copy(s.Bits,pixels,0,pixels.Length);
                for(int y=0,i=0;y<s.H;y++)
                for(int x=0;x<s.W;x++,i++) {
                    int p=pixels[i], a=(int)((uint)p>>24), r=(p>>16)&255, g=(p>>8)&255, b=p&255;
                    if(r>a || g>a || b>a) throw new InvalidOperationException("Wide shade PArgb");
                    if(a!=0 && (x==0 || x==s.W-1 || y==0 || y==s.H-1))
                        throw new InvalidOperationException("Wide shade seam");
                    int k=box.X+x>=925 && box.X+x<=2028 ? 0 : 1;
                    double d=(202.0/255)*(paper*a-.2126*r-.7152*g-.0722*b);
                    samples[k]++;
                    alpha[k]=Math.Max(alpha[k],a);
                    peak[k]=Math.Max(peak[k],Math.Abs(d));
                    if(Math.Abs(d)>2) covered[k]++;
                    if(frame>0 && Math.Abs(d-previous[i])>1) moved[k]++;
                    previous[i]=(float)d;
                }
            }
        }
        // Compare the number of affected paper pixels, not the size of the window.
        Rectangle corner=Target.Layout(page,page,144,false,false).Right;
        int former=0;
        double cornerPeak=0;
        using(Surface panel=new Surface(corner.Width,corner.Height))
        using(Garden art=new Garden(Scene.Leaves,72)) {
            for(int frame=0;frame<frames;frame++) {
                panel.Wind.Render(art,frame*.75,false,panel.Bits);
                Marshal.Copy(panel.Bits,pixels,0,panel.W*panel.H);
                for(int i=0;i<panel.W*panel.H;i++) {
                    int p=pixels[i], a=(int)((uint)p>>24), r=(p>>16)&255, g=(p>>8)&255, b=p&255;
                    double d=(202.0/255)*(paper*a-.2126*r-.7152*g-.0722*b);
                    if(Math.Abs(d)>2) former++;
                    cornerPeak=Math.Max(cornerPeak,Math.Abs(d));
                }
            }
        }
        int total=covered[0]+covered[1];
        Console.WriteLine("Affected pixels per frame |D|>2: corner {0:F0} (peak {1:F2}), canopy {2:F0}, ratio {3:F2}",
            former/(double)frames,cornerPeak,total/(double)frames,total/(double)former);
        Require(former>0 && total>former && peak[0]<cornerPeak && peak[1]<cornerPeak,"fainter and wider");
        Console.WriteLine("Wide shade {0}, {1} renders at 0.75 s intervals, mean {2:F2} ms",box,frames,timer.Elapsed.TotalMilliseconds/frames);
        for(int k=0;k<2;k++) {
            Console.WriteLine("  {0}: max alpha {1}, peak |D| {2:F2}, |D|>2 {3:F2}%, change>1 {4:F2}%",
                k==0?"text":"sides",alpha[k],peak[k],100.0*covered[k]/samples[k],
                100.0*moved[k]/(samples[k]-samples[k]/frames));
            Require(alpha[k]<=(k==0?14:24),"wide shade opacity");
            Require(covered[k]>0 && moved[k]>0,"visible moving shade");
        }
    }

    private static void ShadeTransitions()
    {
        const double dt=1.0/16;
        int queries=0;
        uint idle=0;
        Func<uint> readIdle=delegate { queries++; return idle; };
        var light=new ShadeFade();
        var fine=new ShadeFade();
        byte first=0;
        for(int i=0;i<80;i++) {
            double before=light.Value;
            byte level=light.Advance(255,false,readIdle,dt);
            if(i==0) {
                first=level;
                Require(first<32 && light.Value<.125,"abrupt canopy entrance");
            }
            fine.Advance(255,false,readIdle,dt/2);
            fine.Advance(255,false,readIdle,dt/2);
            Require(light.Value>=before && light.Value<=1,"entrance overshoot");
            Require(Math.Abs(fine.Value-light.Value)<.005,"frame-rate dependent fade");
            Require(Math.Abs(level-255*light.Value)<=1,"incorrect canopy opacity");
        }
        Require(queries==0 && light.Value>.99,"entrance or disabled input query");
        light.Reset(1);
        light.Advance(202,true,readIdle,dt);
        Require(light.Value>.97 && light.Value<=1,"input dimming jumps");
        for(int i=1;i<80;i++) light.Advance(202,true,readIdle,dt);
        double dim=light.Value;
        Require(queries>0 && Math.Abs(dim-.87)<.015,"typing brightness");
        idle=6000;
        light.Advance(202,true,readIdle,dt);
        Require(Math.Abs(light.Value-dim)<.03,"abrupt idle recovery");
        for(int i=1;i<12;i++) light.Advance(202,true,readIdle,dt);
        double rising=light.Value;
        Require(rising>dim && rising<1,"missing gradual recovery");
        idle=0;
        light.Advance(202,true,readIdle,dt);
        Require(Math.Abs(light.Value-rising)<.03,"abrupt reversal");
        for(int i=1;i<48;i++) light.Advance(202,true,readIdle,dt);
        Require(light.Value<rising && Math.Abs(light.Value-.87)<.02,"failed to reverse");
        int prior=queries;
        byte hidden=light.Advance(202,true,readIdle,dt,true);
        Require(hidden>120 && hidden<190,"abrupt canopy exit");
        for(int i=1;i<32;i++) hidden=light.Advance(202,true,readIdle,dt,true);
        Require(queries==prior && light.Value<.05 && hidden<=10,"exit fade or hidden input query");
        light.Reset(1);
        light.Advance(202,true,readIdle,dt,true);
        light.Reset();
        Require(light.Value==0 && light.Advance(255,false,readIdle,dt)==first,"reset retained fade state");
        Console.WriteLine("Canopy fade: first {0}/255, typing {1:F4}, recovery {2:F4}, hidden at 2s {3}/202",first,dim,rising,hidden);
    }

    private static void ShadeMotion()
    {
        const int w=800,h=344,steps=12*16;
        int[] frame=new int[w*h], prior=new int[w*h];
        int peak=0, mixed=0;
        double total=0, previous=0, peakMeanChange=0;
        using(Surface s=new Surface(w,h,true,w)) {
            for(int f=0;f<=steps;f++) {
                s.Shade.Render(f/16.0,false,1,s.Bits);
                Marshal.Copy(s.Bits,frame,0,frame.Length);
                int sum=0, rise=0, fall=0;
                for(int i=0;i<frame.Length;i++) {
                    int a=(int)((uint)frame[i]>>24);
                    sum+=a;
                    if(f==0) continue;
                    int d=a-(int)((uint)prior[i]>>24);
                    if(d>0) rise++;
                    if(d<0) fall++;
                    peak=Math.Max(peak,Math.Abs(d));
                }
                double mean=sum/(double)frame.Length;
                total+=mean;
                if(f>0) peakMeanChange=Math.Max(peakMeanChange,Math.Abs(mean-previous));
                if(rise>32 && fall>32) mixed++;
                previous=mean;
                int[] tmp=prior; prior=frame; frame=tmp;
            }
            // Rebuild the wind keys before asking for the same instant again.
            s.Shade.Render(0,false,1,s.Bits);
            s.Shade.Render(12,false,1,s.Bits);
            Marshal.Copy(s.Bits,frame,0,frame.Length);
            for(int i=0;i<frame.Length;i++)
                if(frame[i]!=prior[i]) throw new InvalidOperationException("Replayed wind phase changed");
            s.Shade.Render(0,false,0,s.Bits);
            Marshal.Copy(s.Bits,prior,0,prior.Length);
            Require(Array.Exists(prior,delegate(int p) { return p!=0; }),"empty static canopy");
            s.Shade.Render(8.375,false,0,s.Bits);
            Marshal.Copy(s.Bits,frame,0,frame.Length);
            for(int i=0;i<frame.Length;i++)
                if(frame[i]!=prior[i]) throw new InvalidOperationException("Motion with zero sway");

            // Fixed wind and an exposure ramp isolate global fading from local movement.
            int previousSum=-1;
            for(int level=0;level<=255;level+=5) {
                s.Shade.Render(0,false,0,s.Bits,exposure:(byte)level);
                Marshal.Copy(s.Bits,frame,0,frame.Length);
                int sum=0;
                for(int i=0;i<frame.Length;i++) {
                    if((level==0 && frame[i]!=0) || (level==255 && frame[i]!=prior[i]))
                        throw new InvalidOperationException("Fade endpoints");
                    sum+=(int)((uint)frame[i]>>24);
                }
                Require(sum>=previousSum,"nonmonotonic exposure ramp");
                previousSum=sum;
            }
        }
        Console.WriteLine("Canopy 12s at 16 fps: mean alpha {0:F4}, peak step {1}, peak mean step {2:F5}, both directions {3}/{4}",
            total/(steps+1),peak,peakMeanChange,mixed,steps);
        Require(peak<=5 && peakMeanChange<.1,"canopy flash");
        Require(mixed>steps/2,"missing simultaneous local brightening and darkening");
    }

    private static void SkyChecks()
    {
        Sky neutral=default(Sky), dawn=new Sky(37,6), noon=new Sky(37,12), dusk=new Sky(37,18);
        Sky midnight=new Sky(37,0), tomorrow=new Sky(37,24), other=new Sky(184,12);
        Require(neutral.Stretch==1 && neutral.Shear==0,"neutral projection");
        Require(Math.Abs(noon.Stretch-.90)<1e-6 && Math.Abs(noon.Shear)<1e-6,"noon projection");
        Require(Math.Abs(dawn.Stretch-1.116)<1e-6 && Math.Abs(dusk.Stretch-1.116)<1e-6 &&
                dawn.Shear*dusk.Shear<0,"morning and evening projections");
        Require(Math.Abs(midnight.Stretch-tomorrow.Stretch)<1e-8 &&
                Math.Abs(midnight.Shear-tomorrow.Shear)<1e-8,"midnight discontinuity");

        const int samples=24*3600*8;
        int calm=0, gusts=0, different=0;
        double previous=noon.Gust(0), peakStep=0, peakJoin=0, bestGap=0, sampleTime=0;
        for(int i=0;i<samples;i++) {
            double t=i/8.0, wind=noon.Gust(t);
            if(!(wind>=0 && wind<=1)) throw new InvalidOperationException("Gust outside unit interval");
            if(wind<.08) calm++;
            if(wind>.6) gusts++;
            peakStep=Math.Max(peakStep,Math.Abs(wind-previous));
            previous=wind;
            if(i>0 && i%(12*8)==0)
                peakJoin=Math.Max(peakJoin,Math.Abs(noon.Gust(t-.0001)-noon.Gust(t+.0001)));
            if(i%8!=0) continue;
            double gap=Math.Abs(wind-other.Gust(t));
            if(gap>.05) different++;
            if(gap>bestGap) { bestGap=gap; sampleTime=t; }
        }
        Console.WriteLine("Wind 24h at 8 Hz: calm {0:F2}%, gust {1:F2}%, max step {2:F5}, max join {3:F6}",
            100.0*calm/samples,100.0*gusts/samples,peakStep,peakJoin);
        Require(calm>samples*.01 && gusts>samples*.01,"missing lulls or gusts");
        Require(peakStep<.15 && peakJoin<.001,"discontinuous gust");
        Require(different>3600,"wind seed ignored");
        foreach(double t in new[]{1e9,12.125,sampleTime,0,86400.5}) {
            Require(noon.Gust(t)==new Sky(37,12).Gust(t),"wind depends on call order");
            Require(neutral.Gust(t)==new Sky(0,12).Gust(t),"default wind seed");
        }

        // Approximate the steady, normal-speed canopy timer without rendering a day.
        const int day=86400000;
        int wakes=0, uniform=(day+54)/55;
        for(int ms=0;ms<day;ms+=noon.Quiet(ms*.001) ? 145 : 55) wakes++;
        Console.WriteLine("Wind timer model: {0} vs {1}, {2:F2}% fewer",wakes,uniform,100.0*(uniform-wakes)/uniform);
        Require(wakes<uniform*.85,"missing quiet redraw savings");

        // Incomplete four-pixel cells on both axes, including the clear right rim.
        const int w=803,h=347;
        using(Surface s=new Surface(w,h,true,w)) {
            Random rng=new Random(37);
            for(int site=0;site<4;site++) {
                BirdVisit plan=new BirdVisit(site,rng);
                double rest=(plan.Land+plan.Leave)*.5;
                s.Shade.Render(3.75,false,0,s.Bits,rest,plan);
                PointF branch=s.Shade.Perch;
                Require(branch.Y>0 && branch.Y<h,"neutral perch");
                foreach(Sky sky in new[]{dawn,noon,dusk}) {
                    s.Shade.Render(3.75,false,0,s.Bits,rest,plan,sky:sky);
                    PointF contact=s.Shade.Perch;
                    Require(contact.X>0 && contact.X<w && contact.Y<h &&
                            Math.Abs(contact.Y/branch.Y-sky.Stretch)<.001,"perch projection");
                }
            }
            int[] replay=new int[w*h], frame=new int[w*h];
            // The envelope must reach the pixels, even with 8-bit quantization.
            double[] movement=new double[2];
            Sky afternoon=new Sky(0,15);
            for(int span=0;span<2;span++) {
                long delta=0;
                for(int i=0;i<=24;i++) {
                    double t=(span==0 ? 19 : 3)+i/8.0;
                    s.Shade.Render(t,false,1,s.Bits,sky:afternoon);
                    Marshal.Copy(s.Bits,frame,0,frame.Length);
                    if(i>0) for(int p=0;p<frame.Length;p++)
                        delta+=Math.Abs((frame[p]>>24)-(replay[p]>>24));
                    int[] tmp=frame; frame=replay; replay=tmp;
                }
                movement[span]=delta/(24.0*w*h);
            }
            Console.WriteLine("Wind pixel step at 8 Hz: calm {0:F5}, gust {1:F5}",movement[0],movement[1]);
            Require(movement[1]>2*movement[0],"gust indistinguishable from lull");
            bool changed=false;
            foreach(double t in new[]{sampleTime,12.125,47.75,93.25,130.5}) {
                s.Shade.Render(t,false,1,s.Bits,sky:noon);
                Marshal.Copy(s.Bits,replay,0,replay.Length);
                s.Shade.Render(t,false,1,s.Bits,sky:other);
                Marshal.Copy(s.Bits,frame,0,frame.Length);
                for(int i=0;i<frame.Length;i++) if(frame[i]!=replay[i]) { changed=true; break; }
                if(changed) break;
            }
            Require(changed,"stale wind keys after seed change");
            s.Shade.Render(1e9,false,1,s.Bits,sky:noon);
            Marshal.Copy(s.Bits,replay,0,replay.Length);
            Require(Array.Exists(replay,delegate(int p) { return p!=0; }),"empty long-time projection");
            s.Shade.Render(7.375,false,1,s.Bits,sky:other);
            foreach(Sky sky in new[]{dusk,dawn,noon}) {
                s.Shade.Render(1e9,false,1,s.Bits,sky:sky);
                Marshal.Copy(s.Bits,frame,0,frame.Length);
                for(int i=0;i<frame.Length;i++) {
                    if(((uint)frame[i]>>24)>14) throw new InvalidOperationException("Projected shade opacity");
                    if((i%w>=w-w%4 || i>=w*(h-1)) && frame[i]!=0)
                        throw new InvalidOperationException("Projected shade partial cell");
                }
            }
            for(int i=0;i<frame.Length;i++)
                if(frame[i]!=replay[i]) throw new InvalidOperationException("Long-time sky replay changed");
        }
    }

    private static void ContactChecks()
    {
        // Inspect the torso as well as the trajectory. The feet can be stationary
        // on a branch while the torso is still absorbing momentum or pushing off.
        PointF touch=Sparrow.Balance(0,1), flex=Sparrow.Balance(.095,1);
        PointF rest=Sparrow.Balance(.7,1), set=Sparrow.Balance(1,.09);
        PointF push=Sparrow.Balance(1,.036), release=Sparrow.Balance(1,0);
        Require(touch.X>0 && touch.Y<0 && flex.X<touch.X && flex.Y>0,"body must travel past contact");
        Require(rest==PointF.Empty && Sparrow.Balance(.32,1).Y<flex.Y,"landing must settle");
        Require(set.Y>rest.Y && push.X<set.X && release.X<push.X && release.Y<rest.Y,"load and extend legs");
        Require(push.X-release.X>2*(set.X-push.X),"leg extension must accelerate");
        Require(Math.Abs(Sparrow.Balance(-.0001,1).X-touch.X)<.01 &&
                Math.Abs(Sparrow.Balance(1,-.0001).Y-release.Y)<.01,"pose discontinuity");
        PointF start=new PointF(1658,355), end=new PointF(1215,330);
        BirdVisit example=new BirdVisit(3,new Random(8),0);
        double launch=example.Leave;
        PointF p0=Sparrow.Position(example,launch,start,1928,815,end);
        PointF p1=Sparrow.Position(example,launch+.10,start,1928,815,end);
        PointF p4=Sparrow.Position(example,launch+.40,start,1928,815,end);
        PointF p5=Sparrow.Position(example,launch+.50,start,1928,815,end);
        Require(p0==end && p0.X-p1.X>1.15*(p4.X-p5.X),"push off the second branch");
        Console.WriteLine("Contact: first 100 ms {0:F1}px, 400..500 ms {1:F1}px, ratio {2:F2}",
            p0.X-p1.X,p4.X-p5.X,(p0.X-p1.X)/(p4.X-p5.X));
    }

    private static void VisitorChecks()
    {
        ContactChecks();
        const double dt=1.0/16;
        VisitClock clock=new VisitClock(7);
        for(int i=0;i<60/dt;i++) {
            if(clock.Advance(dt,false,true)!=-1 || clock.Advance(dt,true,false)!=-1)
                throw new InvalidOperationException("Visit started while paused or disabled");
        }
        int[] counts=new int[5];
        int lastSite=-2, lastBranch=-1, quiet=0, moves=0;
        int[] gestures=new int[(int)BirdVisit.Action.Still];
        double minStay=double.MaxValue, maxStay=0;
        for(int j=0;j<96;j++) {
            double gap=0, visit=-1;
            while(visit<0 && gap<421) { gap+=dt; visit=clock.Advance(dt,true,true); }
            Require(visit>=0 && (j==0 ? gap>=20 && gap<=45 : gap>=180 && gap<=420),"automatic visit interval");
            BirdVisit plan=clock.Current;
            Require(plan.Site>=-1 && plan.Site<=3 && plan.Site!=lastSite,"automatic route repeated");
            counts[plan.Site+1]++;
            lastSite=plan.Site;
            Require(plan.Duration>0 && plan.Duration<60,"finite visit");
            if(plan.Site>=0) {
                Require(plan.Site!=lastBranch,"perch repeated across a flyby");
                lastBranch=plan.NextSite<0?plan.Site:plan.NextSite;
                double end=plan.Land;
                foreach(BirdVisit.Gesture g in plan.Gestures) {
                    if(g.Length==0) break;
                    Require(g.Start>end && g.Start+g.Length<plan.Leave,"gesture outside rest");
                    end=g.Start+g.Length;
                    gestures[(int)g.Kind]++;
                    moves++;
                }
                if(plan.NextSite<0) {
                    if(end==plan.Land) quiet++;
                    Require(!plan.InFlight((plan.Land+plan.Leave)*.5),"rest consumes flight frames");
                } else {
                    Require(!plan.InFlight((plan.Land+plan.HopStart)*.5) &&
                            !plan.InFlight((plan.HopEnd+plan.Leave)*.5),"rest around hop consumes flight frames");
                }
                double stay=plan.Leave-plan.Land;
                Require(plan.Land>0 && plan.Leave<plan.Duration && stay>=1.2-1e-8 && stay<=8.6+1e-8,"time on branch");
                minStay=Math.Min(minStay,stay); maxStay=Math.Max(maxStay,stay);
            }
            Require(clock.Advance(60,false,true)==-1,"pause active visit");
            double elapsed=0;
            while(visit>=0 && elapsed<60) { elapsed+=dt; visit=clock.Advance(dt,true,true); }
            Require(visit==-1 && Math.Abs(elapsed-plan.Duration)<=dt,"automatic departure after resume");
        }
        foreach(int count in counts) Require(count>0,"missing automatic route");
        foreach(int count in gestures) Require(count>0,"missing gesture");
        Require(quiet>0,"no quiet visits");
        Console.WriteLine("Visitor gestures: {0} quiet stays, {1} gestures, peer/listen/glance/ruffle/flick {2}",
            quiet,moves,String.Join("/",gestures));
        Require(maxStay-minStay>.1,"fixed dwell time");
        Console.WriteLine("Automatic visits: flyby {0}, perches {1}/{2}/{3}/{4}, stay {5:F2}..{6:F2}s",
            counts[0],counts[1],counts[2],counts[3],counts[4],minStay,maxStay);
        clock.Invite();
        Require(clock.Current.Site!=lastSite && (clock.Current.Site<0 || clock.Current.Site!=lastBranch),"invitation repeated automatic route");
        lastSite=clock.Current.Site;
        if(lastSite>=0) lastBranch=clock.Current.NextSite<0?lastSite:clock.Current.NextSite;
        Require(clock.Advance(dt,false,false)==-1,"wait for room to land");
        clock.Cancel();
        Require(clock.Advance(dt,true,false)==-1,"cancel pending invitation");
        clock.Invite();
        Require(clock.Current.Site!=lastSite && (clock.Current.Site<0 || clock.Current.Site!=lastBranch),"repeated pending route");
        lastSite=clock.Current.Site;
        if(lastSite>=0) lastBranch=clock.Current.NextSite<0?lastSite:clock.Current.NextSite;
        clock.Advance(dt,true,false);
        clock.Cancel();
        Require(clock.Advance(dt,true,false)==-1,"cancel active visit");
        for(int i=0;i<24;i++) {
            clock.Invite();
            BirdVisit plan=clock.Current;
            Require(plan.Site!=lastSite && (plan.Site<0 || plan.Site!=lastBranch),"manual route repeated");
            lastSite=plan.Site;
            if(lastSite>=0) lastBranch=plan.NextSite<0?lastSite:plan.NextSite;
            clock.Advance(dt,false,false);
            double visit=clock.Advance(dt,true,false);
            Require(visit>=0 && visit<=dt,"invitation independent of automatic visits");
            for(int j=0;j<60/dt && visit>=0;j++) visit=clock.Advance(dt,true,false);
            Require(visit==-1,"manual visit ends");
        }

        const int trials=2500;
        VisitClock invitations=new VisitClock(183);
        int hops=0, lastHop=-4;
        lastSite=-2; lastBranch=-1;
        for(int i=0;i<trials;i++) {
            invitations.Invite();
            BirdVisit plan=invitations.Current;
            Require(plan.Site!=lastSite && (plan.Site<0 || plan.Site!=lastBranch),"reused a recent branch");
            lastSite=plan.Site;
            if(plan.Site>=0) lastBranch=plan.NextSite<0?plan.Site:plan.NextSite;
            if(plan.NextSite<0) continue;
            Require(i-lastHop>=4,"fewer than three visits between hops");
            Require((plan.Site==3 && plan.NextSite==0) || (plan.Site==0 && plan.NextSite==1),"invalid hop route");
            Require(plan.HopStart-plan.Land>=.95-1e-8 && plan.HopEnd>plan.HopStart &&
                    plan.Leave-plan.HopEnd>=.95-1e-8 && plan.Leave-plan.Land<=8.6+1e-8,"hop timing");
            Require(plan.Gestures.Length==0 && plan.InFlight((plan.HopStart+plan.HopEnd)*.5),"hop animation");
            lastHop=i;
            hops++;
        }
        Require(hops>=trials*.01 && hops<=trials*.10,"hop frequency");
        Console.WriteLine("Manual hops: {0}/{1} ({2:F2}%)",hops,trials,hops*100.0/trials);

        Require(!Sparrow.Fits(519,360) && !Sparrow.Fits(720,239) && Sparrow.Fits(520,240),"visitor size threshold");
        foreach(Rectangle page in new[]{new Rectangle(0,0,1240,690),new Rectangle(0,0,1770,924),new Rectangle(0,0,823,554)})
        foreach(bool dark in new[]{false,true}) {
            bool small=page.Width<1000;
            uint dpi=page.Width==1770?144u:96u;
            Margins wide=Target.Layout(page,page,dpi,false,false,Scene.Leaves,HeightBand.ByScene,true);
            int w=wide.Right.Width,h=wide.Right.Height;
            Require(w>0 && h>0,"visitor test canvas");
            Require(Sparrow.Fits(w,h)!=small,"canopy too small for a silhouette");
            int[] plain=new int[w*h], pixels=new int[w*h];
            PointF[] anchors=new PointF[4];
            Random rng=new Random(37);
            using(Surface s=new Surface(w,h,true,wide.ReadingEnd)) {
                int maxGain=0, maxArea=0;
                const double reference=7.43;
                for(int site=-1;site<4;site++) {
                    BirdVisit plan=new BirdVisit(site,rng);
                    bool direct=site<0;
                    double start=direct?0:plan.Leave, span=plan.Duration-start;
                    double middle=direct?span*.5:(plan.Land+plan.Leave)*.5;
                    s.Shade.Render(reference,dark,1,s.Bits,middle,plan);
                    PointF feet=s.Shade.Perch;
                    if(!direct && !small) {
                        Require(feet.X>0 && feet.X<w && feet.Y>0 && feet.Y<h,"branch on canvas");
                        for(int k=0;k<site;k++)
                            Require(Math.Abs(anchors[k].X-feet.X)+Math.Abs(anchors[k].Y-feet.Y)>1,"duplicate perch");
                        anchors[site]=feet;
                        PointF landed=Sparrow.Position(plan,middle,feet,w,h);
                        Require(Math.Abs(landed.X-feet.X)+Math.Abs(landed.Y-feet.Y)<1,"feet on branch");
                        s.Shade.Render(reference+3,dark,1,s.Bits,middle,plan);
                        Require(feet!=s.Shade.Perch,"anchor travels with wind");
                    }
                    PointF entry=Sparrow.Position(plan,0,feet,w,h);
                    PointF origin=Sparrow.Position(plan,start,feet,w,h);
                    PointF early=Sparrow.Position(plan,start+.25*span,feet,w,h);
                    PointF exit=Sparrow.Position(plan,plan.Duration,feet,w,h);
                    Require(entry.X>=w && exit.X<w*.25 && (exit.X<=0 || exit.Y<=0) && exit.Y<origin.Y,"right to upper left crossing");
                    Require(early.X<origin.X && (direct || early.Y<origin.Y),"early departure movement");
                    if(!direct) {
                        double initial=origin.X-Sparrow.Position(plan,start+.1,feet,w,h).X;
                        double later=Sparrow.Position(plan,start+.4,feet,w,h).X-Sparrow.Position(plan,start+.5,feet,w,h).X;
                        Require(initial>1.15*later,"missing takeoff burst");
                        double near=Sparrow.Position(plan,plan.Land-.01,feet,w,h).X-feet.X;
                        Require(near/.01>.05*(entry.X-feet.X)/plan.Land,"approach stalls before landing");
                        Require(Sparrow.Position(plan,plan.Land-.04,feet,w,h).Y<feet.Y,"underside contact");
                        Require(near/.01<(entry.X-feet.X)/plan.Land,"missing air braking");
                    }
                    PointF prev=origin;
                    for(int i=1;i<=48;i++) {
                        PointF next=Sparrow.Position(plan,start+span*i/48,feet,w,h);
                        Require(next.X<prev.X && next.Y<prev.Y,"departure must travel left and up");
                        if(i==1) Require(prev.X-next.X>prev.Y-next.Y,"vertical takeoff");
                        prev=next;
                    }

                    bool perched=false, right=false, left=false;
                    double approach=direct?span:plan.Land;
                    foreach(double t in new[]{-1,0,.25*approach,.55*approach,.8*approach,middle,
                        start+.15*span,start+.35*span,start+.55*span,start+.75*span,start+.90*span,plan.Duration}) {
                        double phase=reference+t;
                        s.Shade.Render(phase,dark,1,s.Bits);
                        Marshal.Copy(s.Bits,plain,0,plain.Length);
                        s.Shade.Render(phase,dark,1,s.Bits,t,plan);
                        Marshal.Copy(s.Bits,pixels,0,pixels.Length);
                        bool sitting=!direct && t>=plan.Land && t<=plan.Leave;
                        PointF pos=t<0?PointF.Empty:Sparrow.Position(plan,t,s.Shade.Perch,w,h);
                        int changed=0;
                        for(int i=0;i<pixels.Length;i++) {
                            int p=pixels[i];
                            if(p==plain[i]) continue;
                            int a=(int)((uint)p>>24), delta=a-(int)((uint)plain[i]>>24);
                            if(a>14 || delta<=0) throw new InvalidOperationException("Bird changed the shadow limit at site "+site+" t="+t);
                            if((p&255)>a || ((p>>8)&255)>a || ((p>>16)&255)>a)
                                throw new InvalidOperationException("Bird PArgb");
                            if(Math.Abs(i%w-pos.X)>w*(sitting?.09:.15) || i/w>pos.Y+h*(sitting?.05:.25) || i/w<pos.Y-h*(sitting?.20:.38))
                                throw new InvalidOperationException("Paint outside silhouette at site "+site+" t="+t);
                            changed++;
                            maxGain=Math.Max(maxGain,delta);
                            if(sitting) perched=true;
                            if(i%w>w*.70) right=true;
                            if(i%w<w*.30 && t>=start) left=true;
                        }
                        if(small || t<=0 || t>=plan.Duration) Require(changed==0,"no staging before or after");
                        Require(changed<plain.Length*.025,"sparrow footprint");
                        maxArea=Math.Max(maxArea,changed);
                        s.Shade.Render(phase,dark,1,s.Bits);
                        Marshal.Copy(s.Bits,pixels,0,pixels.Length);
                        for(int i=0;i<pixels.Length;i++)
                            if(pixels[i]!=plain[i]) throw new InvalidOperationException("Visitor altered the wind keys");
                    }
                    if(!small) Require((direct || perched) && left && right,"visible crossing at site "+site);
                }
                if(small) continue;
                // Compare both contacts with the single-branch anchors at the same wind phase.
                s.Shade.Render(reference,dark,1,s.Bits);
                Marshal.Copy(s.Bits,plain,0,plain.Length);
                foreach(int from in new[]{3,0}) {
                    int to=from==3?0:1;
                    BirdVisit plan=new BirdVisit(from,rng,to);
                    PointF first=anchors[from], second=anchors[to];
                    double start=plan.HopStart, end=plan.HopEnd, mid=(start+end)*.5;
                    Require(Sparrow.Position(plan,start,first,w,h,second)==first &&
                            Sparrow.Position(plan,end,first,w,h,second)==second,"hop lost branch contact");
                    PointF air=Sparrow.Position(plan,mid,first,w,h,second);
                    double u=(air.X-first.X)/(second.X-first.X);
                    Require(u>0 && u<1 && air.Y<first.Y+u*(second.Y-first.Y),"hop above branch chord");
                    s.Shade.Render(reference,dark,1,s.Bits,end,plan);
                    Require(s.Shade.Perch==second,"second perch at touchdown");
                    s.Shade.Render(reference,dark,1,s.Bits,mid,plan);
                    Require(s.Shade.Perch==first,"first perch until touchdown");
                    Marshal.Copy(s.Bits,pixels,0,pixels.Length);
                    int area=0;
                    for(int i=0;i<pixels.Length;i++) {
                        if(pixels[i]==plain[i]) continue;
                        uint a=(uint)pixels[i]>>24;
                        if(a>14 || a<=((uint)plain[i]>>24)) throw new InvalidOperationException("Hop shadow limit");
                        area++;
                    }
                    Require(area>0 && area<plain.Length*.025,"hop footprint");
                    s.Shade.Render(reference,dark,1,s.Bits);
                    Marshal.Copy(s.Bits,pixels,0,pixels.Length);
                    for(int i=0;i<pixels.Length;i++)
                        if(pixels[i]!=plain[i]) throw new InvalidOperationException("Hop altered the wind keys");
                }
                Console.WriteLine("Visitor {0}x{1}, dark={2}, max gain={3}, max area={4}",w,h,dark,maxGain,maxArea);
            }
        }
    }

    private static void Bench()
    {
        Rectangle page=new Rectangle(0,0,2560,1528);
        Margins wide=Target.Layout(page,page,144,false,false,Scene.Leaves,HeightBand.ByScene,true);
        foreach(bool withVisitor in new[]{false,true})
        using (Surface sheet=new Surface(wide.Right.Width,wide.Right.Height,true,wide.ReadingEnd)) {
            const int count=216;
            double[] draw=new double[count];
            double sum=0;
            BirdVisit plan=withVisitor?new BirdVisit(0,new Random(7)):null;
            for(int i=-9;i<count;i++) {
                double age=withVisitor?i*plan.Duration/count:-1;
                long start=Stopwatch.GetTimestamp();
                sheet.Shade.Render(2+i/18.0,false,1,sheet.Bits,age,plan);
                if(i<0) continue;
                draw[i]=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;
                sum+=draw[i];
            }
            Array.Sort(draw);
            Console.WriteLine((withVisitor?"With visit":"Continuous canopy")+" n={0} mean {1:F3} ms median {2:F3} ms p95 {3:F3} ms max {4:F3} ms",
                count,sum/count,draw[count/2],draw[205],draw[count-1]);
            Require(draw[205]<55,"canopy raster p95 missed budget");
        }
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
            foreach (string[] labels in new[]{ Garden.Titles, Garden.Painters, new[]{"枝头来客","偶尔来访","请它来一次","树影入页","高度随景","靠上","靠下","收起","展开","留白位置"} })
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
            Behavior(); Raster(); Joint(); WideShade(); ReadingContrast(); VisitorChecks(); WindowTests(); Bench();
            ShadeTransitions(); ShadeMotion();
            SkyChecks();
            Console.WriteLine("PASS {0} checks",n); return 0;
        } catch(Exception ex) {
            Console.Error.WriteLine(ex); return 1;
        }
    }
}
