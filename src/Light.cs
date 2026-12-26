using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace MarginScenes
{
    internal sealed partial class Garden
    {
        private void MakeSun()
        {
            // Raking light without a closed, floating window shape.
            int[] map = new int[W*H];
            double slope = .43 + .31*lighting;
            for (int i=0;i<map.Length;++i) {
                double x = i%W-Pad, y=i/W-Pad;
                double distance = y-(Width-x)*slope;
                double f1 = Math.Exp(-Math.Pow((distance-41)/24,2));
                double f2 = Math.Exp(-Math.Pow((distance-128)/39,2));
                double f3 = Math.Exp(-Math.Pow((distance-187)/23,2));
                double fade = Ease((x+32)/307)*Ease((371-y)/137);
                double power = (Echo ? 44 : 82)*fade*(f1+.88*f2+.26*f3);
                Color hue=Dark?Mix(gold,Rgb(0xffdf89),.32):Mix(Rgb(0xe9954b),Rgb(0xffcf6d),lighting*.64);
                map[i]=Pixel(hue,power);
            }
            plates.Add(map);
            Silhouette(delegate(Graphics g) {
                Random r=new Random(32);
                Twig(g,r,382,15,297,160,.11f,5,78,1f);
                Twig(g,r,362,130,181,254,-.24f,6,86,.78f);
                Twig(g,r,345,68,188,98,-.24f,6,84,.8f);
            }, 13,Dark ? Rgb(0x574b41):Rgb(0x927853),Echo?17:26);
        }

        private void SunShift(Frame g,double t)
        {
            Lay(g,0,3.8*Wave(t,71,0),9.8*Wave(t,56,1),1.3*Wave(t,63,.6),350,81);
            Lay(g,1,4*Wave(t,19,0),7*Wave(t,14,.2),3*Wave(t,11,.45),341,54);
        }

        private void Dust(Graphics g,double t)
        {
            if(Echo) return;
            for (int i=0; i<12; i++) {
                double f=(t+12.3*i)%(21+i)/(21+i);
                double x=95+(i*77%200)+18*Wave(t,27+i,i);
                double y=(Width-x)*(.43+.31*lighting)+(i%2==0?42:112)+30-69*f;
                int a=(int)(Pulse(f,0,.36,.47,1)*115*Ease((y-23)/46)*Ease((360-y)/45));
                Dot(g,Ink(0xfffef3,0xffe7bb,a),x,y,1.18+.45*Wave(t,18+i,.71));
            }
        }

        private static Bitmap Spark(int r, Color c)
        {
            int n = 2 * r + 1;
            int[] px = new int[n * n];
            for (int y = -r; y <= r; y++)
            for (int x = -r; x <= r; x++) {
                double d = x * x + y * y;
                double core = Math.Exp(-d / 3.5);
                px[(y + r) * n + x + r] = Pixel(Mix(c, Color.FromArgb(255, 245, 188), core),
                                         165 * core + 78 * Math.Exp(-d / 64) + 24 * Math.Exp(-d / 173));
            }
            return Pixels(px, n, n);
        }

        private void MakeFireflies()
        {
            int[] field=new int[W*H];
            for(int i=0;i<field.Length;++i) {
                double dx=(i%W-Pad-303)/145.0,dy=(i/W-Pad-218)/122.0;
                field[i]=Pixel(Dark?Rgb(0x518589):Rgb(0x376157),Math.Exp(-dx*dx-dy*dy)*(Echo?21:32));
            }
            plates.Add(field);
            Silhouette(delegate(Graphics g) {
                Random r=new Random(18);
                for(int j=0;j<(Echo?4:7);++j)
                    Reed(g,r.Next(291,389),r.Next(275,372),-1,r.Next(65,194),r.Next(3,10),Color.White);
            }, 2, Dark?Rgb(0x78b5ac):Rgb(0x34625c),49);
            spark=Spark(21,Dark ? Rgb(0xffca65) : Rgb(0xefaf3e));
        }

        private void NightWind(Frame g,double t)
        {
            Lay(g,0,3*Wave(t,49,0),0,0,0,0);
            Lay(g,1,0,0,3.1*Wave(t,12,1.2)+1.5*Wave(t,8.4,0),350,325);
        }

        private void Lights(Graphics g, double time, double span)
        {
            double t = time % 137;
            double meet = Pulse(t,12,25,31,45);
            for (int j = 0; j < (Echo ? 2 : 4); j++) {
                double u = Tau * time / (25 + j * 4.6) + j * 2.3;
                double v = Tau * time / (39 + j * 3.2) + j * 4.2;
                double x = (Echo?189:115) + j * 53 + Math.Cos(u) * 17 + Math.Sin(v) * 9;
                double y = 187 + 45 * Math.Sin(j * 4.1) + Math.Sin(u) * 24 + 13 * Math.Cos(v);
                double size = 7 + 16 * Ease(.52 + .49 * Math.Sin(u + v * .32));
                if(Echo) {
                    x=Width-span*(.33+.27*j)+Math.Min(1,span/209)*(Math.Cos(u)*17+Math.Sin(v)*9);
                    size=Math.Min(size,.18*span);
                }
                if (!Echo && (j == 1 || j == 2)) {
                    double side = j == 1 ? -1 : 1;
                    x += (208 + 11 * Math.Sin(t * .27) + side * 7 - x) * meet;
                    y += (173 + 8 * Math.Cos(t * .24) + side * 3 - y) * meet;
                    size += (15 + 2 * Math.Sin(t * .63 + side) - size) * meet;
                }
                g.DrawImage(spark, (float)(x-size),(float)(y-size),(float)(2*size),(float)(2*size));
            }
        }
    }
}
