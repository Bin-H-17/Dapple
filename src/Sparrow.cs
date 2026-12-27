using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace MarginScenes
{
    // Count only visible, animated time. A visit has its own clock, independent of the wind.
    internal sealed class VisitClock
    {
        internal BirdVisit Current { get; private set; }
        private int lastBranch = -1, hopCooldown;
        private readonly Random random;
        private double remaining, age = -1;
        private bool invited;

        internal VisitClock(int seed)
        {
            random = new Random(seed);
            remaining = random.Next(20,46);
        }
        private void Start()
        {
            // A fly-by does not erase the last landing. Skip both twigs after a hop.
            int site=-1, next=-1;
            if ((Current!=null && Current.Site<0) || random.NextDouble()>.37) {
                do { site=random.Next(BirdVisit.Branches); }
                while(site==lastBranch || (Current!=null && site==Current.Site));
                // Only the two short, forward gaps. No second trick in the same visit.
                if(hopCooldown==0 && (site==3 || site==0) && random.NextDouble()<.17)
                    next=site==3 ? 0 : 1;
                lastBranch=next>=0 ? next : site;
            }
            hopCooldown=next>=0 ? 3 : Math.Max(0,hopCooldown-1);
            Current=new BirdVisit(site,random,next);
            age=0;
        }

        public void Invite() { invited=true; Start(); }
        public void Cancel() { age=-1; invited=false; remaining=random.Next(180,421); }

        public double Advance(double seconds, bool eligible, bool automatic)
        {
            if (!eligible) return -1;
            if (!automatic && !invited) {
                if (age>=0) Cancel();
                return -1;
            }
            if (age<0) {
                remaining-=seconds;
                if (remaining>0) return -1;
                Start();
            } else age+=seconds;
            if (age>=Current.Duration) Cancel();
            return age;
        }
    }

    // A visit is sampled once. Repainting, moving the window or pausing never re-rolls it.
    internal sealed class BirdVisit
    {
        internal const int Branches=4;
        internal readonly int Site, NextSite;
        internal readonly double HopStart, HopEnd;
        internal readonly double Land, Leave, Duration, EntryY, ExitY, Bow, StrokeRate, Coast;
        internal enum Action { Peer, Listen, Glance, Ruffle, Flick, Still }
        internal struct Gesture
        {
            internal Action Kind;
            internal double Start, Length, Strength;
        }
        internal readonly Gesture[] Gestures;

        internal bool InFlight(double age)
        {
            return age>=0 && age<Duration && (Site<0 || age<Land+.31 || age>Leave-.26 ||
                (NextSite>=0 && age>HopStart-.26 && age<HopEnd+.31));
        }

        private static double Reach(int site)
        {
            return site==1?.37:site==3?.86:site==2?.58:.63;
        }

        internal BirdVisit(int site,Random rng,int nextSite=-1)
        {
            if(site< -1 || site>=Branches) throw new ArgumentOutOfRangeException("site");
            if(nextSite!=-1 && !(site==3 && nextSite==0) && !(site==0 && nextSite==1))
                throw new ArgumentOutOfRangeException("nextSite");
            Site=site; NextSite=nextSite;
            EntryY=.46+.28*rng.NextDouble();
            ExitY=.046+.055*rng.NextDouble();
            Bow=.025+.075*rng.NextDouble();
            StrokeRate=3.15+.78*rng.NextDouble();
            Coast=.36+1.24*rng.NextDouble();
            if(site<0) {
                Duration=2.65+1.04*rng.NextDouble();
                return;
            }

            // Budget flight time by distance, so short approaches don't hover at the rim.
            double reach=Reach(site);
            Land=.35+(1.1-reach)*(1.95+.60*rng.NextDouble());
            if(nextSite>=0) {
                HopStart=Land+1.18+2.15*rng.NextDouble();
                HopEnd=HopStart+(site==3?.46:.53)+.08*rng.NextDouble();
                Leave=HopEnd+1.12+2.68*rng.NextDouble();
                reach=Reach(nextSite);
            } else {
                double stay=rng.NextDouble();
                Leave=Land+1.2+7.4*stay*stay;
            }
            Duration=Leave+.32+reach*(2.15+.80*rng.NextDouble());
            if(nextSite>=0) { Gestures=new Gesture[0]; return; }

            // Leave gaps of real stillness. Some visits have no gesture at all.
            Gestures=new Gesture[5];
            double at=Land+.38+.64*rng.NextDouble();
            Action last=Action.Still;
            for(int i=0; i<Gestures.Length && at<Leave-.7; i++) {
                if(rng.NextDouble()<.17) break;
                Action kind=(Action)rng.Next((int)Action.Still);
                if(kind==last) kind=(Action)(((int)kind+1)%((int)Action.Still));
                double len=(kind==Action.Peer?1.04:kind==Action.Flick?.33:.58)*(.85+.60*rng.NextDouble());
                if(at+len>Leave-.31) break;
                Gestures[i]=new Gesture { Kind=kind, Start=at, Length=len, Strength=.68+.37*rng.NextDouble() };
                last=kind;
                at+=len+.24+1.15*rng.NextDouble();
            }
        }
    }

    // Only the sparrow is drawn here. The canopy owns the wood, light, depth and wind.
    internal sealed class Sparrow : IDisposable
    {
        private readonly Graphics g;
        private readonly GraphicsPath path=new GraphicsPath();
        private readonly SolidBrush wash=new SolidBrush(Color.White);
        private readonly Pen pen=new Pen(Color.White);

        public static bool Fits(int width,int height) { return width>=520 && height>=240; }
        public Sparrow(Graphics ink)
        {
            g=ink;
            pen.StartCap=pen.EndCap=LineCap.Round;
        }

        private static double Ease(double t) { return Garden.Ease(t); }
        private static double Beat(double t,double a,double b,double c,double d)
        {
            return Ease((t-a)/(b-a))*Ease((d-t)/(d-c));
        }
        private static Color Ink(int weight) { return Color.FromArgb(Math.Min(255,weight*5/2),Color.White); }
        private void Fill(int strength)
        {
            wash.Color=Ink(strength);
            g.FillPath(wash,path);
            path.Reset();
        }
        private void Stroke(float size,int strength,float x,float y,float a,float b,float c,float d,float u,float v)
        {
            pen.Color=Ink(strength); pen.Width=size;
            g.DrawBezier(pen,x,y,a,b,c,d,u,v);
        }

        // The wrist leads. The primaries stay swept behind it and open on the downstroke.
        private void Wing(double flap,double extension,bool far)
        {
            GraphicsState saved=g.Save();
            float open=(float)extension;
            float stroke=(float)(flap*extension);
            g.TranslateTransform(far?-9:-6,far?-10:-5);
            // Fanning feathers follow a hinged wrist. Show less span when seen edge-on.
            g.RotateTransform((far?-9:4)*open-(stroke>0?(far?77:59):(far?92:76))*stroke);
            float length=1+open*(far?.51f:.78f);
            float depth=1+.40f*Math.Abs(stroke)-.24f*(open-Math.Abs(stroke));
            g.ScaleTransform(length,depth);
            float wrist=-10-5*stroke;
            float tip=8+9*stroke;
            path.AddBezier(-8,2,-8,-8,8,wrist,19,wrist);
            path.AddBezier(19,wrist,33,wrist,45,tip-1,63,tip);
            path.AddBezier(63,tip,60,tip+3,55,tip+4,47,tip+3);
            path.AddLine(47,tip+3,56,tip+6);
            path.AddBezier(56,tip+6,53,tip+8,49,tip+9,39,tip+6);
            path.AddLine(39,tip+6,46,tip+10);
            path.AddBezier(46,tip+10,36,tip+12,31,18+4*stroke,21,15);
            path.AddBezier(21,15,8,14,-6,12,-8,2);
            Fill(far?66:113);
            g.Restore(saved);
        }

        // Body motion relative to a fixed toe contact, in silhouette units. Negative y is up.
        // The landing response (a+b*t)*exp(-k*t) absorbs residual velocity without bouncing.
        internal static PointF Balance(double sinceLanding,double untilRelease)
        {
            if(sinceLanding<0) {
                double reach=1-Ease(-sinceLanding/.18);
                return new PointF((float)(-5+16*reach),(float)(-5*reach));
            }
            if(sinceLanding<.60) {
                double t=sinceLanding, settle=Math.Exp(-11*t)*Ease((.60-t)/.18);
                return new PointF((float)((11-134*t)*settle),(float)((-5+290*t)*settle));
            }
            if(untilRelease<0) {
                double extend=1-Ease(-untilRelease/.22);
                return new PointF((float)(-5-16*extend),(float)(-6*extend));
            }
            // Flex, then extend the legs while the toes are still on the wood.
            double set=1-Ease((untilRelease-.09)/.17);
            double kick=Math.Max(0,1-untilRelease/.072);
            return new PointF((float)(-5*set-16*kick*kick*kick),(float)(9*set-15*kick*kick));
        }

        private void Bird(BirdVisit plan,double t,PointF offset,double flight,double spread,
                          double flap,float slope,float heading,double brake,double crouch,double dip)
        {
            bool passing=plan.Site<0;
            double land=plan.Land, leave=plan.Leave;
            double look=0,turn=0,up=0,puff=0;
            double flick=passing || plan.NextSite>=0 ? 0 :.62*Beat(t,land+.20,land+.34,land+.37,land+.65);
            if(!passing && t>land && t<leave) {
                foreach(BirdVisit.Gesture move in plan.Gestures) {
                    if(move.Length==0 || t<move.Start) break;
                    double u=(t-move.Start)/move.Length;
                    if(u>=1) continue;
                    double v=move.Strength*Beat(u,0,.21,.72,1);
                    switch(move.Kind) {
                        case BirdVisit.Action.Peer:
                            look=move.Strength*Beat(u,0,.15,.34,.55);
                            turn=move.Strength*Beat(u,.41,.53,.83,1);
                            break;
                        case BirdVisit.Action.Listen: up=v; break;
                        case BirdVisit.Action.Glance: turn=v; break;
                        case BirdVisit.Action.Ruffle: puff=v; flick+=.34*v; break;
                        case BirdVisit.Action.Flick: flick+=v; break;
                    }
                }
            }
            float bodyX=offset.X;
            float bodyY=offset.Y-36+(float)(3*flight*flap+3*look+2*puff+.68*Math.Sin(t*4));
            float pitch=(float)(-7*look+4*up-9*crouch+17*brake-8*dip+flight*heading);
            GraphicsState basePose=g.Save();
            g.TranslateTransform(bodyX,bodyY);
            g.RotateTransform(pitch);

            GraphicsState tail=g.Save();
            g.TranslateTransform(23,7);
            g.RotateTransform((float)(2-27*flick-5*dip-7*crouch+20*brake-7*flight));
            float fan=(float)(5+10*brake+2*flight);
            path.AddBezier(-6,-8,8,-6,37,-fan,57,-fan);
            path.AddBezier(57,-fan,58,-fan+2,54,-1,51,0);
            path.AddBezier(51,0,54,1,56,fan-1,56,fan);
            path.AddBezier(56,fan,32,fan+1,15,5,-6,7); Fill(93);
            g.Restore(tail);
            if(spread>.01) Wing(flap*.87+.12,spread,true);

            // Swollen breast, low belly, nape and back in one silhouette.
            GraphicsState chest=g.Save();
            g.ScaleTransform(1+(float)puff*.125f,1+(float)puff*.10f);
            path.AddBezier(-31,-20,-40,-4,-36,16,-16,23);
            path.AddBezier(-16,23,8,32,24,20,43,16);
            path.AddBezier(43,16,20,-11,9,-18,-9,-21);
            path.AddBezier(-9,-21,-17,-25,-23,-24,-31,-20); Fill(90);
            g.Restore(chest);

            GraphicsState head=g.Save();
            g.TranslateTransform((float)(-21-7*look+10*turn-7*flight-3*crouch),(float)(-18+8*look-6*up+7*flight-2*turn));
            g.RotateTransform((float)(-32*look+20*up-14*turn+4*flight));
            g.ScaleTransform((float)(1-.20*turn),1);
            path.AddBezier(-20,1,-21,-13,-11,-21,1,-20);
            path.AddBezier(1,-20,18,-19,21,-6,20,8);
            path.AddBezier(20,8,6,6,-8,22,-18,7);
            path.AddLine(-17,9,-39,1); path.AddLine(-39,1,-17,-7);
            Fill(99);
            g.Restore(head);

            if(spread>.01) Wing(flap,spread,false);
            else {
                path.AddBezier(-11,-6,5,-18,34,6,48,16);
                path.AddBezier(48,16,31,17,-15,12,-11,-6); Fill(113);
            }
            g.Restore(basePose);
            if(flight<.78) {
                // Each foot rests on the local slope. The body stays upright as the twig turns.
                float x=(float)flight*6;
                float tilt=slope*(1-(float)flight);
                float left=-9*tilt-(float)(flight*16), right=left+17*tilt;
                Stroke(3,89,bodyX-9,bodyY+17,bodyX-10,bodyY+23,x-4,left-8,x-9,left);
                Stroke(3,89,bodyX+5,bodyY+18,bodyX+3,bodyY+25,x+13,right-7,x+8,right);
                Stroke(2.5f,91,x-15,left+1,x-11,left-3,x-8,left-1,x-6,left);
                Stroke(2.5f,91,x+2,right,x+7,right-3,x+9,right-3,x+12,right);
            }
        }

        // The reference point follows the toes. In the air it travels between
        // the two wind-bent coordinates. There is no extra impulse on either twig.
        internal static PointF Position(BirdVisit plan,double t,PointF perch,int width,int height,
                                       PointF second=default(PointF))
        {
            if(plan.Site<0) {
                double u=t/plan.Duration;
                double y=plan.EntryY*(1-u)+plan.ExitY*u+plan.Bow*Math.Sin(Math.PI*u);
                return new PointF((float)(width*(1.11-1.23*u)),(float)(height*y));
            }
            if(t<plan.Land) {
                // Finite-speed touchdown. A softened power law for distance-to-go
                // and a shallow flare let the feet meet the branch from above.
                double v=(plan.Land-t)/plan.Land;
                const double e=.04;
                double a=((v+e)*Math.Sqrt(v+e)-e*Math.Sqrt(e))/((1+e)*Math.Sqrt(1+e)-e*Math.Sqrt(e));
                double x=perch.X+(1.11*width-perch.X)*a;
                double y=perch.Y+(plan.EntryY*height-perch.Y)*a*a*(2-a)
                         +height*(plan.Bow*Math.Pow(Math.Sin(Math.PI*a),2)-.52*v*(1-v)*(1-v)*(1-v));
                return new PointF((float)x,(float)y);
            }
            if(plan.NextSite>=0 && t>plan.HopStart) {
                if(t<plan.HopEnd) {
                    double u=(t-plan.HopStart)/(plan.HopEnd-plan.HopStart);
                    double arc=u*(1-u);
                    double x=perch.X+(second.X-perch.X)*(u+.42*arc);
                    double y=perch.Y+(second.Y-perch.Y)*u-height*(.47+plan.Bow)*arc;
                    return new PointF((float)x,(float)y);
                }
                perch=second;
            }
            if(t<=plan.Leave) return perch;
            // Leg impulse gives a fast start. A short exponential decay joins
            // cruising speed. Normalize at the far end so the bird clears the rim.
            double dt=t-plan.Leave, span=plan.Duration-plan.Leave;
            double f=dt/span;
            double progress=(dt+.136*(1-Math.Exp(-dt/.17)))/(span+.136*(1-Math.Exp(-span/.17)));
            double run=(perch.X+.12*width)*progress;
            double lift=(perch.Y-plan.ExitY*height)*(.66*progress+.34*f*f);
            return new PointF((float)(perch.X-run),(float)(perch.Y-lift));
        }

        public void Paint(PointF feet,PointF second,float scale,float slope,BirdVisit plan,double t,int w,int h)
        {
            PointF pos=Position(plan,t,feet,w,h,second);
            if(pos.X< -130*scale || pos.X>w+105*scale) return;
            bool passing=plan.Site<0;
            bool hop=plan.NextSite>=0 && t>=plan.HopStart-.26 && t<=plan.HopEnd+.60;
            double since=t-(hop?plan.HopEnd:plan.Land);
            double until=(hop?plan.HopStart:plan.Leave)-t;
            double brake=passing?0:Beat(since,hop?-.17:-.34,-.08,0,.19);
            double crouch=passing?0:Beat(until,-.02,.045,.10,.26);
            double dip=passing?0:Beat(since,0,.08,.11,.31);
            double flight,open,flap;
            PointF offset;
            if(hop) {
                // One bound with a partial stroke. Never replay a full takeoff mid-hop.
                double u=-until/(plan.HopEnd-plan.HopStart);
                flight=Ease(-until/.11)*Ease(-since/.15);
                open=(plan.Site==3?.34:.53)*Beat(u,-.10,.15,.50,.96);
                flap=Math.Cos(Math.PI*Ease((u-.1)/.71));
                offset=since<-.20 ? Balance(1,until) : Balance(since,1);
            } else {
                flight=passing?1:Ease(-since/.18)+Ease(-until/.14);
                bool approaching=!passing && since<.24;
                double air=passing?t:approaching?Math.Min(0,since):Math.Max(0,-until);
                double tuck=plan.Coast+.18+plan.Bow*3;
                double glide=Beat(air,plan.Coast,plan.Coast+.15,tuck,tuck+.15);
                flap=Math.Cos(2*Math.PI*plan.StrokeRate*air+.33*Math.Sin(air*6))*(1-.91*glide);
                open=passing?1:1-Ease((since+.02)/.24)+Ease((.135-until)/.135);
                open*=1-.79*glide;
                offset=passing?new PointF(-5,0):Balance(since,until);
            }
            PointF before=Position(plan,Math.Max(0,t-.05),feet,w,h,second);
            PointF after=Position(plan,Math.Min(plan.Duration,t+.05),feet,w,h,second);
            double angle=Math.Atan2(before.Y-after.Y,before.X-after.X)*180/Math.PI;
            float heading=(float)Math.Max(-19,Math.Min(22,angle-11));
            GraphicsState saved=g.Save();
            try {
                g.TranslateTransform(pos.X,pos.Y);
                g.ScaleTransform(scale,scale);
                Bird(plan,t,offset,flight,open,flap,slope,heading,brake,crouch,dip);
            } finally { g.Restore(saved); }
        }

        public void Dispose() { wash.Dispose(); pen.Dispose(); path.Dispose(); }
    }
}
