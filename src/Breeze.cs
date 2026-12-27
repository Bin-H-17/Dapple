using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace MarginScenes
{
    // Wind on this scale moves only a few pixels per second. Sample the expensive
    // geometric transforms sparsely, then interpolate premultiplied frames in between.
    internal sealed class Breeze : IDisposable
    {
        private readonly int w, h;
        private int rw, rh;
        private bool fine;
        private Bitmap nativeFrame;
        private Graphics details;
        private readonly int[] expanded;
        private int[] line;
        private byte[] rightMask, leftMask;
        private int[] a, b;
        private long epoch = -1;
        private Sky sun;
        private bool mirror;
        private Garden scene;
        private const uint Pair = 0x00ff00ff;
        private const uint Even = 0xfefefefe;

        public Breeze(int width, int height)
        {
            w = width; h = height;
            expanded = new int[w * h];
        }

        // Keep pen lines, flower stamens and leaf veins at native resolution.
        private void SetResolution(bool native)
        {
            if (a != null && native == fine) return;
            fine = native;
            rw = fine ? w : (w + 1) / 2;
            rh = fine ? h : (h + 1) / 2;
            a = new int[rw * rh]; b = new int[rw * rh];
            rightMask = Garden.Feather(rw, rh, false);
            leftMask = Garden.Feather(rw, rh, true);
            line = new int[rw];
        }

        private void Key(int[] dest, double phase)
        {
            scene.Compose(dest,rw,rh,phase,mirror);
            scene.Finish(dest, mirror ? leftMask : rightMask);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static int Mix(int start, int end, uint k)
        {
            if (start == end) return start;
            uint s = (uint)start, t = (uint)end;
            uint rb = ((s & Pair) * (256 - k) + (t & Pair) * k + 0x00800080) >> 8;
            uint ag = ((s >> 8 & Pair) * (256 - k) + (t >> 8 & Pair) * k + 0x00800080);
            return (int)((rb & Pair) | (ag & ~Pair));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static int Average(int x, int y)
        {
            return (x & y) + (int)((uint)(x ^ y) >> 1 & (Even >> 1));
        }

        internal void Render(Garden garden, double time, bool left, IntPtr destination)
        {
            double hz = garden.Samples;
            double frame = time * hz;
            long idx = (long)frame;
            if (scene != garden || !sun.Same(garden.Sun) || left != mirror || idx < epoch || idx > epoch + 1) {
                SetResolution(garden.Mode == Scene.Mountains || garden.Mode == Scene.Blossom || garden.Mode == Scene.Rain || garden.Mode >= Scene.Glories);
                scene = garden; sun = garden.Sun; mirror = left;
                Key(a, idx / hz);
                Key(b, (idx + 1) / hz);
            } else if (idx != epoch) {
                int[] tmp = a; a = b; b = tmp;
                Key(b, (idx + 1) / hz);
            }
            epoch = idx;
            uint blend = (uint)((frame - idx) * 256 + .5);
            if (fine) {
                for (int p = 0; p < expanded.Length; p++) expanded[p] = Mix(a[p], b[p], blend);
            } else for (int y = 0; y < rh; ++y) {
                int src = y * rw;
                int dst = 2 * y * w;
                for (int x = 0; x < rw; ++x) line[x] = Mix(a[src + x], b[src + x], blend);
                for (int x = 0; x < rw - 1; ++x) {
                    expanded[dst + x * 2] = line[x];
                    expanded[dst + x * 2 + 1] = Average(line[x], line[x + 1]);
                }
                expanded[dst + (rw - 1) * 2] = expanded[dst + w - 1] = line[rw - 1];
                if (y > 0) {
                    int between = dst - w;
                    for (int x = 0; x < w; ++x)
                        expanded[between + x] = Average(expanded[dst + x], expanded[between - w + x]);
                }
            }
            if (!fine && (h & 1) == 0) Array.Copy(expanded, (h - 2) * w, expanded, (h - 1) * w, w);
            Marshal.Copy(expanded, 0, destination, expanded.Length);
            if (garden.HasDetails) {
                // Keep the tiny points at native resolution. Their soft surroundings are cached.
                if (details == null) {
                    nativeFrame = new Bitmap(w, h, w * 4, PixelFormat.Format32bppPArgb, destination);
                    details = Graphics.FromImage(nativeFrame);
                    details.CompositingQuality = CompositingQuality.HighSpeed;
                    details.InterpolationMode = InterpolationMode.Bilinear;
                    details.PixelOffsetMode = PixelOffsetMode.Half;
                }
                if (left) { details.TranslateTransform(w, 0); details.ScaleTransform(-1, 1); }
                float sx=w/(float)Garden.Width, sy=h/(float)Garden.Height;
                if(garden.Echo && sy>sx) {
                    details.TranslateTransform(w-sy*Garden.Width,0);
                    sx=sy;
                }
                details.ScaleTransform(sx,sy);
                garden.Details(details, time, w/sx);
                details.ResetTransform();
                details.Flush(FlushIntention.Sync);
            }
        }

        public void Dispose()
        {
            if (details != null) details.Dispose();
            if (nativeFrame != null) nativeFrame.Dispose();
        }
    }
}
