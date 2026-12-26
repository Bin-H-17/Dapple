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
    private static Bitmap Page(int width,int height,Scene scene=Scene.Leaves,HeightBand band=HeightBand.ByScene)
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
            Label(g,"Codex",23,72,27,text,true);
            Label(g,"新聊天",24,142,23,text);
            Label(g,"项目",24,236,20,grey);
            FillRound(g,new Rectangle(11,278,359,50),15,Color.FromArgb(231,228,213),Color.Transparent);
            Label(g,"绘画笔记",28,286,22,text,true);
            Label(g,"最近",24,407,20,grey);
            string[] rows={"窗边的树影","风吹动的几种方式","纸与墨","留白的位置"};
            for(int i=0;i<rows.Length;i++) Label(g,rows[i],28,464+i*54,22,text);
            Label(g,"绘画笔记   /   构图",422,74,22,text,true);
            int index=(int)scene;
            Label(g,"图   录      /      "+(index+1).ToString("00"),924,348,21,grey);
            Label(g,Garden.Titles[index],922,419,54,text,true);
            Label(g,References[index],923,541,29,text);
            Label(g,Notes[index],923,635,27,text);
            Label(g,Target.IsLow(scene,band)?"下方留白":"上方留白",924,786,23,grey);
            FillRound(g,new Rectangle(924,1252,1103,250),33,Color.FromArgb(244,237,218),border);
            Label(g,"和 Codex 一起工作",956,1287,24,Color.FromArgb(163,162,144));
            Label(g,"＋",955,1427,33,text);
            using(Brush b=new SolidBrush(text)) g.FillEllipse(b,1958,1426,44,44);
            Label(g,"↑",1969,1431,23,Color.White);
            Label(g,"示意页面",26,1460,19,grey);
        }
        return image;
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
        Label(g,"Windows     /     Codex   +   ChatGPT",x,653,14.2f,muted);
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
            Label(g,"Nine scenes for Codex and ChatGPT on Windows",451,289,22.5f,Color.FromArgb(72,92,82));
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
        if(args.Length>0 && args[0]=="--reel") { using(Stream stream=Console.OpenStandardOutput()) Album(stream,null); return; }
        string output=args.Length>0?args[0]:"docs";
        Directory.CreateDirectory(output);
        WriteGrid(output,false); WriteGrid(output,true); Pages(output); Pairs(output); Cover(output);
        Placement(output,false); Placement(@"tests\out",true); Album(null,@"tests\out\album");
        File.Copy(@"tests\out\album\page-0.png",Path.Combine(output,"桐阴.png"),true);
    }
}
