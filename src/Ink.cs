using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace MarginScenes
{
    internal sealed partial class Garden
    {
        // Hand-placed ridges dissolve downward into unpainted water and drifting mist.
        private void Ridge(Graphics g, int seed, int value, int baseY, params PointF[] pins)
        {
            Random r = new Random(seed);
            int start = (int)pins[0].X;
            int n = (int)(pins[pins.Length-1].X-pins[0].X)+1;
            PointF[] ridge = new PointF[n + 2];
            double side = 0, rough = 0, top = Height;
            int k = 1;
            for (int i=0; i<n; ++i) {
                double x = start+i;
                while (k < pins.Length-1 && x > pins[k].X) ++k;
                double t = (x-pins[k-1].X)/(pins[k].X-pins[k-1].X);
                t = t*.52+.48*Ease(t);
                double y = (1-t)*pins[k-1].Y + t*pins[k].Y;
                rough = .72*rough + (r.NextDouble()-.5)*2.4;
                side = .94*side + (r.NextDouble()-.5)*1.6;
                y += rough + side + 1.35*Math.Sin(.17*x + seed) + 1.8*Math.Cos(.059*x);
                ridge[i] = Pt(x,y);
                top = Math.Min(top,y);
            }
            ridge[n] = Pt(start+n,baseY); ridge[n+1] = Pt(start,baseY);
            Color ink = Ink(0x424d50,0xc8d3d1,value);
            using (GraphicsPath clip = new GraphicsPath())
            using (LinearGradientBrush wash = new LinearGradientBrush(Pt(start,top-3),Pt(start,baseY+2),
                   ink,Color.FromArgb(0,ink))) {
                clip.AddPolygon(ridge);
                wash.InterpolationColors = new ColorBlend {
                    Colors=new[]{ink,Color.FromArgb((int)(value*.84),ink),Color.FromArgb((int)(value*.19),ink),Color.FromArgb(0,ink)},
                    Positions=new float[]{0,.34f,.78f,1}
                };
                g.FillPath(wash,clip);
                GraphicsState st = g.Save();
                g.SetClip(clip);
                for (int j=0;j<n*1.65;++j) {
                    PointF p=ridge[r.Next(n)];
                    double len=(baseY-p.Y)*(.13+r.NextDouble()*.54);
                    if (len<5) continue;
                    double offset = r.NextDouble()*len*.53;
                    double flow = -len*(.15+r.NextDouble()*.33+.32*Math.Sin(p.X*.085));
                    double b = Math.Sin(p.X*.161)*7;
                    Stroke(g,Color.FromArgb(Math.Max(1,value*r.Next(2,16)/100),ink),
                          (float)(.3+r.NextDouble()*1.75),Pt(p.X,p.Y+offset),Pt(p.X+flow*.39+b,p.Y+offset+len*.3),
                          Pt(p.X+flow*.57,p.Y+offset+len*.7),Pt(p.X+flow,p.Y+offset+len));
                }
                g.Restore(st);
            }
            if (value < 44) return;
            for(int cluster=0;cluster<n/13;cluster++) {
                int index=r.Next(n);
                for(int j=0;j<r.Next(5,16);++j) {
                    PointF p=ridge[Math.Max(0,Math.Min(n-1,index+r.Next(-7,8)))];
                    Dot(g,Color.FromArgb(value*r.Next(17,74)/100,ink),p.X,p.Y+r.NextDouble()*6-2,r.NextDouble()*1.7+.3);
                }
            }
        }

        private void Pine(Graphics g, Random r, int x, int y, double scale)
        {
            GraphicsState state = g.Save();
            g.TranslateTransform(x,y);
            g.ScaleTransform((float)scale,(float)scale);
            Color dark = Ink(0x283b3b,0xc6d6d3,122);
            InkStroke(g,dark,new[]{Pt(2,5),Pt(-3,-9),Pt(-10,-16),Pt(-13,-31),Pt(-18,-35),Pt(-20,-48)},
                       new float[]{3.5f,2.9f,2.3f,2,1.4f,.4f});
            PointF[] forks={Pt(-5,-15),Pt(-12,-26),Pt(-14,-33),Pt(-19,-40),Pt(-19,-46)};
            PointF[] ends={Pt(-38,-24),Pt(5,-34),Pt(-40,-36),Pt(-4,-47),Pt(-26,-52)};
            for(int i=0;i<forks.Length;i++) {
                PointF a=forks[i], b=ends[i];
                Stroke(g,dark,1.2f,a,Pt(a.X-(a.X-b.X)*.3,a.Y-5),Pt(b.X,b.Y+9),b);
                for(int j=0;j<70;++j) {
                    double u = 2*r.NextDouble()-1;
                    double cx = b.X + u*15, cy = b.Y-6*(1-u*u)+4*r.NextDouble();
                    Stroke(g,Color.FromArgb(r.Next(38,104),dark),.9f,Pt(cx,cy+1),Pt(cx+u*3,cy-1-r.NextDouble()*3));
                }
            }
            g.Restore(state);
        }

        private void MakeMountains()
        {
            Plate(delegate(Graphics g) {
                if (Echo) {
                    Ridge(g,251,36,260,Pt(55,232),Pt(140,197),Pt(160,201),Pt(193,159),Pt(219,178),Pt(279,119),Pt(300,165),Pt(371,107));
                    Ridge(g,116,56,291,Pt(123,275),Pt(198,246),Pt(241,189),Pt(266,207),Pt(303,169),Pt(354,218),Pt(380,190));
                } else {
                    Ridge(g,95,39,236,Pt(-4,214),Pt(49,168),Pt(71,174),Pt(109,119),Pt(126,139),Pt(168,91),Pt(176,91),Pt(189,112),Pt(202,98),
                          Pt(246,129),Pt(278,110),Pt(329,62),Pt(352,87),Pt(385,53));
                    Ridge(g,67,60,277,Pt(29,247),Pt(86,211),Pt(142,178),Pt(172,192),Pt(207,145),Pt(228,128),Pt(239,153),
                          Pt(274,85),Pt(286,83),Pt(305,119),Pt(321,111),Pt(380,174));
                }
            });
            Silhouette(delegate(Graphics g) {
                using (Brush fog = new SolidBrush(Color.White)) {
                    g.FillEllipse(fog,19,175,238,21);
                    g.FillEllipse(fog,116,197,245,16);
                    g.FillEllipse(fog,110,248,169,13);
                }
            },8,Dark?Rgb(0x38454f):Rgb(0xfffbef),86);
            Plate(delegate(Graphics g) {
                if(Echo) {
                    Ridge(g,72,91,307,Pt(189,302),Pt(259,272),Pt(281,275),Pt(310,229),Pt(348,214),Pt(382,190));
                    Pine(g,new Random(6),329,235,.62);
                } else {
                    Ridge(g,4,86,316,Pt(75,290),Pt(161,234),Pt(189,219),Pt(206,224),Pt(235,185),Pt(275,211),
                          Pt(312,155),Pt(330,165),Pt(354,130),Pt(372,166));
                    Ridge(g,54,108,350,Pt(123,327),Pt(178,306),Pt(199,308),Pt(222,275),Pt(248,279),
                          Pt(285,246),Pt(314,235),Pt(349,184),Pt(382,174));
                    Random pine=new Random(59);
                    Pine(g,pine,292,248,1.1); Pine(g,pine,317,250,.66); Pine(g,pine,246,285,.64);
                    Pine(g,pine,222,279,.41); Pine(g,pine,340,215,.73);
                    for (int j=0;j<26;j++) {
                        float x=pine.Next(75,294), y=pine.Next(318,357);
                        Stroke(g,Ink(0x556364,0xaabbbe,pine.Next(9,33)),.8f,Pt(x,y),Pt(x+pine.Next(11,53),y-1));
                    }
                }
            });
        }

        private void MountainMist(Frame g,double t)
        {
            Lay(g,0,0,0,0,0,0);
            Lay(g,1,(Echo?-1:1)*27*Wave(t,49,.4),5*Wave(t,31,1.9),.64*Wave(t,45,1),170,201,erase:true);
            Lay(g,2,0,0,0,0,0);
        }

        private void Birds(Graphics g,double t,double view)
        {
            // Same two birds appear over the other bank after crossing unpainted space.
            double u=(t+7)%98-(Echo?59:0);
            if(u<0 || u>24) return;
            double f=u/24;
            for(int j=0;j<2;j++) {
                double x=198-145*f + j*19, y=121-64*f+5*Math.Sin(Tau*f) + j*9;
                if(Echo) {
                    x=Width-view*(.88-.56*f)-j*Math.Min(16,.10*view);
                    y=58+36*f+4*Math.Sin(Tau*f)+j*8;
                }
                double span=(Echo?4.6:5.6)-j*1.3;
                double wing=2.3+1.54*Wave(t+j*.83,4.1,0);
                Color color=Ink(0x394444,0xf1e6cf,(int)(139*Pulse(f,.01,.18,.78,.99)));
                Stroke(g,color,1.15f,Pt(x-span,y-wing),Pt(x-1.3,y),Pt(x,y+.5),Pt(x+span,y-wing*.85));
            }
        }

        private void Reed(Graphics g, int x, int y, int dir, float length, float width, Color tint)
        {
            InkStroke(g,tint,new[]{Pt(x,y),Pt(x+dir*.16*length,y-.22*length),
                      Pt(x+dir*.35*length,y-.42*length),Pt(x+dir*.61*length,y-.62*length),
                      Pt(x+dir*.95*length,y-.70*length)},new float[]{1,width*.6f,width,width*.57f,.15f});
        }

        private void Lotus(Graphics g, int x, int y, float scale, float tilt, int seed)
        {
            Random r=new Random(seed);
            GraphicsState state=g.Save();
            g.TranslateTransform(x,y); g.RotateTransform(tilt); g.ScaleTransform(scale,scale);
            PointF[] edge=new PointF[129];
            for(int i=0;i<edge.Length;i++) {
                double t=.97+i/128.0*(Tau-.30);
                double rad=1+.07*Math.Sin(5*t)+.05*Math.Sin(11*t)+r.NextDouble()*.028;
                edge[i]=Pt(99*rad*Math.Cos(t),43*rad*Math.Sin(t)+4*Math.Sin(4*t));
            }
            var center=Pt(2,5);
            Color tone=Ink(0x3d6357,0x9ecfc0,74);
            for(int k=0;k<16;k++) {
                PointF[] wedge=new PointF[10];
                Array.Copy(edge,8*k,wedge,1,9);
                wedge[0]=center;
                using (Brush b=new LinearGradientBrush(center,edge[k*8+4],Color.FromArgb(47,tone),
                    Color.FromArgb(r.Next(69,120),tone))) g.FillPolygon(b,wedge);
                PointF rim = edge[k*8];
                PointF mid = Pt(.56*rim.X+.44*center.X,.47*rim.Y+.53*center.Y);
                Stroke(g,Color.FromArgb(54,tone),.86f,center,Pt(mid.X+2,mid.Y-2),mid,rim);
                Stroke(g,Ink(0xf7ebd8,0xeee3d3,69),.95f,Pt(center.X+1,center.Y),Pt(mid.X+2,mid.Y),Pt(rim.X+1,rim.Y));
                if (k%2==0) Stroke(g,Color.FromArgb(43,tone),.62f,mid,Pt(rim.X*.84+edge[k*8+3].X*.16,rim.Y));
            }
            using (Pen pen=new Pen(Color.FromArgb(56,tone),1.05f)) g.DrawLines(pen,edge);
            for (int j=0;j<290;j++) {
                PointF e=edge[r.Next(edge.Length)];
                double frac=r.NextDouble();
                Dot(g,Color.FromArgb(r.Next(4,17),tone),center.X+(e.X-center.X)*frac,
                    center.Y+(e.Y-center.Y)*frac,r.NextDouble()*3+.3);
            }
            Dot(g,Ink(0x394f48,0xdce1cc,80),2,5,2.9);
            g.Restore(state);
        }

        private void MakeRain()
        {
            Plate(delegate(Graphics g) {
                Color reed=Ink(0x647e6c,0xaec6bc,60);
                if (Echo) {
                    Reed(g,360,295,-1,180,6,reed); Reed(g,353,289,-1,130,8,reed);
                    Reed(g,346,297,-1,91,6,reed);
                    Stroke(g,reed,1.65f,Pt(359,300),Pt(328,251),Pt(266,155),Pt(243,100));
                    InkStroke(g,reed,new[]{Pt(242,101),Pt(238,92),Pt(235,85),Pt(231,76)},new float[]{3,8,8,1});
                } else {
                    Stroke(g,reed,1.35f,Pt(330,286),Pt(310,238),Pt(334,98),Pt(259,39));
                    Reed(g,363,280,-1,161,5,reed); Reed(g,373,273,-1,119,8,reed);
                    Lotus(g,322,100,.63f,14,181);
                    Stroke(g,reed,2.35f,Pt(247,154),Pt(294,204),Pt(281,250),Pt(304,285));
                }
            });
            // A few horizontal strokes settle the stems at water level.
            Plate(delegate(Graphics g) {
                Random rng=new Random(467);
                for(int i=0;i<16;i++) {
                    int x=rng.Next(246,338), y=rng.Next(279,300);
                    Stroke(g,Ink(0x4b706b,0x84adbd,rng.Next(12,31)),.72f,Pt(x,y),Pt(x+rng.Next(12,62),y-.61));
                }
                if(!Echo) Lotus(g,243,150,1.08f,-11,73);
                else Lotus(g,363,221,.58f,-12,83);
            });
        }

        private double Tilt(double t) { return 1.28*Wave(t,13.4,.8) + .68*Wave(t,8.3,-.6); }

        private void LotusWind(Frame g,double t)
        {
            Lay(g,0,0,0,1.5*Wave(t,16.3,.4),342,280);
            Lay(g,1,0,0,Tilt(t),243,150);
        }

        private void Drop(Graphics g,double time,double span)
        {
            double u=(time+(Echo?12.1:7.25))%26;
            if (!Echo && u<8.4) {
                double q=Ease((u-1.3)/6.3), drop=Math.Max(0,(u-7.6)/.8);
                double x=224-88*q;
                double y=161+10*q+110*drop*drop + (x-243)*Math.Sin(Tilt(time)*Math.PI/180);
                double size=3.1*Ease(u/1.8)+.4;
                Dot(g,Ink(0x416c72,0xaad1e1,112),x,y,size);
                Dot(g,Color.FromArgb(187,252,249,232),x-.75,y-.9,size*.54);
            }
            for (int j=0;j<3;j++) {
                double f=(u-8.38-.93*j)/6.3;
                if(f<0 || f>1) continue;
                double x=Echo?Width-.45*span:136, y=Echo?311:281;
                double r=(Echo?Math.Min(.29*span,48):86)*(1-Math.Pow(1-f,2.3))+1;
                int a=(int)(121*Pulse(f,0,.12,.25,1)*(1-.17*j));
                RectangleF oval=new RectangleF((float)(x-r),(float)(y-r*.181),(float)(r*2),(float)(r*.362));
                using(Pen p=new Pen(Ink(0x4b7780,0xbacfd8,a),1.32f)) {
                    g.DrawArc(p,oval,1.6f+j*.78f,174-j*.76f);
                    g.DrawArc(p,oval,183.2f+j*.8f,172.3f-j*1.1f);
                }
            }
        }
    }
}
