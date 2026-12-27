using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace MarginScenes
{
    internal enum Scene { Leaves, Mountains, Blossom, Rain, Window, Fireflies, Glories, Grove, Pond }

    internal sealed partial class Garden : IDisposable
    {
        public const int Width = 360, Height = 400;
        private const int Pad = 30, W = Width + Pad * 2, H = Height + Pad * 2;
        private const double Tau = 2 * Math.PI;
        public static readonly string[] Titles = { "桐阴", "空山", "花信", "荷听雨", "隙光", "流萤", "朝颜", "松间雾", "睡莲" };
        public static readonly string[] Painters = { "唐寅", "夏圭", "清原雪信", "边寿民", "哈默修伊", "铃木松年", "铃木其一", "长谷川等伯", "莫奈" };
        internal readonly Scene Mode;
        internal readonly int Slot;
        internal readonly bool Echo, Dark;
        internal readonly double Samples, Sway;
        internal Sky Sun;
        internal readonly bool HasDetails;
        private readonly List<int[]> plates = new List<int[]>();
        private readonly int[] alpha = new int[256];
        private readonly Color gold;
        private double lighting;
        private Bitmap spark;

        internal Garden(Scene mode, int slot, bool echo = false, bool dark = false, double sway = 1)
        {
            Mode = mode; Slot = slot; Echo = echo; Dark = dark; Sway = sway;
            double hour = slot / 6.0;
            lighting = .5 + .5 * Math.Cos((hour - 13) * Tau / 24);
            gold = Mix(Rgb(0xdf9856), Rgb(0xf3c272), lighting);
            int ceiling = new int[]{62, 119, 132, 117, 88, 92, 124, 108, 124}[(int)mode];
            for (int i = 0; i <= 255; ++i) {
                double knee = ceiling * .78;
                alpha[i] = i <= knee ? i : (int)Math.Round(knee + (ceiling - knee)
                    * (1 - Math.Exp(-(i - knee) / (ceiling - knee))));
            }
            Samples = new double[]{4, 1, 3, 2.5, 1, 1.5, 2, 1, 2}[(int)mode];
            HasDetails = mode >= Scene.Mountains && mode <= Scene.Fireflies;
            try {
                switch (mode) {
                    case Scene.Leaves: MakeLeaves(); break;
                    case Scene.Mountains: MakeMountains(); break;
                    case Scene.Blossom: MakeBlossom(); break;
                    case Scene.Rain: MakeRain(); break;
                    case Scene.Window: MakeSun(); break;
                    case Scene.Fireflies: MakeFireflies(); break;
                    case Scene.Glories: MakeGlory(); break;
                    case Scene.Grove: MakeGrove(); break;
                    case Scene.Pond: MakePond(); break;
                }
            } catch { Dispose(); throw; }
        }

        internal static double Ease(double t)
        {
            t = Math.Max(0, Math.Min(1, t));
            return t * t * (3 - 2 * t);
        }

        private static double Wave(double t, double period, double offset)
        {
            return Math.Sin(t * Tau / period + offset);
        }

        private static double Pulse(double t, double a, double b, double c, double d)
        {
            return Ease((t - a) / (b - a)) * Ease((d - t) / (d - c));
        }

        private static Color Rgb(int n) { return Color.FromArgb((n >> 16) & 255, (n >> 8) & 255, n & 255); }
        private static Color Mix(Color a, Color b, double t)
        {
            return Color.FromArgb((int)Math.Round(a.R + (b.R - a.R) * t),
                (int)Math.Round(a.G + (b.G - a.G) * t), (int)Math.Round(a.B + (b.B - a.B) * t));
        }

        private Color Ink(int daylight, int evening, int strength)
        {
            return Color.FromArgb(strength, Rgb(Dark ? evening : daylight));
        }

        private static PointF Pt(double x, double y) { return new PointF((float)x, (float)y); }

        private static void Dot(Graphics g, Color color, double x, double y, double radius)
        {
            using (Brush b = new SolidBrush(color))
                g.FillEllipse(b, (float)(x-radius), (float)(y-radius), (float)(2*radius), (float)(2*radius));
        }

        private static void Stroke(Graphics g, Color color, float size, params PointF[] points)
        {
            using (Pen p = new Pen(color, size)) {
                p.StartCap = p.EndCap = LineCap.Round;
                if (points.Length == 2) g.DrawLine(p,points[0],points[1]);
                else if (points.Length == 4) g.DrawBezier(p,points[0],points[1],points[2],points[3]);
                else g.DrawCurve(p, points, .38f);
            }
        }

        private static int Pixel(Color c, double a)
        {
            int n = (int)Math.Max(0, Math.Min(255, a + .5));
            return (n << 24) | (((c.R * n + 127) / 255) << 16)
                 | (((c.G * n + 127) / 255) << 8) | ((c.B * n + 127) / 255);
        }

        private static Bitmap Pixels(int[] px, int w, int h)
        {
            Bitmap b = new Bitmap(w, h, PixelFormat.Format32bppPArgb);
            BitmapData d = b.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, b.PixelFormat);
            try { Marshal.Copy(px, 0, d.Scan0, px.Length); } finally { b.UnlockBits(d); }
            return b;
        }

        internal static void Pass(int[] input, int[] output, int length, int lines, int step, int stride, int radius)
        {
            int size = 2 * radius + 1;
            for (int line = 0; line < lines; line++) {
                int first = stride * line, sum = 0;
                for (int k = 0; k <= radius; k++) sum += input[first + step*k];
                for (int k = 0; k < length; k++) {
                    output[first + k*step] = (sum + radius) / size;
                    if (k >= radius) sum -= input[first + step * (k - radius)];
                    if (k + radius + 1 < length) sum += input[first + step * (k + radius + 1)];
                }
            }
        }

        private static Bitmap Paint(Action<Graphics> paint)
        {
            Bitmap image = new Bitmap(W, H, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(image)) {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TranslateTransform(Pad, Pad);
                paint(g);
            }
            return image;
        }

        private void Plate(Action<Graphics> paint)
        {
            int[] px = new int[W*H];
            using (Bitmap b = Paint(paint)) {
                BitmapData d = b.LockBits(new Rectangle(0,0,W,H), ImageLockMode.ReadOnly, b.PixelFormat);
                try { Marshal.Copy(d.Scan0, px, 0, px.Length); } finally { b.UnlockBits(d); }
            }
            plates.Add(px);
        }

        private void Silhouette(Action<Graphics> paint, int blur, Color tint, int alphaMax)
        {
            int[] data = new int[W*H], tmp = new int[W*H];
            using (Bitmap b = Paint(paint)) {
                BitmapData d = b.LockBits(new Rectangle(0,0,W,H), ImageLockMode.ReadOnly, b.PixelFormat);
                try { Marshal.Copy(d.Scan0, data, 0, data.Length); } finally { b.UnlockBits(d); }
            }
            for (int i = 0; i < data.Length; i++) data[i] = (int)((uint)data[i] >> 24);
            for (int k = 0; k < 3 && blur > 0; k++) {
                Pass(data, tmp, W,H,1,W,blur);
                Pass(tmp, data, H,W,W,1,blur);
            }
            for (int i = 0; i < data.Length; ++i) data[i] = Pixel(tint, data[i] * (alphaMax / 255.0));
            plates.Add(data);
        }

        // Compositing at the working resolution avoids a full GDI+ image rotation
        // for every moving twig. Sampling uses pixel centres and premultiplied colour.
        private struct Frame
        {
            internal int[] Pixels;
            internal int Width, Height;
            internal bool Flip;
        }

        private void Lay(Frame g, int index, double dx, double dy, double angle, int pivotX, int pivotY,
                         double foreshorten=1, double curl=0, bool erase=false, uint exposure=256)
        {
            const int unit=65536;
            double rad=angle*Math.PI/180, c=Math.Cos(rad), s=Math.Sin(rad);
            double pitch=Echo?Math.Min(Width/(double)g.Width,Height/(double)g.Height):Width/(double)g.Width;
            double stride=g.Flip?-pitch:pitch;
            double x0=(g.Flip?Width:Width-g.Width*pitch)+.5*stride-pivotX-dx;
            double ux=(c+curl*s)/foreshorten, uy=(s-curl*c)/foreshorten;
            int stepX=(int)Math.Round(ux*unit*stride), stepY=(int)Math.Round(-s*unit*stride);
            int[] source=plates[index], dest=g.Pixels;
            for(int y=0, p=0; y<g.Height; ++y) {
                // Inverse of the same top-anchored projection as the wide canopy.
                double row=(y+.5)*Height/g.Height/Sun.Stretch;
                double v=row-pivotY-dy, origin=x0-Sun.Shear*row;
                int sx=(int)Math.Round((ux*origin+uy*v+pivotX+Pad-.5)*unit);
                int sy=(int)Math.Round((-s*origin+c*v+pivotY+Pad-.5)*unit);
                for(int x=0; x<g.Width; ++x,++p,sx+=stepX,sy+=stepY) {
                    int i=sx>>16, j=sy>>16;
                    if((uint)i>=W-1 || (uint)j>=H-1) continue;
                    int a=i+j*W;
                    int p00=source[a], p01=source[a+1], p10=source[a+W], p11=source[a+W+1];
                    if((p00|p01|p10|p11)==0) continue;
                    uint rx=(uint)(sx>>8)&255, ry=(uint)(sy>>8)&255;
                    int q=Breeze.Mix(Breeze.Mix(p00,p01,rx),Breeze.Mix(p10,p11,rx),ry);
                    if(exposure<256) q=Breeze.Mix(0,q,exposure);
                    uint back=(uint)dest[p];
                    if(back==0) {if(!erase) dest[p]=q;continue;}
                    if(q==0) continue;
                    uint alphaTop=(uint)q>>24;
                    uint through=256-alphaTop-(alphaTop>>7);
                    const uint pairs=0x00ff00ff;
                    uint rb=(((back&pairs)*through+0x00800080)>>8)&pairs;
                    uint ag=(((back>>8)&pairs)*through+0x00800080)&~pairs;
                    dest[p]=unchecked((erase?0:q)+(int)(rb|ag));
                }
            }
        }

        // The physical inset protects the text. This mask softens the inside of that inset.
        internal static byte[] Feather(int w, int h, bool left)
        {
            byte[] mask = new byte[w*h];
            for (int y = 0; y < h; ++y) {
                double v = y / (h - 1.0);
                double sy = Ease(v / .115) * Ease((1-v) / .165);
                for (int x = 0; x < w; ++x) {
                    double u = (left ? w-1-x : x) / (w - 1.0);
                    mask[y*w+x] = (byte)(255 * sy * Ease(u / .20) * Ease((1-u) / .06) + .5);
                }
            }
            return mask;
        }

        internal void Finish(int[] px, byte[] mask)
        {
            for (int i = 0; i < px.Length; ++i) {
                int p = px[i], a = (int)((uint)p >> 24);
                if (a == 0 || mask[i] == 0) { px[i] = 0; continue; }
                int o = (alpha[a] * mask[i] + 127) / 255;
                if (o == a) continue;
                int factor = (o * 256 + a/2) / a;
                int rb = (((p & 0xff00ff) * factor + 0x800080) >> 8) & 0xff00ff;
                int green = ((((p >> 8) & 255) * factor + 128) >> 8) << 8;
                px[i] = (o << 24) | rb | green;
            }
        }

        internal void Compose(int[] dest, int w, int h, double time, bool flip)
        {
            Array.Clear(dest,0,dest.Length);
            Frame g=new Frame { Pixels=dest, Width=w, Height=h, Flip=flip };
            switch (Mode) {
                case Scene.Leaves: LeafWind(g,time); break;
                case Scene.Mountains: MountainMist(g,time); break;
                case Scene.Blossom: BranchWind(g,time); break;
                case Scene.Rain: LotusWind(g,time); break;
                case Scene.Window: SunShift(g,time); break;
                case Scene.Fireflies: NightWind(g,time); break;
                case Scene.Glories: Climb(g,time); break;
                case Scene.Grove: Fog(g,time); break;
                case Scene.Pond: PondWind(g,time); break;
            }
        }

        internal void Details(Graphics g, double t, double span)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            switch (Mode) {
                case Scene.Mountains: Birds(g,t,span); break;
                case Scene.Blossom: Falling(g,t); break;
                case Scene.Rain: Drop(g,t,span); break;
                case Scene.Window: Dust(g,t); break;
                case Scene.Fireflies: Lights(g,t,span); break;
            }
        }

        public void Dispose()
        {
            plates.Clear();
            if (spark != null) spark.Dispose();
        }
    }
}
