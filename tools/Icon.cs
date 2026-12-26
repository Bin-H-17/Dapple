using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;

// Original two leaves and a small patch of sunlight. PNG-based multi-resolution ICO.
internal static class IconWriter
{
    private static byte[] Raster(int n)
    {
        using (Bitmap b = new Bitmap(n, n, PixelFormat.Format32bppArgb))
        using (Graphics g = Graphics.FromImage(b))
        using (Brush ground = new SolidBrush(Color.FromArgb(32, 71, 63)))
        using (Brush pale = new SolidBrush(Color.FromArgb(224, 240, 205)))
        using (Brush green = new SolidBrush(Color.FromArgb(134, 193, 156)))
        using (Brush sun = new SolidBrush(Color.FromArgb(255, 204, 111)))
        using (GraphicsPath hi = new GraphicsPath())
        using (GraphicsPath lo = new GraphicsPath())
        using (MemoryStream png = new MemoryStream()) {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.ScaleTransform(n / 64f, n / 64f);
            g.FillEllipse(ground, 1, 1, 62, 62);
            hi.AddBezier(24, 42, 16, 25, 34, 13, 50, 14);
            hi.AddBezier(50, 14, 48, 33, 39, 43, 24, 42);
            lo.AddBezier(22, 45, 9, 43, 8, 33, 10, 25);
            lo.AddBezier(10, 25, 18, 27, 23, 34, 22, 45);
            g.FillPath(pale, hi);
            g.FillPath(green, lo);
            using (Pen vein = new Pen(ground, n < 32 ? 3.3f : 2.0f))
                g.DrawBezier(vein, 21, 49, 25, 38, 33, 28, 42, 22);
            g.FillEllipse(sun, 38, 40, 11, 11);
            b.Save(png, ImageFormat.Png);
            return png.ToArray();
        }
    }

    public static void Main(string[] args)
    {
        int[] sizes = {16, 20, 24, 32, 40, 48, 64, 128, 256};
        using (BinaryWriter w = new BinaryWriter(File.Create(args[0]))) {
            w.Write((short)0); w.Write((short)1); w.Write((short)sizes.Length);
            byte[][] png = new byte[sizes.Length][];
            int pos = 6 + 16 * sizes.Length;
            for (int i = 0; i < sizes.Length; i++) {
                int n = sizes[i];
                png[i] = Raster(n);
                w.Write((byte)(n & 255)); w.Write((byte)(n & 255));
                w.Write((short)0); w.Write((short)1); w.Write((short)32);
                w.Write(png[i].Length); w.Write(pos); pos += png[i].Length;
            }
            foreach (byte[] p in png) w.Write(p);
        }
    }
}
