using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace MarginScenes
{
    // A clock and a per-run seed are sufficient to reconstruct this patch of sky.
    // No weather requests, coordinates, old gusts or frames are needed.
    internal struct Sky
    {
        private readonly int seed;
        private readonly double length;
        internal readonly double Shear;
        internal double Stretch { get { return 1+length; } }

        internal Sky(int seed,double localHours)
        {
            this.seed=seed;
            // An illustrative day. Clamp grazing light instead of letting shadows
            // grow without bound. Midnight meets the next day continuously.
            double angle=(localHours-12)*Math.PI/12;
            double height=Math.Max(0,Math.Cos(angle));
            length=.116-.216*height*height;
            Shear=-.10*Math.Sin(angle);
        }

        internal bool Same(Sky other)
        {
            return seed==other.seed && length==other.length && Shear==other.Shear;
        }

        // Mix the cell number into four deterministic variations. At most two
        // gusts can overlap since a gust always ends in less than one cell.
        private double Pulse(long cell,double local)
        {
            uint v;
            unchecked {
                v=(uint)cell*1664525u+((uint)seed+52u)*22695477u+1013904223u+(uint)(cell>>32)*69069u;
                v=(v^(v>>15))*0x45d9f3bu;
                v=(v^(v>>16))*0x27d4eb2du;
                v^=v>>15;
            }
            if((v&255)>=120) return 0;
            double start=((v>>8)&255)*(12.0/256);
            double duration=6.7+4.8*((v>>16)&255)/255;
            double strength=.62+.38*(v>>24)/255;
            double u=(local-start)/duration;
            if(u<=0 || u>=1) return 0;
            return strength*Garden.Ease(u/.34)*Garden.Ease((1-u)/.66);
        }

        internal double Gust(double seconds)
        {
            long cell=(long)Math.Floor(seconds/12);
            double local=seconds-12.0*cell;
            double a=Pulse(cell,local), b=Pulse(cell-1,local+12);
            return .035+.965*(a+b-a*b);
        }

        internal bool Quiet(double seconds)
        {
            // Wake early for the next gust. The far side also needs time to settle.
            return Gust(seconds)<.08 && Gust(seconds-1)<.08 && Gust(seconds+.55)<.08;
        }
    }

    // A projected canopy. This surface never contains pixels from a client window.
    // Three light paths, with different amounts of penumbra, cover one continuous span.
    internal sealed class Canopy : IDisposable
    {
        private const int Step = 4, Precision = 64, Hz = 4;
        private readonly int width, height, w, h;
        private readonly Bitmap sheet;
        private readonly Graphics ink;
        private readonly SolidBrush leafInk = new SolidBrush(Color.White);
        private readonly GraphicsPath shape = new GraphicsPath();
        private readonly int[] field, scratch, edge, working, scan, pixels;
        private readonly int[] palette = new int[256];
        private readonly Sparrow guest;
        private struct Landing { internal PointF point, tangent; }
        private Landing[] sitesPrev=new Landing[BirdVisit.Branches];
        private Landing[] sitesA=new Landing[BirdVisit.Branches], sitesB=new Landing[BirdVisit.Branches];
        internal PointF Perch { get; private set; }
        private int[] prev, a, b;
        private long epoch = -1;
        private Sky sky;
        private double amplitude, time, gustRight, gustLeft;
        private double Pressure(double x)
        {
            return gustLeft+(gustRight-gustLeft)*Garden.Ease(x/960);
        }
        private bool night;
        private readonly double sx, sy, scale;

        internal readonly int ReadingEnd;

        public Canopy(int width, int height, int readingEnd)
        {
            this.width = width; this.height = height; ReadingEnd = readingEnd;
            double transition = Math.Max(.735, (readingEnd+Step)/(double)width);
            w = (width + Step - 1) / Step + 1; h = (height + Step - 1) / Step + 1;
            sx = (w-1)/960.0; sy = (h-1)/416.0;
            scale = Math.Min(sx*1.20,sy*1.12);
            prev = new int[w*h]; a = new int[w*h]; b = new int[w*h]; working = new int[w*h];
            field = new int[w*h]; scratch = new int[w*h]; edge = new int[w*h];
            scan = new int[w]; pixels = new int[width*Math.Min(height,24)];
            for(int y=0;y<h;y++) for(int x=0;x<w;x++) {
                double u=x/(w-1.0), v=y/(h-1.0);
                // A continuous roll-off, never a rectangular boundary at the text column.
                double right = Garden.Ease((u-transition)/.176);
                double rim = Garden.Ease(u/.16)*Garden.Ease((1-u)/(.092+.032*Math.Sin(18*v)))
                           * Garden.Ease(v/(.115+.063*Math.Cos(26*u)))*Garden.Ease((1-v)/.236);
                if(x>=w-2 || y>=h-2) rim=0;
                edge[y*w+x]=(int)Math.Round(Precision*rim*(14+10*right));
            }
            sheet = new Bitmap(w,h,PixelFormat.Format32bppPArgb);
            ink = Graphics.FromImage(sheet);
            ink.SmoothingMode = SmoothingMode.AntiAlias;
            guest=new Sparrow(ink);
            Tints(false);
        }

        private void Tints(bool dark)
        {
            night = dark;
            int r=dark?190:43, g=dark?200:55, blue=dark?185:49;
            for(int i=0;i<palette.Length;i++)
                palette[i]=(i<<24)|(((i*r+127)/255)<<16)|(((i*g+127)/255)<<8)|((i*blue+127)/255);
        }

        // Wind travels right to left. Petioles follow the bending wood, blades lag and roll.
        private PointF Stem(double x,double y,double z)
        {
            double t=time+x*.0029-y*.0024+.43*z;
            double flex=(.28+Math.Max(0,y)/285)*amplitude*z;
            double breath=Pressure(x);
            double dx=breath*(24*Math.Sin(.82*t)+10*Math.Sin(1.49*t+1.2)+11*Math.Sin(.38*t));
            double dy=breath*(7*Math.Sin(.97*t+1.8)+4*Math.Sin(1.6*t))+.14*dx;
            double v=y*sy+dy*flex*scale;
            return new PointF((float)(x*sx+dx*flex*scale+sky.Shear*v),(float)(v*sky.Stretch));
        }

        private Landing Bough(double x0,double y0,double ax,double ay,double bx,double by,
                           double x1,double y1,double size,double z,double perch=-1)
        {
            PointF start=Stem(x0,y0,z), a1=Stem(ax,ay,z), a2=Stem(bx,by,z), end=Stem(x1,y1,z);
            using (Pen p=new Pen(Color.White,(float)(size*scale))) {
                p.StartCap=p.EndCap=LineCap.Round;
                ink.DrawBezier(p,start,a1,a2,end);
            }
            if(perch<0) return new Landing();
            // Evaluate the actual bent cubic, using exactly the controls painted above.
            double u=1-perch, p0=u*u*u, p1=3*u*u*perch, p2=3*u*perch*perch, p3=perch*perch*perch;
            double d0=-3*u*u, d1=3*u*(1-3*perch), d2=3*perch*(2-3*perch), d3=3*perch*perch;
            return new Landing {
                point=new PointF((float)(p0*start.X+p1*a1.X+p2*a2.X+p3*end.X),
                                 (float)(p0*start.Y+p1*a1.Y+p2*a2.Y+p3*end.Y)),
                tangent=new PointF((float)(d0*start.X+d1*a1.X+d2*a2.X+d3*end.X),
                                   (float)(d0*start.Y+d1*a1.Y+d2*a2.Y+d3*end.Y))
            };
        }

        // Angle is measured from the downward vertical. All blades pivot at their own base.
        private void Blade(double x,double y,double angle,double length,double breadth,double fold,double z)
        {
            PointF root=Stem(x,y,z);
            double t=time+x*.0029-y*.0024+.43*z-.44;
            // The leaf's face turns in the same wind that bends its stem. Neighbouring
            // leaves share a gust, but their folds can face opposite sides of the light.
            double gust=amplitude*Pressure(x), bend=Math.Sin(.82*t);
            double flutter=Math.Sin(t*1.51+x*.04+y*.019);
            double lift=gust*(.74*bend+.26*flutter);
            double roll=gust*(.66*bend+.34*Math.Sin(.51*t+x*.014+y*.006));
            double tilt=(fold<0?-1:1)*(.43+.21*Math.Abs(fold))+.65*roll;
            double facing=Math.Cos(tilt);
            leafInk.Color=Color.FromArgb((int)Math.Round(255*(.62+.38*facing*facing)),Color.White);
            double theta=angle*Math.PI/180-.18*lift*z;
            double len=length*scale*(1+.04*lift), span=breadth*scale*(1+lift*.24);
            double c=Math.Cos(theta), s=Math.Sin(theta);
            double curve=fold+.11*lift;
            Func<double,double,PointF> p=delegate(double u,double v) {
                double along=u*len, across=v*span+curve*u*u*len*.33;
                double dy=along*c-across*s;
                return new PointF((float)(root.X+along*s+across*c+sky.Shear*dy),(float)(root.Y+sky.Stretch*dy));
            };
            shape.Reset();
            shape.AddBezier(p(0,0),p(-.08,-.22),p(.16,-.56),p(.42,-.46));
            shape.AddBezier(p(.42,-.46),p(.62,-.43),p(.71,-.10),p(1,0));
            shape.AddBezier(p(1,0),p(.72,.035),p(.55,.56),p(.28,.43+fold*.13));
            shape.AddBezier(p(.28,.43+fold*.13),p(.05,.41),p(-.075,.21),p(0,0));
            ink.FillPath(leafInk,shape);
        }

        private void Distant()
        {
            const double z=.60;
            Blade(864,12,54,155,138,.52,z);
            Blade(734,-40,15,201,144,-.41,z);
            Blade(693,55,-38,194,138,.29,z);
            Blade(967,81,-5,169,121,-.81,z);
            Blade(421,-45,-28,153,116,.64,z);
            Blade(319,24,-50,162,81,-.21,z);
            Blade(473,63,30,99,60,.36,z);
            Blade(238,-31,-14,127,127,.73,z);
            Blade(594,212,8,164,91,-.31,z);
        }

        private void Crossing(Landing[] sites)
        {
            const double z=.94;
            Bough(792,-63,667,-30,551,-20,468,45,13,z);
            sites[1]=Bough(468,45,420,82,367,62,315,112,6.3,z,.74);
            Bough(410,68,386,89,395,112,361,138,4,z);
            Bough(360,86,327,91,313,74,283,68,4,z);
            Blade(283,68,-80,106,64,.35,z);
            Blade(315,112,-47,117,48,.36,z);
            Blade(361,138,-9,90,38,-.73,z);
            Blade(396,78,28,81,41,-.38,z);
            Blade(441,62,-20,78,23,-.55,z);
            Blade(421,65,-111,108,60,.43,z);
            Blade(512,14,32,139,74,.61,z);
            Blade(572,-14,-18,129,38,-.47,z);
            Blade(683,-5,34,152,90,-.92,z);
            Bough(990,-12,881,2,894,61,811,77,9,z);
            Blade(851,54,-22,104,58,.44,z);
            Blade(896,9,23,127,70,-.25,z);
            Blade(913,125,6,74,43,-.57,z);
        }

        private void Near(Landing[] sites)
        {
            const double z=1.13;
            Bough(845,-61,795,42,723,34,680,112,18,z);
            Bough(680,112,644,161,655,222,586,258,9,z);
            sites[2]=Bough(586,258,537,291,542,309,501,338,4,z,.24);
            sites[0]=Bough(650,196,616,174,588,160,539,171,5,z,.44);
            Bough(766,21,777,99,827,126,791,208,7,z);
            Bough(680,112,663,107,641,80,635,53,6,z);
            Blade(631,53,-63,116,48,.53,z);
            Blade(677,111,11,117,63,-.8,z);
            Blade(697,86,51,107,53,-.27,z);
            Blade(717,67,-117,135,74,.82,z);
            Blade(742,45,38,103,47,.05,z);
            Blade(787,73,68,91,37,-.65,z);
            Blade(806,122,49,73,40,-.67,z);
            Blade(791,208,-39,109,38,.7,z);
            sites[3]=Bough(793,164,836,205,857,164,883,202,4,z,.40);
            Blade(836,183,-8,100,50,-.58,z);
            Blade(882,202,-36,82,35,.31,z);
            Blade(883,202,28,89,37,.53,z);
            Blade(858,182,89,96,41,-.57,z);
            Blade(655,180,14,104,48,-.28,z);
            Blade(611,177,-29,87,46,-.33,z);
            Blade(539,171,-72,113,61,-.59,z);
            Blade(540,171,-15,78,34,-.46,z);
            Blade(586,258,-49,115,53,.57,z);
            Blade(587,259,27,88,41,-.33,z);
            Blade(555,289,-8,109,38,.25,z);
            Blade(501,338,-36,71,24,.57,z);
        }

        // Composite the occlusion into a bounded fixed-point mask at quarter resolution.
        // Even three overlapping blades cannot exceed the local ceiling in edge[].
        private void Layer(int[] dest,int radius,int weight,bool bird=false)
        {
            ink.Flush();
            BitmapData data=sheet.LockBits(new Rectangle(0,0,w,h),ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);
            try { Marshal.Copy(data.Scan0,field,0,field.Length); }
            finally { sheet.UnlockBits(data); }
            for(int i=0;i<field.Length;i++) field[i]=(int)((uint)field[i]>>24);
            int r=Math.Max(1,(int)Math.Round(scale*radius));
            for(int pass=0;pass<(bird?2:3);pass++) {
                Garden.Pass(field,scratch,w,h,1,w,r);
                Garden.Pass(scratch,field,h,w,w,1,r);
            }
            for(int i=0;i<field.Length;i++) {
                if(field[i]==0) continue;
                int limit=bird ? Math.Min(edge[i],14*Precision) : edge[i];
                if(limit>dest[i]) dest[i]+=((limit-dest[i])*field[i]*weight+32768)>>16;
            }
        }

        private void Key(int[] dest,long tick,Landing[] sites)
        {
            time=.80*tick/Hz;
            gustRight=sky.Gust(tick/(double)Hz);
            gustLeft=sky.Gust(tick/(double)Hz-.86);
            Array.Clear(dest,0,dest.Length);
            ink.Clear(Color.Transparent); Distant(); Layer(dest,17,83);
            ink.Clear(Color.Transparent); Crossing(sites); Layer(dest,8,182);
            ink.Clear(Color.Transparent); Near(sites); Layer(dest,4,240);
        }

        private Landing At(int site,float l,float m,float r)
        {
            Landing p=sitesPrev[site], q=sitesA[site], s=sitesB[site];
            return new Landing {
                point=new PointF(l*p.point.X+m*q.point.X+r*s.point.X,l*p.point.Y+m*q.point.Y+r*s.point.Y),
                tangent=new PointF(l*p.tangent.X+m*q.tangent.X+r*s.tangent.X,l*p.tangent.Y+m*q.tangent.Y+r*s.tangent.Y)
            };
        }

        public void Render(double phase,bool dark,double sway,IntPtr destination,double visit = -1,BirdVisit plan = null,byte exposure = 255,Sky sky=default(Sky))
        {
            if(night!=dark) Tints(dark);
            long tick=(long)Math.Floor(phase*Hz+.5);
            bool changed=amplitude!=sway || !this.sky.Same(sky);
            if(epoch!=tick || changed) {
                if(epoch>=0 && tick==epoch+1 && !changed) {
                    int[] tmp=prev; prev=a; a=b; b=tmp;
                    Landing[] sites=sitesPrev; sitesPrev=sitesA; sitesA=sitesB; sitesB=sites;
                } else {
                    this.sky=sky; amplitude=sway; Key(prev,tick-1,sitesPrev); Key(a,tick,sitesA);
                }
                Key(b,tick+1,sitesB);
                epoch=tick;
            }

            // Quadratic B-spline weights stay positive and sum to one. Both opacity and
            // velocity are continuous at each quarter-second boundary. Never blur the bird.
            double u=phase*Hz-tick+.5;
            int left=(int)Math.Round(2048*(1-u)*(1-u)), right=(int)Math.Round(2048*u*u);
            int mid=4096-left-right;
            for(int i=0;i<working.Length;i++)
                working[i]=(left*prev[i]+mid*a[i]+right*b[i]+2048)>>12;

            // The feet track the same weighted branch as the shadow, even in mid-hop.
            float l=left/4096f, m=mid/4096f, r=right/4096f;
            Landing from=At(plan==null || plan.Site<0 ? 0 : plan.Site,l,m,r);
            bool hopping=plan!=null && plan.NextSite>=0;
            Landing to=hopping ? At(plan.NextSite,l,m,r) : from;
            PointF feet=hopping && visit>=plan.HopEnd ? to.point : from.point;
            Perch=new PointF(feet.X*Step,feet.Y*Step);
            if(plan!=null && visit>=0 && visit<plan.Duration && Sparrow.Fits(width,height)) {
                ink.Clear(Color.Transparent);
                PointF d=hopping && visit>(plan.HopStart+plan.HopEnd)*.5 ? to.tangent : from.tangent;
                float slope=Math.Abs(d.X)<.001f ? 0 : d.Y/d.X;
                guest.Paint(from.point,to.point,(float)(scale*.58),slope,plan,visit,w-1,h-1);
                Layer(working,2,252,true);
            }

            // Fade while alpha still has six fractional bits. Applying another opacity
            // to a finished 8-bit layer makes whole bands of the canopy step together.
            if(exposure!=255) {
                int gain=(exposure*65536+127)/255;
                for(int i=0;i<working.Length;i++) working[i]=(working[i]*gain+32768)>>16;
            }

            // Interpolate vertically once per row, then four adjacent pixels per cell.
            // Quantize only at the final step so shallow penumbras can move in subpixels.
            int offset=0, written=0;
            for(int y=0;y<height;y++) {
                int row=y/Step*w, v=y%Step;
                for(int i=0;i<w;i++)
                    scan[i]=(Step-v)*working[row+i]+v*working[row+w+i];
                int stop=offset+width;
                int x=0;
                for(;offset<=stop-Step;x++) {
                    int q=Step*scan[x]+8*Precision, d=scan[x+1]-scan[x];
                    if(d==0) {
                        int color=palette[q>>10];
                        pixels[offset]=pixels[offset+1]=pixels[offset+2]=pixels[offset+3]=color;
                    } else {
                        pixels[offset]=palette[q>>10];
                        pixels[offset+1]=palette[(q+d)>>10];
                        pixels[offset+2]=palette[(q+2*d)>>10];
                        pixels[offset+3]=palette[(q+3*d)>>10];
                    }
                    offset+=Step;
                }
                while(offset<stop) pixels[offset++]=0; // final partial cell is inside the clear rim
                // Publish short bands into the existing DIB. No second full-sized image.
                if(offset==pixels.Length || y+1==height) {
                    Marshal.Copy(pixels,0,IntPtr.Add(destination,written*4),offset);
                    written+=offset; offset=0;
                }
            }
        }

        public void Dispose()
        {
            guest.Dispose();
            leafInk.Dispose(); shape.Dispose(); ink.Dispose(); sheet.Dispose();
        }
    }
}
