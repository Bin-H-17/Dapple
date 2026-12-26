using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace MarginScenes
{
    internal sealed partial class Garden
    {
        // A pair of screens. The stem on one side rises; the other is pulled
        // down by the weight of the flowers. The bare paper stands in for a trellis.
        private void VineLeaf(Graphics g, float x, float y, float angle, float length, float breadth, int alphaValue)
        {
            GraphicsState state=g.Save();
            g.TranslateTransform(x,y);
            g.RotateTransform(angle);
            g.ScaleTransform(breadth/50f,length/50f);
            Color ink=Ink(0x486946,0x97ac84,alphaValue);
            using(GraphicsPath p=new GraphicsPath())
            using(Brush b=new LinearGradientBrush(Pt(2,-9),Pt(-5,50),ink,
                      Ink(0x718a53,0xb2c392,(int)(.72*alphaValue)))) {
                p.AddBezier(0,0,-9,-10,-20,-7,-25,6);
                p.AddBezier(-25,6,-28,11,-25,16,-30,19);
                p.AddBezier(-30,19,-19,22,-12,17,-10,20);
                p.AddBezier(-10,20,-11,32,-3,39,-2,50);
                p.AddBezier(-2,50,4,44,13,32,11,18);
                p.AddBezier(11,18,20,21,22,14,28,15);
                p.AddBezier(28,15,21,10,24,2,17,-2);
                p.AddBezier(17,-2,11,-7,4,-7,0,0);
                g.FillPath(b,p);
            }
            Color vein=Ink(0xf3e5b7,0x33453a,79);
            Stroke(g,vein,.84f,Pt(0,0),Pt(4,8),Pt(1,21),Pt(-2,44));
            Stroke(g,vein,.62f,Pt(0,0),Pt(-14,11),Pt(-17,12),Pt(-25,17));
            Stroke(g,vein,.62f,Pt(0,0),Pt(6,7),Pt(14,6),Pt(22,12));
            g.Restore(state);
        }

        private void Trumpet(Graphics g, float x,float y, float radius, float tilt, float turn, int seed)
        {
            Random r=new Random(seed);
            GraphicsState st=g.Save();
            g.TranslateTransform(x,y); g.RotateTransform(tilt); g.ScaleTransform(radius/27f,radius*turn/27f);
            PointF[] rim=new PointF[80];
            double start=seed*.82;
            for(int i=0;i<rim.Length;i++) {
                double a=i*Tau/rim.Length+start;
                double v=27-1.28*Math.Cos(5*(a-start))+.41*Math.Sin(11*a)+.3*r.NextDouble();
                rim[i]=Pt(v*Math.Cos(a),v*Math.Sin(a));
            }
            using(GraphicsPath path=new GraphicsPath()) {
                path.AddClosedCurve(rim,.45f);
                using(PathGradientBrush fill=new PathGradientBrush(path)) {
                    fill.CenterPoint=Pt(-2,3);
                    fill.InterpolationColors=new ColorBlend{
                        Colors=new[]{Ink(0x283969,0x859fc5,136),Ink(0x3b5a89,0x829ac2,112),
                             Ink(0x5477a1,0x9cbfe1,114),Ink(0xfff1ce,0xebe2c6,169)},
                        Positions=new float[]{0,.24f,.66f,1}
                    };
                    g.FillPath(fill,path);
                }
                using(Pen edge=new Pen(Ink(0x324975,0xa7bae0,86),.7f)) g.DrawPath(edge,path);
            }
            for(int k=0;k<5;++k) {
                double a=start+k*Tau/5;
                InkStroke(g,Ink(0xfff2ce,0xe7f0eb,153),
                   new[]{Pt(-2,3),Pt(6*Math.Cos(a)-1,6*Math.Sin(a)+2),
                         Pt(14*Math.Cos(a-.04),14*Math.Sin(a-.04)),Pt(25*Math.Cos(a),25*Math.Sin(a))},
                   new float[]{5,3.5f,1.2f,.13f});
                for(int j=0;j<4;j++) {
                    double b=a+.18+j*.21;
                    Stroke(g, Ink(0x274376,0xd6e8ea,32),.38f,Pt(5*Math.Cos(b)-2,5*Math.Sin(b)+3),
                           Pt(24*Math.Cos(b-.04),24*Math.Sin(b-.04)));
                }
            }
            Dot(g,Ink(0xfef8df,0xfdeaba,223),-2,3,3.7);
            Dot(g,Ink(0xab9066,0xf3ca7e,183),-2,3,1.3);
            g.Restore(st);
        }

        private void MakeGlory()
        {
            Plate(delegate(Graphics g) {
                Color stem=Ink(0x66673a,0xbcba8a,101);
                if(Echo) {
                    Stroke(g,stem,2.1f,Pt(372,24),Pt(219,31),Pt(316,152),Pt(221,212));
                    Stroke(g,stem,1.4f,Pt(286,65),Pt(307,120),Pt(236,87),Pt(208,165));
                    Stroke(g,stem,1.1f,Pt(272,140),Pt(227,187),Pt(323,180),Pt(287,293));
                    VineLeaf(g,311,41,-36,53,41,83);
                    VineLeaf(g,279,85,56,59,51,106);
                    VineLeaf(g,272,146,-47,55,41,102);
                    VineLeaf(g,229,201,4,51,38,83);
                    VineLeaf(g,293,250,19,34,24,75);
                    Trumpet(g,251,57,21,-22,.94f,82);
                    Trumpet(g,214,162,23,-42,.68f,90);
                    Trumpet(g,294,209,17,12,.84f,52);
                } else {
                    Stroke(g,stem,2.3f,Pt(377,344),Pt(269,344),Pt(324,202),Pt(243,191));
                    Stroke(g,stem,1.7f,Pt(243,191),Pt(171,175),Pt(242,91),Pt(144,58));
                    Stroke(g,stem,1.9f,Pt(356,344),Pt(351,296),Pt(284,264),Pt(315,159));
                    Stroke(g,stem,1.4f,Pt(316,160),Pt(335,100),Pt(249,108),Pt(293,37));
                    Stroke(g,stem,1.2f,Pt(294,254),Pt(246,227),Pt(202,314),Pt(159,264));
                    Stroke(g,stem,1.3f,Pt(241,190),Pt(184,179),Pt(175,240),Pt(110,185));
                    Stroke(g,stem,.91f,Pt(144,58),Pt(112,45),Pt(103,67),Pt(122,68));
                    Stroke(g,stem,1.1f,Pt(109,185),Pt(63,140),Pt(68,215),Pt(90,188));
                    VineLeaf(g,327,304,46,66,50,98);
                    VineLeaf(g,305,268,-68,48,37,109);
                    VineLeaf(g,272,214,53,63,50,98);
                    VineLeaf(g,207,270,27,47,34,88);
                    VineLeaf(g,206,187,80,55,46,86);
                    VineLeaf(g,200,146,-62,63,39,111);
                    VineLeaf(g,196,110,61,46,30,90);
                    VineLeaf(g,160,66,-41,33,22,84);
                    VineLeaf(g,315,168,-38,59,51,94);
                    VineLeaf(g,294,111,26,52,47,123);
                    VineLeaf(g,278,74,-70,54,45,90);
                    VineLeaf(g,290,40,41,33,21,83);
                    VineLeaf(g,131,198,33,32,25,82);
                    Trumpet(g,215,108,31,-30,.94f,17);
                    Trumpet(g,315,144,24,32,.72f,1);
                    Trumpet(g,149,211,23,25,.67f,19);
                    Trumpet(g,291,203,31,9,.87f,20);
                    Trumpet(g,174,267,17,-30,.84f,5);
                    Trumpet(g,263,281,22,22,.92f,3);
                    Trumpet(g,319,300,17,35,.62f,2);
                }
            });
            Plate(delegate(Graphics g) {
                Color stem=Ink(0x566341,0x989c6e,77);
                if(Echo) {
                    Stroke(g,stem,1.3f,Pt(294,56),Pt(327,121),Pt(341,142),Pt(318,203));
                    VineLeaf(g,326,129,15,41,34,90);
                    Trumpet(g,322,100,17,14,.68f,15);
                } else {
                    Stroke(g,stem,1.3f,Pt(305,279),Pt(247,291),Pt(210,196),Pt(166,156));
                    VineLeaf(g,243,252,75,47,38,107);
                    VineLeaf(g,202,189,-18,41,37,118);
                    Trumpet(g,161,148,22,-36,.79f,32);
                    Trumpet(g,223,222,26,29,.97f,22);
                }
            });
        }

        private void Climb(Frame g,double t)
        {
            double wind=Sway*(1.35*Wave(t,19,1.24)+.46*Wave(t,10,.5));
            Lay(g,0,0,0,wind,Echo?345:340,Echo?30:336);
            Lay(g,1,0,0,wind+Sway*.85*Wave(t,14,.93),Echo?294:305,Echo?56:279);
        }

        // Tohaku's sparse grove. Broken bundles of strokes make the needles.
        // Separate washes pass between trees, so the trees never slide on the page.
        private void ForestTree(Graphics g,int rootX,int rootY,float scale,float lean,int weight,int seed)
        {
            Random rnd=new Random(seed);
            GraphicsState st=g.Save();
            g.TranslateTransform(rootX,rootY);
            g.ScaleTransform(scale,scale);
            g.RotateTransform(lean);
            Color bark=Ink(0x2f3b3b,0xbcc8c5,weight);
            PointF[] stem={Pt(0,0),Pt(4,-46),Pt(-2,-98),Pt(4,-133),Pt(6,-161),
                           Pt(1,-191),Pt(6,-208),Pt(4,-221),Pt(14,-239)};
            InkStroke(g,bark,stem,new float[]{10,9,7.5f,6.8f,6.1f,4.2f,3,2,1.3f});
            for(int k=1;k<stem.Length;++k) {
                PointF a=stem[k-1],b=stem[k];
                for(int j=0;j<13;j++) {
                    double x=(rnd.NextDouble()-.5)*(12-k);
                    double u=rnd.NextDouble();
                    Stroke(g,Ink(0x272d2f,0xdbe1e0,weight/2),.55f,
                           Pt(a.X+x,a.Y+rnd.Next(3)),Pt(a.X+x+u*(b.X-a.X)+rnd.NextDouble()-.5,a.Y+u*(b.Y-a.Y)));
                }
            }
            for(int k=0;k<12;++k) {
                int sign=(k%2==0)?-1:1;
                double y=-89-13*k+rnd.Next(-6,5), x=k<4?1:k<10?4:10;
                if(k<10 && rnd.Next(8)==1) continue;
                double reach=(1-k*.046)*(32+44*rnd.NextDouble());
                double endY=y-12+rnd.Next(-12,18), endX=x+sign*reach;
                InkStroke(g,Color.FromArgb((int)(weight*.86),bark),new[]{
                    Pt(x,y),Pt(x+sign*reach*.21,y-12),Pt(x+sign*reach*.55,endY-4),Pt(endX,endY)},
                    new float[]{3.4f,2.4f,1.51f,.3f});
                for(int cluster=0;cluster<4;cluster++) {
                    double f=.31+.224*cluster;
                    double cx=x+f*(endX-x),cy=y+(endY-y)*f-rnd.Next(5,14);
                    for(int j=0;j<33;j++) {
                        double spread=(rnd.NextDouble()-.46)*2;
                        double ax=cx+spread*13, ay=cy+Math.Abs(spread)*7+4*rnd.NextDouble();
                        double len=(.38+rnd.NextDouble())*(17-.5*k);
                        double diagonal=sign*(.32+spread*.84+rnd.NextDouble()*.54);
                        Color ink=Color.FromArgb((int)(weight*(.25+.74*rnd.NextDouble())),bark);
                        InkStroke(g,ink,new[]{Pt(ax,ay),Pt(ax+len*diagonal*.56,ay-len*.37),
                                    Pt(ax+len*diagonal,ay-len*(1-.34*Math.Abs(spread)))},
                                    new float[]{.51f,(float)(.56+rnd.NextDouble()*1.25),.08f});
                    }
                }
            }
            g.Restore(st);
        }

        private void MistBank(Graphics g, int seed, int floor, int radius)
        {
            Random r=new Random(seed);
            using(Brush b=new SolidBrush(Color.White))
                for(int i=0;i<19;i++) {
                    int x=r.Next(-52,366),y=floor+r.Next(-radius,radius);
                    g.FillEllipse(b,x-69,y-radius/2,r.Next(91,183),r.Next(radius/2,radius*2));
                }
        }

        private void MakeGrove()
        {
            Silhouette(delegate(Graphics g) {
                if(Echo) {
                    ForestTree(g,211,266,.72f,-17,131,5);
                    ForestTree(g,254,280,.8f,-4,168,23);
                    ForestTree(g,296,265,.68f,12,177,63);
                } else {
                    ForestTree(g,104,279,.51f,-3,142,34);
                    ForestTree(g,202,278,.74f,12,141,16);
                    ForestTree(g,248,301,.67f,-7,148,41);
                }
            },2,Dark?Rgb(0xbac7bd):Rgb(0x596361),69);
            Plate(delegate(Graphics g) {
                if(Echo) {
                    ForestTree(g,327,334,1.06f,-9,79,71);
                    ForestTree(g,355,323,.87f,11,54,40);
                } else {
                    ForestTree(g,166,321,.86f,-9,54,21);
                    ForestTree(g,259,316,1.06f,12,63,70);
                }
            });
            Color mist=Dark?Rgb(0x1f252a):Rgb(0xfaf4e5);
            Silhouette(delegate(Graphics g) {
                MistBank(g,Echo?22:31,244,30);
                MistBank(g,Echo?8:45,143,16);
            },14,mist,157);
            Plate(delegate(Graphics g) {
                if(Echo) ForestTree(g,370,359,1,-5,72,96);
                else {
                    ForestTree(g,308,352,1.21f,-14,93,11);
                    ForestTree(g,333,343,1.03f,7,74,9);
                }
            });
            Silhouette(delegate(Graphics g) {
                MistBank(g,Echo?12:4,319,35);
                MistBank(g,Echo?11:75,195,11);
            },12,mist,135);
            // Barely broken strokes dissolve where the lower mist would collect.
            // Erase pigment instead of imposing our own paper colour on the window.
            foreach(int index in new[]{0,1,3}) {
                int[] px=plates[index];
                int bottom=index==0?258:index==1?302:336;
                for(int x=0;x<W;x++) {
                    double low=bottom+4*Math.Sin(x*.08)+4*Math.Cos(x*.031);
                    for(int y=Pad+bottom-115;y<H;y++) {
                        uint p=(uint)px[y*W+x], f=(uint)(256*Ease((low+Pad-y)/100));
                        uint rb=(((p&0x00ff00ff)*f+0x00800080)>>8)&0x00ff00ff;
                        uint ga=((((p>>8)&0x00ff00ff)*f+0x00800080)&0xff00ff00);
                        px[y*W+x]=(int)(rb|ga);
                    }
                }
            }
        }

        private void Fog(Frame g,double time)
        {
            double u=time-(Echo?1.75:0);
            double s=Echo?-1:1;
            Lay(g,0,0,0,0,0,0);
            Lay(g,1,0,0,0,0,0);
            Lay(g,2,24*Wave(u,48,.52)*s,12*Wave(u,63,1.8),.8*Wave(u,58,.2)*s,238,205,erase:true);
            Lay(g,3,0,0,0,0,0);
            Lay(g,4,21*Wave(u,36,.44)*s,6.5*Wave(u,39,.12),1.7*Wave(u,47,.3)*s,272,246,erase:true);
        }

        // A pond without a horizon. Small, broken strokes catch two different
        // currents. The flowers float much more slowly than their reflections.
        private void PaintMark(Graphics g,Color c,double x,double y,double dx,double dy,double size)
        {
            InkStroke(g,c,new[]{Pt(x,y),Pt(x+dx*.27,y+dy*.33-.62),Pt(x+dx*.69,y+dy*.71+.53),Pt(x+dx,y+dy)},
                     new float[]{.32f,(float)size,(float)(.73*size),.12f});
        }

        private void PadAndLily(Graphics g, int x,int y,double scale,bool open,int seed)
        {
            Random r=new Random(seed);
            GraphicsState st=g.Save();
            g.TranslateTransform(x,y);
            g.ScaleTransform((float)scale,(float)scale);
            for(int layer=0;layer<3;layer++) {
                int u=layer==0?0:layer==1?r.Next(31,58):r.Next(-34,-12);
                int v=layer==0?0:layer==1?12:24;
                float w=layer==0?40:r.Next(13,32),h=w*.35f;
                using(Brush shadow=new SolidBrush(Ink(0x385d5f,0x7f9d9e,72)))
                    g.FillEllipse(shadow,u-w,v-h+5,2*w,h*2);
                using(Brush pigment=new LinearGradientBrush(Pt(u,v-h),Pt(u,v+h),
                        Ink(0x4f8676,0x649f91,113),Ink(0xa6ae5e,0xbac470,119))) {
                    g.FillPie(pigment,u-w,v-h,2*w,2*h,48+r.Next(120),337);
                }
                for(int j=0;j<30;j++) {
                    double alpha=Tau*r.NextDouble(),f=r.NextDouble();
                    double px=u+w*f*Math.Cos(alpha),py=v+h*f*Math.Sin(alpha);
                    PaintMark(g,Ink(j%3==0?0xe0cf76:0x377465,j%3==0?0xe3d288:0x76bcb8,r.Next(33,78)),
                             px-7,py,r.Next(9,23),r.Next(-3,3),1+r.NextDouble()*2.1);
                }
            }
            if(open) {
                for(int k=0;k<17;k++) {
                    double angle=(k-8)*.172+r.NextDouble()*.13,len=14+12*r.NextDouble();
                    double dx=Math.Sin(angle)*len,dy=-Math.Cos(angle)*len;
                    InkStroke(g,Ink(k%2==0?0xc45571:0xe18098,0xe77992,r.Next(124,195)),
                              new[]{Pt(0,-3),Pt(.36*dx,.5*dy-4),Pt(dx,dy-2)},
                              new float[]{2,6.3f,.18f});
                    PaintMark(g,Ink(0xffe7d6,0xffebca,181),.5*dx,.6*dy-2,.58*dx,.45*dy,3.69);
                }
                for(int j=0;j<22;j++) {
                    double dx=r.Next(-12,14),dy=r.Next(-9,-3);
                    PaintMark(g,Ink(j%2==0?0xffefdb:0xce762f,0xfece73,169),dx,dy,-dx/3,r.Next(-6,1),2.6);
                }
            }
            g.Restore(st);
        }

        private void MakePond()
        {
            int[] tones={0x48747b,0x3e6780,0x74957a,0x7898a2,0x67729f,0x9e80a0,0xf6d49e,0xfff7ce};
            int[] dusk={0x709899,0x80a2ab,0x89bd9b,0x6e9abd,0x9f9fc6,0xbc8fb7,0xe9c690,0xece5be};
            Silhouette(delegate(Graphics g) {
                using(Brush b=new SolidBrush(Color.White)) {
                    g.FillEllipse(b,74,119,329,174);
                    g.FillEllipse(b,181,63,239,260);
                }
            },25,Dark?Rgb(0x698f9f):Rgb(0x74989f),32);
            for(int layer=0;layer<2;layer++) {
                int field=layer;
                Plate(delegate(Graphics g) {
                    Random r=new Random(120+field+(Echo?87:0));
                    for(int i=0;i<(field==0?1400:780);i++) {
                        double x=r.Next(20,381),y=r.Next(40,352);
                        double opacity=Ease((x-13)/213)*Ease((y-40)/92)*Ease((354-y)/86);
                        if(opacity<.01) continue;
                        double v=Math.Sin(x*.046+y*.018)+.6*Math.Cos(x*.029-y*.031)+.4*Wave(y,70,.35);
                        int key=Math.Max(0,Math.Min(7,(int)(2.65+1.67*v+r.NextDouble()*1.7)));
                        if(r.Next(10)==0) key=r.Next(8);
                        Color c=Ink(tones[key],dusk[key],(int)(r.Next(13,53)*opacity));
                        if(field==0) PaintMark(g,c,x,y,-6+16*r.NextDouble(),r.Next(-18,-3),r.Next(3,12));
                        else PaintMark(g,c,x,y,r.Next(8,39),r.Next(-2,3),r.Next(2,7));
                    }
                });
            }
            Plate(delegate(Graphics g) {
                if(Echo) {
                    PadAndLily(g,317,162,.68,true,99);
                    PadAndLily(g,231,199,.48,false,92);
                    PadAndLily(g,356,269,.78,false,12);
                } else {
                    PadAndLily(g,188,146,.62,false,10);
                    PadAndLily(g,307,157,.63,true,55);
                    PadAndLily(g,276,222,.7,false,21);
                    PadAndLily(g,99,212,.56,false,33);
                    PadAndLily(g,183,248,1.08,true,41);
                    PadAndLily(g,281,292,.82,true,39);
                    PadAndLily(g,349,255,.67,false,37);
                }
            });
        }

        private void PondWind(Frame g, double t)
        {
            double s=Echo?-1:1;
            Lay(g,0,0,0,0,0,0);
            Lay(g,1,2.8*s*Wave(t,38,.63),3.1*Wave(t,21,.51),.61*s*Wave(t,31,1.1),256,155);
            Lay(g,2,6.8*s*Wave(t,18,.7),1.85*Wave(t,13,1.7),.35*s*Wave(t,17,.5),256,206);
            Lay(g,3,1.2*s*Wave(t,26,.42),1.63*Wave(t,11,.71),.45*s*Wave(t,16,1.5),296,224);
        }
    }
}
