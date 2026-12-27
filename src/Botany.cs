using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace MarginScenes
{
    internal sealed partial class Garden
    {
        private static void Leaf(Graphics g, double x, double y, double theta,
                                 double len, double breadth, double curl)
        {
            double ca = Math.Cos(theta), sa = Math.Sin(theta);
            Func<double,double,PointF> p = delegate(double u, double v) {
                return new PointF((float)(x + ca * u * len - sa * v * breadth),
                                  (float)(y + sa * u * len + ca * v * breadth));
            };
            using (GraphicsPath path = new GraphicsPath()) {
                path.AddBezier(p(0, 0), p(.22, -.65), p(.61, -.51 + curl), p(1, curl));
                path.AddBezier(p(1, curl), p(.69, curl + .18), p(.37, .82), p(0, 0));
                g.FillPath(Brushes.White, path);
            }
        }

        // A curved twig in screen space. Leaflets follow its tangent with asymmetric phyllotaxis.
        private static void Twig(Graphics g, Random r, float ax, float ay, float bx, float by,
                                 float bend, int count, float size, float spread)
        {
            double dx = bx - ax, dy = by - ay;
            double cx = (ax + bx) * .5 - dy * bend, cy = (ay + by) * .5 + dx * bend;
            using (Pen pen = new Pen(Color.White, Math.Max(1, size * .045f)))
                g.DrawBezier(pen, ax, ay, (float)(ax + (cx - ax) * 2 / 3),
                    (float)(ay + (cy - ay) * 2 / 3), (float)(bx + (cx - bx) * 2 / 3),
                    (float)(by + (cy - by) * 2 / 3), bx, by);
            for (int k = 0; k <= count; k++) {
                double t = k == count ? 1 : (k + .6 + r.NextDouble() * .44) / (count + .6);
                double u = 1 - t;
                double x = u * u * ax + 2 * u * t * cx + t * t * bx;
                double y = u * u * ay + 2 * u * t * cy + t * t * by;
                double theta = Math.Atan2(u * (cy - ay) + t * (by - cy),
                                          u * (cx - ax) + t * (bx - cx));
                double side = (k % 2 == 0 ? -1 : 1);
                theta += k == count ? .03 : side * (.62 + r.NextDouble() * .61) * (1.15 - .4 * t);
                double length = size * (.67 + r.NextDouble() * .57) * (1.1 - .36 * t);
                Leaf(g, x, y, theta, length, length * (.30 + r.NextDouble() * .24) * spread,
                     side * (.1 + r.NextDouble() * .35));
            }
        }

        // Firmiana simplex. The petiole enters a heart-shaped base. The main
        // lobes have independent shoulders, with one partly folded away.
        private static void Tong(Graphics g, double x, double y, double angle, double len,
                                 double span, double curl)
        {
            double a=angle*Math.PI/180, cos=Math.Cos(a), sin=Math.Sin(a);
            Func<double,double,PointF> p=delegate(double u,double v) {
                double dx=u*span*(1-v*.09) + curl*len*v*v*.23;
                double dy=(v+curl*u*.14-u*u*.09)*len;
                return Pt(x+cos*dx-sin*dy,y+sin*dx+cos*dy);
            };
            using(GraphicsPath f=new GraphicsPath()) {
                double a1=.032+.13*(1+curl), b1=.028+.08*(1-curl);
                f.AddBezier(p(0,0),p(-.20,-.22),p(-.43,-.015),p(-.42,.12));
                f.AddBezier(p(-.42,.12),p(-.43,.24),p(-.42-a1,.32),p(-.445-a1,.42));
                f.AddBezier(p(-.445-a1,.42),p(-.42,.39),p(-.35,.51),p(-.26,.49+.05*curl));
                f.AddBezier(p(-.26,.49+.05*curl),p(-.20,.78),p(-.07,.73),p(.035,1));
                f.AddBezier(p(.035,1),p(.035,.82),p(.22,.73),p(.235,.515));
                f.AddBezier(p(.235,.515),p(.32,.54),p(.44,.42),p(.48+b1,.43));
                f.AddBezier(p(.48+b1,.43),p(.38,.26),p(.45,.20),p(.374,.057));
                f.AddBezier(p(.374,.057),p(.304,-.086),p(.115,-.113),p(0,0));
                g.FillPath(Brushes.White,f);
            }
        }

        private static void Petiole(Graphics g, int x1,int y1,int bendX,int bendY,int x2,int y2,float width)
        {
            Stroke(g, Color.White,width,Pt(x1,y1),Pt(bendX,bendY),
                   Pt((bendX+2*x2)/3.0,(bendY+2*y2)/3.0),Pt(x2,y2));
        }

        // The canopy comes from above. The second crop shows only the far part
        // of this light field. No second trunk below the top edge.
        private void MakeLeaves()
        {
            Color green = Dark?Rgb(0x98b5a4):Rgb(0x6a8365);
            Color shade = Dark?Rgb(0xb6c2b2):Rgb(0x51554f);
            Silhouette(delegate(Graphics g) {
                if(Echo) {
                    Tong(g,357,19,20,112,128,.4);
                    Tong(g,194,4,-36,84,102,-.42);
                    Tong(g,240,77,-26,88,67,-.2);
                } else {
                    Tong(g,135,8,43,141,92,.25);
                    Tong(g,277,55,21,141,138,-.25);
                    Tong(g,337,100,-3,126,164,.4);
                    Tong(g,166,93,22,123,95,.13);
                    Tong(g,362,240,28,132,85,-.65);
                }
            },12,green,Echo?15:21);
            Silhouette(delegate(Graphics g) {
                if(Echo) {
                    Petiole(g,232,-20,252,55,284,72,4);
                    Tong(g,284,72,-47,106,65,.6);
                    Tong(g,206,25,5,66,65,.3);
                    return;
                }
                InkStroke(g,Color.White,new[]{Pt(380,-15),Pt(322,12),Pt(267,24),Pt(226,52),Pt(176,62),Pt(116,99)},
                    new float[]{14,11,9,6,4,1.6f});
                Petiole(g,267,24,193,19,155,37,3.6f);
                Tong(g,155,37,64,113,74,-.55);
                Petiole(g,224,51,231,82,220,107,3.4f);

                Petiole(g,175,63,135,75,122,98,2.3f);
                Tong(g,122,98,75,82,42,.78);
                Petiole(g,321,12,299,80,268,91,3.5f);
                Tong(g,268,91,-21,106,45,.83);
            },Echo?8:3,shade,Echo?23:44);
            Silhouette(delegate(Graphics g) {
                if(Echo) {
                    Petiole(g,369,7,296,17,285,69,4);
                    Tong(g,287,67,26,87,76,-.45);
                    Tong(g,340,115,-4,101,75,.1);
                    return;
                }
                InkStroke(g,Color.White,new[]{Pt(380,-5),Pt(356,66),Pt(332,126),Pt(306,152),Pt(267,211),Pt(231,227)},
                    new float[]{11,9,8,6,3.6f,1.6f});
                Petiole(g,350,77,314,68,295,51,3.5f);
                Tong(g,295,51,72,104,89,.2);
                Petiole(g,333,119,343,155,343,179,4);
                Tong(g,343,179,5,110,86,.62);
                Petiole(g,339,105,309,126,309,143,2.5f);
                Tong(g,309,143,1,67,41,-.66);
                Petiole(g,306,152,263,177,250,203,4.45f);

                Petiole(g,267,211,257,243,269,268,3.9f);
                Tong(g,269,268,1,78,42,.88);
            },Echo?10:3,Mix(shade,green,.16),Echo?12:49);
            Silhouette(delegate(Graphics g) {
                if(!Echo) {
                    Petiole(g,206,11,126,25,101,62,3);
                    Tong(g,101,62,32,75,78,.45);
                    Petiole(g,112,48,110,109,121,135,2.4f);
                    Tong(g,121,135,23,82,56,-.63);
                    Petiole(g,122,88,88,124,68,124,2.4f);
                    Tong(g,68,124,44,50,39,-.3);
                    Petiole(g,125,65,162,76,143,91,1.6f);
                    Tong(g,143,91,-12,56,29,.64);
                } else {
                    Tong(g,340,5,29,97,85,.4);
                    Tong(g,174,27,-65,72,55,-.4);
                }
            },Echo?8:4,shade,Echo?13:39);
            // Negative shapes of the canopy catch a small amount of reflected light.
            Silhouette(delegate(Graphics g) {
                Dot(g,Color.White,243,73,22);
                Dot(g,Color.White,173,187,12);
                Dot(g,Color.White,292,231,22);
                Dot(g,Color.White,144,88,8);
                Dot(g,Color.White,197,219,7);
                Dot(g,Color.White,311,256,8);
            },7,Mix(gold,Rgb(0xfff9da),.81),Echo?24:36);
            if (Echo) return;
            // Split the two nearest leaves from their stems so they can turn
            // independently, without detaching when the parent branch bends.
            Silhouette(delegate(Graphics g) {
                Tong(g,220,107,34,81,98,-.84);
            },3,shade,42);
            Silhouette(delegate(Graphics g) {
                Tong(g,250,203,65,117,89,.51);
            },2,Mix(shade,green,.11),50);
        }

        private void Attached(Frame g, int layer, int x,int y, int px,int py,
                              double dx,double dy,double branch, double twist,double fold,double bend)
        {
            double c=Math.Cos(branch*Math.PI/180),s=Math.Sin(branch*Math.PI/180);
            double u=x-px,v=y-py;
            uint exposure=(uint)Math.Round(256*Math.Max(.74,Math.Min(1,fold)));
            Lay(g,layer,dx+(c-1)*u-s*v,dy+s*u+(c-1)*v,branch+twist,x,y,fold,bend,false,exposure);
        }

        // A common gust and a lagging tip. The same physical drift is applied to
        // both crops even though the left texture is stored in reflected space.
        private void LeafWind(Frame g, double time)
        {
            double t=time-(Echo?.82:0), side=Echo?-1:1;
            double gust=Sway*Sun.Gust(t);
            double stem=side*gust*(.84*Wave(t,10.1,.19)+.34*Wave(t,6.8,.71)+.22*Wave(t,21.7,-.5));
            double tip=side*gust*(.85*Wave(t-.46,10.1,.19)+.34*Wave(t,5.8,2.4)+.24*Wave(t,15,1.2));
            double leaf=side*gust*(.88*Wave(t-.68,10.1,.19)+.26*Wave(t,4.15,.95));
            double haze=side*gust*Wave(t,19.2,-.6), lift=gust*Wave(t,9.8,1.32);
            Lay(g,0,11*haze,6*lift,2.6*haze,301,5);
            Lay(g,1,2.6*stem,1.3*lift,4.65*stem,335,0);
            Lay(g,2,1.3*tip,2.2*lift,4.25*tip,354,12);
            Lay(g,3,5.2*leaf,1.5*lift,6.4*leaf,187,6);
            Lay(g,4,-7.2*stem,7*haze,-1.5*leaf,312,80);
            if(Echo) return;
            double roll=gust*(.72*Wave(t,7.1,.3)+.28*Wave(t,4.1,1.3));
            double flutter=gust*(.68*Wave(t,6.4,1.6)+.32*Wave(t,3.9,1.1));
            Attached(g,5,220,107,335,0,2.6*stem,1.3*lift,4.65*stem,
                     4.4*roll, .92+.11*roll, .055*leaf);
            Attached(g,6,250,203,354,12,1.3*tip,2.2*lift,4.25*tip,
                     4.4*flutter, .94+.086*flutter, .07*roll);
        }

        // Thin on both ends, thicker where the brush pauses.
        private static void InkStroke(Graphics g, Color c, PointF[] spine, float[] widths)
        {
            PointF[] points = new PointF[spine.Length*2];
            for (int i = 0; i < spine.Length; ++i) {
                PointF p = spine[Math.Max(0,i-1)], q = spine[Math.Min(i+1,spine.Length-1)];
                double dx = q.X - p.X, dy = q.Y - p.Y;
                double w = widths[i] * .5 / Math.Max(.1, Math.Sqrt(dx*dx + dy*dy));
                points[i] = Pt(spine[i].X - dy*w, spine[i].Y + dx*w);
                points[points.Length-1-i] = Pt(spine[i].X + dy*w, spine[i].Y - dx*w);
            }
            using (Brush b = new SolidBrush(c)) g.FillPolygon(b,points);
        }

        private static void Petal(Graphics g, Color fill, Color edge, float x, float y, float scale, float angle)
        {
            GraphicsState st = g.Save();
            g.TranslateTransform(x,y); g.RotateTransform(angle);
            g.ScaleTransform(scale,scale);
            using (GraphicsPath shape = new GraphicsPath())
            using (Brush brush = new SolidBrush(fill))
            using (Pen line = new Pen(edge,.62f)) {
                shape.AddBezier(0,0, -4,-1, -8,-10, -2,-12);
                shape.AddLine(-2,-12,0,-10.6f);
                shape.AddBezier(0,-10.6f, 4,-15, 9,-6, 0,0);
                g.FillPath(brush,shape); g.DrawPath(line,shape);
            }
            g.Restore(st);
        }

        private void Flower(Graphics g, Random rng, float x, float y, float size)
        {
            float a = (float)rng.NextDouble() * 130;
            for (int k=0; k<5; k++) {
                float z = size * (.79f + .24f * (float)rng.NextDouble());
                Petal(g,Ink(k%2==0?0xd48d8d:0xf1abab,0xfacac1,rng.Next(44,98)),
                      Ink(0x9f5260,0xf4b1ac,100),x,y,z,a+72*k+rng.Next(-6,7));
            }
            Dot(g,Ink(0x8c5557,0xe4978e,127),x,y,2.0*size);
            for (int k=0; k<7; k++) {
                double theta=Tau*k/7 + a;
                double d=(2.9 + rng.NextDouble()*1.7)*size;
                PointF p=Pt(x+d*Math.Cos(theta),y+d*Math.Sin(theta));
                Stroke(g,Ink(0xa7684b,0xf4d693,92),.56f,Pt(x,y),p);
                Dot(g,Ink(0x956130,0xffdd9b,147),p.X,p.Y,.69*size);
            }
        }

        private void MakeBlossom()
        {
            Silhouette(delegate(Graphics g) {
                Random b = new Random(660);
                for (int i=0;i<17;i++)
                    Dot(g,Color.White,b.Next(Echo?240:142,380),b.Next(28,121),b.Next(10,23));
            }, 10, Dark ? Rgb(0xf3baa7) : Rgb(0xd2867a), 31);
            Plate(delegate(Graphics g) {
                Color bark=Ink(0x574541,0xc6ada1,90), fine=Ink(0x684844,0xd6b2a4,83);
                Random r=new Random(332);
                if (Echo) {
                    InkStroke(g,bark,new[]{Pt(388,63),Pt(329,94),Pt(309,132),Pt(284,145),Pt(259,169),Pt(206,186)},
                        new float[]{7,6,4,3,2,.6f});
                    Stroke(g,fine,1.35f,Pt(311,129),Pt(280,120),Pt(254,120),Pt(224,98));
                    Stroke(g,fine,1.1f,Pt(286,146),Pt(301,190),Pt(289,207),Pt(275,229));
                    foreach(PointF p in new[]{Pt(210,183),Pt(235,178),Pt(242,105),Pt(272,117),Pt(290,201),Pt(318,100),Pt(306,123)})
                        Flower(g,r,p.X,p.Y,(float)(.67+.52*r.NextDouble()));
                    return;
                }
                InkStroke(g,bark,new[]{Pt(395,35),Pt(344,60),Pt(319,83),Pt(278,91),Pt(255,111),Pt(197,132),Pt(167,157),Pt(124,161),Pt(84,181)},
                     new float[]{10,7,6,5,4,3,2.2f,1.6f,.3f});
                InkStroke(g,fine,new[]{Pt(311,85),Pt(270,71),Pt(230,76),Pt(214,64),Pt(160,58)},
                     new float[]{4.4f,3.4f,2,1.4f,.3f});
                InkStroke(g,bark,new[]{Pt(348,54),Pt(331,114),Pt(308,132),Pt(293,166),Pt(272,181),Pt(267,210),Pt(241,232)},
                     new float[]{5,3.7f,3.1f,2.4f,1.8f,1.1f,.4f});
                Stroke(g,fine,.91f,Pt(125,161),Pt(126,164),Pt(103,189),Pt(77,196));
                Stroke(g,fine,.86f,Pt(218,65),Pt(225,63),Pt(226,45),Pt(235,42));
                Stroke(g,fine,.88f,Pt(314,127),Pt(294,133),Pt(273,127),Pt(267,119));
                Stroke(g,fine,1.5f,Pt(191,137),Pt(169,120),Pt(159,90),Pt(119,101));
                Stroke(g,fine,1.1f,Pt(198,132),Pt(205,150),Pt(201,178),Pt(176,201));
                Stroke(g,fine,1.2f,Pt(289,171),Pt(331,174),Pt(315,196),Pt(332,225));
                Stroke(g,fine,1.2f,Pt(147,159),Pt(114,168),Pt(93,145),Pt(67,154));
                foreach (PointF p in new[]{Pt(82,195),Pt(234,45),Pt(270,119),Pt(123,99),Pt(146,102),Pt(149,158),Pt(116,170),Pt(91,176),
                    Pt(166,116),Pt(183,137),Pt(184,193),Pt(198,179),Pt(209,129),Pt(231,112),
                    Pt(168,60),Pt(194,70),Pt(217,61),Pt(240,80),Pt(261,99),Pt(250,98),Pt(289,87),
                    Pt(312,85),Pt(339,109),Pt(305,137),Pt(285,176),Pt(262,202),Pt(257,221),
                    Pt(275,192),Pt(308,179),Pt(324,197),Pt(332,222),Pt(240,232)}) {
                    float s = (float)(.64 + r.NextDouble()*.62);
                    Flower(g,r,p.X,p.Y,s);
                    double theta = r.NextDouble()*Tau;
                    PointF bud=Pt(p.X + 14*Math.Cos(theta),p.Y+14*Math.Sin(theta));
                    Stroke(g,fine,.8f,p,bud);
                    Dot(g,Ink(0xa65a61,0xffbcab,121),bud.X,bud.Y,2.6*s);
                }
            });
        }

        private double BlossomAngle(double t)
        {
            return Sway * (Echo ? -1 : 1) * (1.82 * Wave(t,12.6,.2) + 1.03 * Wave(t,7.5,-.62));
        }

        private void BranchWind(Frame g, double t)
        {
            if (Echo) t -= 2.2;
            Lay(g,0,6*Wave(t,27,0),3*Wave(t,18,.9),0,330,60);
            Lay(g,1,0,0,BlossomAngle(t),360,56);
        }

        private void Falling(Graphics g, double t)
        {
            if (Echo) return;
            double u = (t + 5) % 43;
            if (u >= 14) return;
            double f = u / 14, drift = Ease(f);
            double theta = BlossomAngle(t-u) * Math.PI/180;
            double x = 360 - 175*Math.Cos(theta) - 139*Math.Sin(theta) - 45*drift
                        + Math.Sin(f * Tau * 1.58) * 19 + 4 * Math.Sin(f * Tau * 2.6);
            double y = 56 - 175*Math.Sin(theta) + 139*Math.Cos(theta) + 151*f + 4*Math.Sin(f*Tau*2.5);
            double fade = Pulse(f,0,.07,.76,1);
            float scale=(float)(.69 + .15 * Math.Cos(f * Tau * 2.9));
            Petal(g,Ink(0xc77a81,0xf3aaa7,(int)(112*fade)),Ink(0xad7170,0xffcec3,(int)(85*fade)),
                  (float)x,(float)y,scale,(float)(70+186*f+45*Math.Sin(3*Tau*f)));
        }
    }
}
