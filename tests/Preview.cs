using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using MarginScenes;

internal static class Preview
{
    internal static Color Paper = Color.FromArgb(243,235,214);
    internal static Color Night = Color.FromArgb(30,32,35);

    private sealed class Motif : IDisposable
    {
        public readonly Garden Art;
        private readonly Surface frame;
        private readonly ImageAttributes fade;
        private readonly Bitmap pixels;
        private readonly bool left;
        private readonly Rectangle box;
        public Motif(Scene scene, bool dark, bool echo, Rectangle bounds, int opacity)
        {
            box = bounds; left = echo;
            Art = new Garden(scene,scene == Scene.Window ? 96 : 72,echo,dark);
            frame = new Surface(box.Width,box.Height);
            pixels = new Bitmap(box.Width,box.Height,box.Width * 4,PixelFormat.Format32bppPArgb,frame.Bits);
            fade = new ImageAttributes();
            ColorMatrix matrix = new ColorMatrix();
            matrix.Matrix33 = opacity / 255f;
            fade.SetColorMatrix(matrix);
        }
        public void Put(Graphics g, double t)
        {
            frame.Wind.Render(Art,t,left,frame.Bits);
            g.DrawImage(pixels,box,0,0,box.Width,box.Height,GraphicsUnit.Pixel,fade);
        }
        public void Dispose() { pixels.Dispose(); frame.Dispose(); fade.Dispose(); Art.Dispose(); }
    }

    private static void Label(Graphics g, string s, float x, float y, float size, Color ink, bool strong=false)
    {
        using (Font font = new Font("Microsoft YaHei UI", size, strong?FontStyle.Bold:FontStyle.Regular, GraphicsUnit.Pixel))
        using (Brush b = new SolidBrush(ink)) g.DrawString(s,font,b,x,y,StringFormat.GenericTypographic);
    }

    private static void WriteGrid(string dir, bool dark)
    {
        const int w=438,h=478;
        Color paper = dark ? Night : Paper;
        Color dim = dark ? Color.FromArgb(189,195,183):Color.FromArgb(73,83,73);
        double[] times = { 2.8,3.1,1.86,4.03,11,22,4,6,9 };
        using (Bitmap board = new Bitmap(w*3,h*3,PixelFormat.Format32bppPArgb))
        using (Graphics g = Graphics.FromImage(board)) {
            g.Clear(paper); g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            for(int i=0;i<Garden.Titles.Length;i++) {
                int x=i%3*w,y=i/3*h;
                using(Motif m = new Motif((Scene)i,dark,false,new Rectangle(x+9,y+2,417,463),202))
                    m.Put(g,times[i]);
                Label(g,Garden.Titles[i],x+33,y+419,21,dim);
            }
            using(Pen line=new Pen(Color.FromArgb(38,dim))) {
                for(int j=1;j<3;j++) g.DrawLine(line,j*w,26,j*w,3*h-26);
                for(int j=1;j<3;j++) g.DrawLine(line,25,h*j,3*w-25,j*h);
            }
            board.Save(Path.Combine(dir,dark?"night.png":"preview.png"),ImageFormat.Png);
        }
    }

    private static void FillRound(Graphics g, Rectangle r, int rad, Color fill, Color outline)
    {
        using (GraphicsPath path = new GraphicsPath())
        using (Brush b = new SolidBrush(fill))
        using (Pen p = new Pen(outline,1.4f)) {
            int d=rad*2;
            path.AddArc(r.X,r.Y,d,d,180,90);
            path.AddArc(r.Right-d,r.Y,d,d,270,90);
            path.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);
            path.AddArc(r.X,r.Bottom-d,d,d,90,90);
            path.CloseFigure(); g.FillPath(b,path); g.DrawPath(p,path);
        }
    }

    // Geometry only, no user pixels or chat strings. Model of a 2560 x 1528, 150% window.
    private static Bitmap Page(int width,int height,Scene scene=Scene.Leaves,HeightBand band=HeightBand.ByScene,bool reading=false)
    {
        Bitmap image=new Bitmap(width,height,PixelFormat.Format32bppPArgb);
        Color text=Color.FromArgb(65,71,68), grey=Color.FromArgb(127,126,112);
        Color border=Color.FromArgb(215,209,188);
        using(Graphics g=Graphics.FromImage(image)) {
            g.ScaleTransform(width/2560f,height/1528f);
            g.SmoothingMode=SmoothingMode.AntiAlias;
            g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
            g.Clear(Paper);
            using(Brush b=new SolidBrush(Color.FromArgb(241,237,223))) {
                g.FillRectangle(b,0,0,389,1528);g.FillRectangle(b,0,0,2560,54);
            }
            using(Pen p=new Pen(border,1)) {
                g.DrawLine(p,389,54,389,1528);g.DrawLine(p,389,54,2560,54);
            }
            Label(g,"文件      编辑      视图      帮助",50,13,21,grey);
            Label(g,"书桌",23,72,27,text,true);
            Label(g,"新聊天",24,142,23,text);
            Label(g,"项目",24,236,20,grey);
            FillRound(g,new Rectangle(11,278,359,50),15,Color.FromArgb(231,228,213),Color.Transparent);
            Label(g,"绘画笔记",28,286,22,text,true);
            Label(g,"最近",24,407,20,grey);
            string[] rows={"窗边的树影","风吹动的几种方式","纸与墨","留白的位置"};
            for(int i=0;i<rows.Length;i++) Label(g,rows[i],28,464+i*54,22,text);
            Label(g,reading?"绘画笔记   /   光和影":"绘画笔记   /   构图",422,74,22,text,true);
            if(reading) Reading(g,text,Color.FromArgb(80,84,75));
            else {
                int index=(int)scene;
                Label(g,"图   录      /      "+(index+1).ToString("00"),924,348,21,grey);
                Label(g,Garden.Titles[index],922,419,54,text,true);
                Label(g,References[index],923,541,29,text);
                Label(g,Notes[index],923,635,27,text);
                Label(g,Target.IsLow(scene,band)?"下方留白":"上方留白",924,786,23,grey);
            }
            FillRound(g,new Rectangle(924,1252,1103,250),33,Color.FromArgb(244,237,218),border);
            Label(g,"在这里写字",956,1287,24,Color.FromArgb(163,162,144));
            Label(g,"＋",955,1427,33,text);
            using(Brush b=new SolidBrush(text)) g.FillEllipse(b,1958,1426,44,44);
            Label(g,"↑",1969,1431,23,Color.White);
            Label(g,"示意页面",26,1460,19,grey);
        }
        return image;
    }

    // A synthetic reading sample. The background never comes from the desktop.
    private static void Reading(Graphics g,Color text,Color grey)
    {
        Color link=Color.FromArgb(61,91,68);
        Label(g,"投影的大小",923,193,28,text,true);
        Label(g,"上午的阳光从窗外照进来。把一张白纸平放在桌上，在纸和窗之间举起一片叶子，",923,265,24,text);
        Label(g,"慢慢把它移近纸面。留意叶柄和叶尖，它们的影子会先后变得清楚。",923,308,24,text);
        Label(g,"如果把灯看成一个点，怎样估计影子的宽度？",923,389,24,text,true);
        Label(g,"设光源到叶片的距离为 a，叶片到纸面的距离为 b。叶片和纸面平行时，可以从两组",923,451,24,text);
        Label(g,"相似三角形读出影子与叶片的宽度之比。",923,494,24,text);
        using(Font f=new Font("Cambria Math",34,FontStyle.Regular,GraphicsUnit.Pixel))
        using(Brush brush=new SolidBrush(text))
            g.DrawString("M = (a + b) / a = 1 + b / a",f,brush,944,579,StringFormat.GenericTypographic);
        using(Pen guide=new Pen(grey,1.7f))
        using(Pen core=new Pen(link,5))
        using(Brush dot=new SolidBrush(link)) {
            g.DrawLine(guide,1665,616,1953,548);g.DrawLine(guide,1665,616,1953,684);
            g.DrawLine(core,1825,578,1825,654);g.DrawLine(core,1953,548,1953,684);
            g.FillEllipse(dot,1660,611,10,10);
            Label(g,"a",1741,630,19,grey);Label(g,"b",1882,630,19,grey);
        }
        Label(g,"图 1   光源、叶片与纸面",1713,707,19,grey);
        Label(g,"换用一扇透光的窗，光会从许多方向照来。纸上有些地方只被叶子挡去了一部分光，",923,801,24,text);
        Label(g,"边缘也就有了从深到浅的过渡。",923,844,24,text);
        Label(g,"参看图 1",923,750,22,link,true);
        using(Pen underline=new Pen(link,1)) g.DrawLine(underline,924,783,1011,783);
        Label(g,"再试一次",923,1029,24,text,true);
        Label(g,"保持两者间距不变，轻轻转动叶柄。先看一眼它的影子，再看叶片本身。",923,1090,24,text);
    }

    private static void ReadingPreview(Stream film,bool visitor=false)
    {
        const int width=2560, height=1528;
        int fps=visitor ? 30 : 18;
        Rectangle window=new Rectangle(0,0,width,height);
        Margins wide=Target.Layout(window,window,144,false,false,Scene.Leaves,HeightBand.ByScene,true);
        Rectangle box=wide.Right;
        int w=film==null?width:1600, h=film==null?height:956;
        byte[] bytes=film==null?null:new byte[w*h*4];
        using(Bitmap page=Page(width,height,Scene.Leaves,HeightBand.ByScene,true))
        using(Surface frame=new Surface(box.Width,box.Height,true,wide.ReadingEnd))
        using(Bitmap mask=new Bitmap(box.Width,box.Height,box.Width*4,PixelFormat.Format32bppPArgb,frame.Bits))
        using(Bitmap canvas=new Bitmap(w,h,PixelFormat.Format32bppPArgb))
        using(Graphics g=Graphics.FromImage(canvas)) {
            var fade=new ShadeFade();
            g.ScaleTransform(w/(float)width,h/(float)height);
            g.InterpolationMode=InterpolationMode.HighQualityBilinear;
            // Deterministic examples. Only the gaps are shortened, never the flight.
            BirdVisit[] reel=visitor ? new[] {
                new BirdVisit(3,new Random(8),0), new BirdVisit(-1,new Random(12)),
                new BirdVisit(2,new Random(6))
            } : new BirdVisit[0];
            double seconds=visitor?0:12;
            foreach(BirdVisit item in reel) seconds+=item.Duration+.60;
            for(int i=0;i<(film==null?1:Math.Ceiling(fps*seconds));i++) {
                double time=film==null?(visitor?reel[0].Land+1.05:2.25):i/(double)fps;
                double age=time;
                BirdVisit plan=null;
                foreach(BirdVisit item in reel) {
                    if(age<item.Duration+.60) { plan=item; break; }
                    age-=item.Duration+.60;
                }
                // The reading reel opens and closes on bare paper. The visitor
                // examples start at rest, with the full window already visible.
                byte exposure=202;
                if(film!=null && !visitor)
                    exposure=fade.Advance(202,false,null,i==0?0:1.0/fps,time>=seconds-2);
                frame.Shade.Render(time,false,1,frame.Bits,age,plan,exposure,new Sky(0,15));
                g.DrawImage(page,window,0,0,width,height,GraphicsUnit.Pixel);
                g.DrawImage(mask,box,0,0,box.Width,box.Height,GraphicsUnit.Pixel);
                g.Flush();
                if(film==null) {
                    canvas.Save(visitor?@"tests\out\sparrow.png":@"tests\out\reading.png",ImageFormat.Png);
                    return;
                }
                BitmapData data=canvas.LockBits(new Rectangle(0,0,w,h),ImageLockMode.ReadOnly,canvas.PixelFormat);
                try { Marshal.Copy(data.Scan0,bytes,0,bytes.Length); } finally { canvas.UnlockBits(data); }
                film.Write(bytes,0,bytes.Length);
            }
        }
    }

    // A clock is shown only on this offline study. Hold the wind still so the
    // displacement of the same leaf tip is visible over six simulated hours.
    private static void Sundial(Stream film)
    {
        const int w=1200,h=600,depth=510,frames=216;
        byte[] bytes=new byte[w*h*4];
        using(Surface frame=new Surface(w,depth,true,882))
        using(Bitmap shadow=new Bitmap(w,depth,w*4,PixelFormat.Format32bppPArgb,frame.Bits))
        using(Bitmap paper=new Bitmap(w,h,PixelFormat.Format32bppPArgb))
        using(Graphics g=Graphics.FromImage(paper))
        using(Pen line=new Pen(Color.FromArgb(195,188,165),1))
        using(Brush dot=new SolidBrush(Color.FromArgb(135,122,83))) {
            Color ink=Color.FromArgb(84,88,72);
            g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
            g.SmoothingMode=SmoothingMode.AntiAlias;
            for(int i=0;i<frames;i++) {
                double u=Garden.Ease((i-9.0)/(frames-19));
                int minutes=(int)Math.Round(360*u);
                frame.Shade.Render(0,false,0,frame.Bits,exposure:202,sky:new Sky(0,12+6*u));
                g.Clear(Paper);
                g.DrawImageUnscaled(shadow,0,0);
                Label(g,"桐阴   /   日影",46,531,21,ink,true);
                Label(g,String.Format("{0:00}:{1:00}",12+minutes/60,minutes%60),1080,530,23,ink);
                g.DrawLine(line,224,546,1020,546);
                for(int k=0;k<=6;k++) {
                    float x=224+796*k/6f;
                    g.DrawLine(line,x,541,x,551);
                }
                g.FillEllipse(dot,(float)(218+796*u),540,12,12);
                g.Flush();
                BitmapData d=paper.LockBits(new Rectangle(0,0,w,h),ImageLockMode.ReadOnly,paper.PixelFormat);
                try { Marshal.Copy(d.Scan0,bytes,0,bytes.Length); } finally { paper.UnlockBits(d); }
                film.Write(bytes,0,bytes.Length);
            }
        }
    }

    private static void Pages(string dir)
    {
        Rectangle client = new Rectangle(0,0,2560,1528);
        Margins a=Target.Arrange(Target.Layout(client,client,144,false,false),Target.Composition(Scene.Leaves,Sides.ByScene),true);
        Console.WriteLine("Reference window L={0} R={1}",a.Left,a.Right);
        using (Bitmap page=Page(2560,1528))
        using (Graphics g=Graphics.FromImage(page))
        using (Motif main=new Motif(Scene.Leaves,false,false,a.Right,202))
        {
            main.Put(g,1.9);
            page.Save(Path.Combine(dir,"margins.png"),ImageFormat.Png);
        }
    }


    private static readonly string[] Notes={
        "宽叶在前，虚影在后。枝条从右上角斜伸进来。",
        "看山脚水边的松树，再看两岸之间的空白。",
        "一根老枝，两三簇花。风过后枝头会少一瓣。",
        "荷叶向一侧倾斜，水珠从叶尖滚落。",
        "画面里看不到窗框，光线指向窗的位置。",
        "两点萤光在草丛边靠近，又各自飞远。",
        "右边的藤向上攀，左边的花从架子上垂下来。",
        "近处的松针清晰可辨，隔着雾只能看见树干。",
        "浮叶只挪了少许，旁边的倒影已经散开。"
    };

    private static void Placement(string dir, bool opposite)
    {
        Scene[] four={Scene.Glories,Scene.Grove,Scene.Pond,Scene.Mountains};
        Rectangle window=new Rectangle(0,0,2560,1528);
        const int width=880, height=525, gap=12;
        using(Bitmap spread=new Bitmap(width*2+gap,height*2+gap,PixelFormat.Format32bppPArgb))
        using(Graphics g=Graphics.FromImage(spread)) {
            g.Clear(Color.FromArgb(255,255,254));
            g.InterpolationMode=InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode=PixelOffsetMode.HighQuality;
            for(int i=0;i<four.Length;i++) {
                Scene scene=four[i];
                HeightBand band=HeightBand.ByScene;
                if(opposite) band=Target.IsLow(scene,band)?HeightBand.Upper:HeightBand.Lower;
                Margins m=Target.Arrange(Target.Layout(window,window,144,false,false,scene,band),
                    Target.Composition(scene,Sides.ByScene),true);
                using(Bitmap page=Page(window.Width,window.Height,scene,band))
                using(Graphics pg=Graphics.FromImage(page))
                using(Motif main=new Motif(scene,false,false,m.Right,202))
                using(Motif echo=new Motif(scene,false,true,m.Left,153)) {
                    double t=Starts[(int)scene]+3.75;
                    main.Put(pg,t); echo.Put(pg,t);
                    pg.Flush();
                    Rectangle target=new Rectangle((i%2)*(width+gap),(i/2)*(height+gap),width,height);
                    g.DrawImage(page,target,window,GraphicsUnit.Pixel);
                }
            }
            spread.Save(Path.Combine(dir,opposite?"reverse.png":"placement.png"),ImageFormat.Png);
        }
    }

    private static readonly double[] Starts={0, .4, 38.5, 22.7, 6, 18, 2, 11, 1};
    private static readonly string[] Captions={
        "一片荫，刚好够一个人歇一会儿。",
        "两岸之间，空着的是水。",
        "枝头空出了一小块春天。",
        "一滴水，松了手。",
        "一缕斜光，留住了几粒灰尘。",
        "有一小段路，它们恰好顺路。",
        "花架藏在空白里。",
        "林子没有动，雾换了个地方。",
        "花停在水面，云在水里走。"
    };
    private static readonly string[] References={
        "明 · 唐寅《桐阴清梦图》",
        "南宋 · 夏圭《山市晴岚》",
        "江户 · 清原雪信《太平鸟、樱花与竹》",
        "清 · 边寿民《荷叶水芦》",
        "丹麦 · 哈默修伊《阳光中的微尘》",
        "明治 · 铃木松年《宇治川月下萤》",
        "江户 · 铃木其一《朝颜图屏风》",
        "桃山 · 长谷川等伯《松林图屏风》",
        "法国 · 克洛德·莫奈《睡莲》三联画"
    };

    private static int AlbumTop(Scene scene)
    {
        if(!Target.IsLow(scene,HeightBand.ByScene)) return 40;
        return scene == Scene.Pond ? 171 : 131;
    }

    private static void AlbumText(Graphics g,int chapter,Color stock)
    {
        bool dark=stock==Night;
        Color text=dark?Color.FromArgb(218,220,206):Color.FromArgb(51,70,60);
        Color muted=dark?Color.FromArgb(170,174,165):Color.FromArgb(94,108,91);
        g.Clear(stock);
        g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
        g.SmoothingMode=SmoothingMode.AntiAlias;
        int x=Target.Composition((Scene)chapter,Sides.ByScene)==Sides.Both?405:289;
        Label(g,"D A P P L E    ·    疏 影     /     "+(chapter+1).ToString("00"),x,189,13.5f,muted);
        using(Font brush=new Font("SimSun",59,FontStyle.Regular,GraphicsUnit.Pixel))
        using(Brush ink=new SolidBrush(text)) {
            string name=Garden.Titles[chapter];
            for(int k=0;k<name.Length;k++)
                g.DrawString(name.Substring(k,1),brush,ink,x-5+64*k,250,StringFormat.GenericTypographic);
            int seal=x+64*name.Length+6;
            FillRound(g,new Rectangle(seal,272,21,23),4,Color.FromArgb(170,152,79,61),Color.Transparent);
            Label(g,"风",seal+3,274,14f,Color.FromArgb(255,246,217));
        }
        Label(g,Captions[chapter],x,367,20.5f,text);
        using(Pen pen=new Pen(Color.FromArgb(113,muted),1.2f)) g.DrawLine(pen,x+1,449,x+67,449);
        Label(g,References[chapter],x,476,16.0f,muted);
        Label(g,"Dapple     /     Windows",x,653,14.2f,muted);
    }

    // Draw directly from scene code. No screenshots or imported art. The same film
    // drives the standalone booklet and the sequential preview.
    private static void Album(Stream output,string posters)
    {
        const int w=1280,h=720,fps=20,seconds=12;
        byte[] bytes=new byte[w*h*4];
        if (posters!=null) Directory.CreateDirectory(posters);
        using(Bitmap canvas=new Bitmap(w,h,PixelFormat.Format32bppPArgb)) {
            for(int chapter=0;chapter<Garden.Titles.Length;chapter++) {
                Scene scene=(Scene)chapter;
                bool duet=Target.Composition(scene,Sides.ByScene)==Sides.Both;
                bool dark=scene==Scene.Fireflies;
                Color stock=dark?Night:Paper;
                using(Motif main=new Motif(scene,dark,false,new Rectangle(807,AlbumTop(scene),461,512),202))
                using(Motif other=duet?new Motif(scene,dark,true,new Rectangle(8,AlbumTop(scene),281,512),153):null)
                using(Bitmap page=new Bitmap(w,h,PixelFormat.Format32bppPArgb)) {
                    using(Graphics g=Graphics.FromImage(page)) AlbumText(g,chapter,stock);
                    int frames=output==null?1:fps*seconds;
                    for(int frame=0;frame<frames;frame++) {
                        double s=output==null?5.37:frame/(double)fps;
                        double t=Starts[chapter]+s;
                        using(Graphics g=Graphics.FromImage(canvas)) {
                            g.DrawImageUnscaled(page,0,0);
                            main.Put(g,t); if(other!=null) other.Put(g,t);
                            double veil=1-Garden.Ease(Math.Min(s,seconds-1.0/fps-s)/.69);
                            if(veil>0) using(Brush cover=new SolidBrush(Color.FromArgb((int)(veil*255),stock)))
                                g.FillRectangle(cover,0,0,w,h);
                        }
                        if(output==null) {
                            canvas.Save(Path.Combine(posters,"page-"+chapter+".png"),ImageFormat.Png);
                            continue;
                        }
                        BitmapData data=canvas.LockBits(new Rectangle(0,0,w,h),ImageLockMode.ReadOnly,canvas.PixelFormat);
                        try { Marshal.Copy(data.Scan0,bytes,0,bytes.Length); } finally { canvas.UnlockBits(data); }
                        output.Write(bytes,0,bytes.Length);
                    }
                }
            }
        }
    }

    // Presentation only. The desktop overlay never paints a word or a logo.
    private static void Cover(string dir)
    {
        const int w=1536, h=496;
        Rectangle area=new Rectangle(0,0,w,h);
        using(Bitmap image=new Bitmap(w,h,PixelFormat.Format32bppPArgb))
        using(Graphics g=Graphics.FromImage(image))
        using(LinearGradientBrush stock=new LinearGradientBrush(area,Color.FromArgb(246,247,239),Color.FromArgb(246,241,225),19f))
        using(Motif main=new Motif(Scene.Glories,false,false,new Rectangle(w-454,5,435,483),247))
        using(Motif echo=new Motif(Scene.Glories,false,true,new Rectangle(22,5,266,483),184))
        using(Font han=new Font("SimSun",84,FontStyle.Regular,GraphicsUnit.Pixel))
        using(Font latin=new Font("Georgia",82,FontStyle.Italic,GraphicsUnit.Pixel))
        using(Brush ink=new SolidBrush(Color.FromArgb(33,63,54)))
        using(Brush blue=new SolidBrush(Color.FromArgb(56,77,106)))
        using(Pen line=new Pen(Color.FromArgb(117,87,109,87),1.6f)) {
            g.FillRectangle(stock,area);
            g.SmoothingMode=SmoothingMode.AntiAlias;
            g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
            main.Put(g,5.75); echo.Put(g,5.75);
            g.DrawString("疏影",han,ink,450,151,StringFormat.GenericTypographic);
            g.DrawLine(line,661,176,661,229);
            g.DrawString("Dapple",latin,blue,706,153,StringFormat.GenericTypographic);
            Label(g,"Nine quiet scenes for Windows",542,289,22.5f,Color.FromArgb(72,92,82));
            image.Save(Path.Combine(dir,"cover.png"),ImageFormat.Png);
        }
    }

    private static void Pairs(string dir)
    {
        const int w=1120, h=282;
        Scene[] both={Scene.Glories,Scene.Grove,Scene.Pond,Scene.Mountains};
        string[] phrases={"一边向上攀，一边垂下来。","同一层雾，藏住几棵远松。","花停在水面，云在水里走。","两岸之间，空着的是水。"};
        using(Bitmap image=new Bitmap(w,h*both.Length,PixelFormat.Format32bppPArgb))
        using(Graphics g=Graphics.FromImage(image)) {
            g.Clear(Paper);
            g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
            for(int i=0;i<both.Length;i++) {
                int y=i*h;
                Scene mode=both[i];
                using(Motif main=new Motif(mode,false,false,new Rectangle(w-260,y,251,279),202))
                using(Motif echo=new Motif(mode,false,true,new Rectangle(10,y,153,279),153)) {
                    double t=Starts[(int)mode]+3.75;
                    main.Put(g,t); echo.Put(g,t);
                }
                using(Font face=new Font("SimSun",32,FontStyle.Regular,GraphicsUnit.Pixel))
                using(Brush brush=new SolidBrush(Color.FromArgb(52,74,60)))
                    g.DrawString(Garden.Titles[(int)mode],face,brush,374,y+75,StringFormat.GenericTypographic);
                Label(g,phrases[i],376,y+136,18.5f,Color.FromArgb(65,80,70));
                Label(g,References[(int)mode],376,y+184,14.3f,Color.FromArgb(102,105,93));
                if(i>0) using(Pen line =new Pen(Color.FromArgb(45,80,93,78)))
                    g.DrawLine(line,53,y,w-53,y);
            }
            image.Save(Path.Combine(dir,"合景.png"),ImageFormat.Png);
        }
    }

    public static void Main(string[] args)
    {
        if(args.Length>0 && args[0]=="--sun-film") { using(Stream stream=Console.OpenStandardOutput()) Sundial(stream); return; }
        if(args.Length>0 && args[0]=="--visitor") { ReadingPreview(null,true); return; }
        if(args.Length>0 && args[0]=="--visitor-film") { using(Stream stream=Console.OpenStandardOutput()) ReadingPreview(stream,true); return; }
        if(args.Length>0 && args[0]=="--reading") { ReadingPreview(null); return; }
        if(args.Length>0 && args[0]=="--reading-film") { using(Stream stream=Console.OpenStandardOutput()) ReadingPreview(stream); return; }
        if(args.Length>0 && args[0]=="--reel") { using(Stream stream=Console.OpenStandardOutput()) Album(stream,null); return; }
        string output=args.Length>0?args[0]:"docs";
        Directory.CreateDirectory(output);
        WriteGrid(output,false); WriteGrid(output,true); Pages(output); Pairs(output); Cover(output);
        Placement(output,false); Placement(@"tests\out",true); Album(null,@"tests\out\album");
        File.Copy(@"tests\out\album\page-0.png",Path.Combine(output,"桐阴.png"),true);
    }
}
