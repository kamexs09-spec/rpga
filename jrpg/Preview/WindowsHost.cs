using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

sealed class WindowsHost : Form
{
    readonly DesktopCanvas canvas = new DesktopCanvas();
    readonly SoundBank sound = new SoundBank();
    readonly Stopwatch clock = new Stopwatch();
    readonly Timer frames = new Timer { Interval = 16 };
    readonly Chronicle game;

    [DllImport("user32.dll")]
    static extern bool SetProcessDPIAware();

    [STAThread]
    static int Main(string[] args)
    {
        SetProcessDPIAware();
        if (args.Length == 3 && args[0] == "--capture")
        {
            string scratch = Path.Combine(Path.GetTempPath(), "Miren-" + Guid.NewGuid().ToString("N") + ".sav");
            try
            {
                var preview = new Chronicle(scratch, cue => { });
                if (args[1] != "title") preview.Key("debug-" + args[1]);
                using (var bitmap = new Bitmap(1280, 720))
                using (var g = Graphics.FromImage(bitmap))
                using (var surface = new DesktopCanvas())
                {
                    surface.Paint(g, preview, 1, 0, 0);
                    bitmap.Save(args[2], ImageFormat.Png);
                }
                return 0;
            }
            finally { if (File.Exists(scratch)) File.Delete(scratch); }
        }
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        using (var window = new WindowsHost()) Application.Run(window);
        return 0;
    }

    WindowsHost()
    {
        Text = "잔향의 연대기";
        AutoScaleMode = AutoScaleMode.None;
        StartPosition = FormStartPosition.CenterScreen;
        var bounds = Screen.PrimaryScreen.WorkingArea;
        int unit = Math.Min(80, Math.Min((bounds.Width - 24) / 16, (bounds.Height - 56) / 9));
        ClientSize = new Size(16 * unit, 9 * unit);
        MinimumSize = new Size(656, 400);
        DoubleBuffered = ResizeRedraw = KeyPreview = true;

        string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Miren");
        Directory.CreateDirectory(dir);
        game = new Chronicle(Path.Combine(dir, "chronicle.sav"), sound.Play);
        frames.Tick += (sender, e) => {
            float dt = (float)clock.Elapsed.TotalSeconds;
            clock.Restart();
            sound.Pump();
            if (WindowState == FormWindowState.Minimized) return;
            game.Tick(Math.Min(.1f, dt));
            Invalidate();
        };
        clock.Start();
        frames.Start();
    }

    float Zoom => Math.Min(ClientSize.Width / 1280f, ClientSize.Height / 720f);
    float LeftEdge => (ClientSize.Width - Zoom * 1280) / 2;
    float TopEdge => (ClientSize.Height - Zoom * 720) / 2;

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Zoom > 0 && game != null) canvas.Paint(e.Graphics, game, Zoom, LeftEdge, TopEdge);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (Zoom > 0) game.Hover((e.X - LeftEdge) / Zoom, (e.Y - TopEdge) / Zoom);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (Zoom <= 0 || e.Button != MouseButtons.Left) return;
        float x = (e.X - LeftEdge) / Zoom, y = (e.Y - TopEdge) / Zoom;
        if (x >= 0 && x < 1280 && y >= 0 && y < 720) game.Click(x, y);
    }

    protected override bool IsInputKey(Keys keyData)
    {
        switch (keyData & Keys.KeyCode)
        {
            case Keys.Up: case Keys.Down: case Keys.Left: case Keys.Right:
            case Keys.Enter: case Keys.Escape: case Keys.Tab: return true;
            default: return base.IsInputKey(keyData);
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        string key;
        switch (e.KeyCode)
        {
            case Keys.Up: key = "up"; break;
            case Keys.Down: key = "down"; break;
            case Keys.Left: key = "left"; break;
            case Keys.Right: key = "right"; break;
            case Keys.Enter: case Keys.Space: key = "ok"; break;
            case Keys.Escape: key = "back"; break;
            case Keys.M: key = "m"; break;
            case Keys.I: key = "i"; break;
            case Keys.Tab: key = "tab"; break;
            case Keys.D: key = "d"; break;
            default:
                int n = e.KeyValue - (int)(e.KeyValue >= (int)Keys.NumPad0 ? Keys.NumPad0 : Keys.D0);
                if (n < 1 || n > 9) return;
                key = n.ToString();
                break;
        }
        e.Handled = true;
        e.SuppressKeyPress = key!="up" && key!="down" && key!="left" && key!="right";
        game.Key(key);
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        game.Release(e.KeyCode.ToString().ToLowerInvariant());
        base.OnKeyUp(e);
    }
    protected override void OnDeactivate(EventArgs e)
    {
        game?.StopWalking();
        base.OnDeactivate(e);
    }
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            frames.Dispose();
            sound.Dispose();
            canvas.Dispose();
        }
        base.Dispose(disposing);
    }
}

sealed class DesktopCanvas : ArtCanvas, IDisposable
{
    readonly Dictionary<string, SolidBrush> brushes = new Dictionary<string, SolidBrush>();
    readonly Dictionary<int, Font> fonts = new Dictionary<int, Font>();
    readonly Dictionary<string, Bitmap> backgrounds = new Dictionary<string, Bitmap>();
    readonly Stopwatch atmosphere = Stopwatch.StartNew();

    static void Grade(Graphics graphics, int width, int height, bool night)
    {
        // Bake the broad lighting once per painting on the software renderer.
        using (var path = new GraphicsPath())
        {
            path.AddEllipse(-width*.24f,-height*.24f,width*1.48f,height*1.48f);
            using (var light = new PathGradientBrush(path))
            {
                light.CenterPoint = new PointF(width*.32f,height*.3f);
                light.InterpolationColors = new ColorBlend {
                    Positions = new[] { 0f,.52f,1f },
                    Colors = new[] { Color.FromArgb(72,5,10,33),Color.FromArgb(0,38,48,69),
                        night ? Color.FromArgb(32,120,184,255) : Color.FromArgb(28,255,211,128) }
                };
                graphics.FillRectangle(light,0,0,width,height);
            }
        }
    }
    readonly StringFormat format = new StringFormat(StringFormat.GenericTypographic) {
        LineAlignment = StringAlignment.Center,
        FormatFlags = StringFormatFlags.NoWrap | StringFormatFlags.NoClip
    };
    readonly Pen pen = new Pen(Color.White);
    Graphics g;

    public void Paint(Graphics graphics, Chronicle game, float scale, float x, float y)
    {
        g = graphics;
        g.Clear(Color.Black);
        var state = g.Save();
        g.TranslateTransform(x, y);
        g.ScaleTransform(scale, scale);
        g.SetClip(new RectangleF(0, 0, 1280, 720));
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        g.InterpolationMode = InterpolationMode.Bilinear;
        game.Draw(this);
        g.Restore(state);
    }

    SolidBrush Brush(string hex)
    {
        if (!brushes.TryGetValue(hex, out var brush))
        {
            string digits = hex.TrimStart('#');
            uint rgba = uint.Parse(digits, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            if (digits.Length == 6) rgba = (rgba << 8) | 255;
            brush = new SolidBrush(Color.FromArgb((int)((rgba >> 8) | (rgba << 24))));
            brushes.Add(hex, brush);
        }
        return brush;
    }

    public override void Rect(float x, float y, float w, float h, string color)
    {
        if (w > 0 && h > 0) g.FillRectangle(Brush(color), x, y, w, h);
    }

    public override void Line(float x, float y, float x2, float y2, float width, string color)
    {
        pen.Color = Brush(color).Color;
        pen.Width = width;
        g.DrawLine(pen, x, y, x2, y2);
    }

    public override void Text(string label, float x, float y, float w, float h,
        int size, string color, int align = 0, bool bold = false, bool serif = false)
    {
        int key = size * 4 + (bold ? 2 : 0) + (serif ? 1 : 0);
        if (!fonts.TryGetValue(key, out var font))
        {
            font = new Font(serif ? "Batang" : "Malgun Gothic", size,
                bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);
            fonts.Add(key, font);
        }
        format.Alignment = (StringAlignment)align;
        g.DrawString(label, font, Brush(color), new RectangleF(x, y, w, h), format);
    }

    public override void Image(string asset, float x, float y, float w, float h)
    {
        if (!backgrounds.TryGetValue(asset, out var bitmap))
        {
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(asset + ".png"))
            using (var source = System.Drawing.Image.FromStream(stream))
            {
                bitmap = new Bitmap(source.Width, source.Height, PixelFormat.Format32bppPArgb);
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.DrawImageUnscaled(source, 0, 0);
                    if (asset != "Atlas")
                        Grade(graphics,source.Width,source.Height,asset == "Midnight" || asset == "Arcana");
                }
            }
            backgrounds.Add(asset, bitmap);
        }
        if (asset == "Atlas") g.DrawImage(bitmap, x, y, w, h);
        else
        {
            float drift = (float)Math.Sin(atmosphere.Elapsed.TotalSeconds*.23)*3;
            g.DrawImage(bitmap, x-5+drift, y-3, w+10, h+6);
        }
    }

    public void Dispose()
    {
        foreach (var source in backgrounds.Values) source.Dispose();
        foreach (var font in fonts.Values) font.Dispose();
        foreach (var brush in brushes.Values) brush.Dispose();
        pen.Dispose();
        format.Dispose();
    }
}

// Independent waveOut streams let the Windows mixer play effects over a gapless score.
sealed class SoundBank : IDisposable
{
    const int Rate = 22050;
    readonly Dictionary<string, Task<short[]>> music = new Dictionary<string, Task<short[]>>();
    readonly Dictionary<string, short[]> clips = new Dictionary<string, short[]>();
    readonly List<Voice> effects = new List<Voice>();
    Voice loop;
    string requested;
    bool muted;

    static short[] Pcm(float[] source)
    {
        short[] result = new short[source.Length];
        for (int i = 0; i < result.Length; ++i)
            result[i] = (short)(Math.Max(-1f, Math.Min(1f, source[i])) * 26000);
        return result;
    }

    public void Play(string cue)
    {
        if (cue == "mute")
        {
            muted = true;
            Stop();
            return;
        }
        if (cue == "tide" || cue == "battle")
        {
            muted = false;
            if (cue == requested) return;
            requested = cue;
            loop?.Dispose();
            loop = null;
            if (!music.ContainsKey(cue))
                music.Add(cue, Task.Run(() => Pcm(Score.Render(cue, Rate))));
        }
        else if (!muted && effects.Count < 10)
        {
            if (!clips.TryGetValue(cue, out var pcm))
            {
                pcm = Pcm(Chimes.Render(cue, Rate));
                clips.Add(cue, pcm);
            }
            effects.Add(new Voice(pcm, false));
        }
    }

    public void Pump()
    {
        if (loop == null && requested != null && music[requested].Status == TaskStatus.RanToCompletion)
            loop = new Voice(music[requested].Result, true);
        for (int i = effects.Count - 1; i >= 0; --i)
        {
            if (!effects[i].Finished) continue;
            effects[i].Dispose();
            effects.RemoveAt(i);
        }
    }

    void Stop()
    {
        requested = null;
        loop?.Dispose();
        loop = null;
        foreach (var sound in effects) sound.Dispose();
        effects.Clear();
    }

    public void Dispose() { Stop(); }

    sealed class Voice : IDisposable
    {
        [StructLayout(LayoutKind.Sequential, Pack = 2)]
        struct WaveFormat
        {
            public ushort Format, Channels;
            public uint Samples, Bytes;
            public ushort Alignment, Bits, Extra;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct WaveHeader
        {
            public IntPtr Data;
            public uint Length, Recorded;
            public IntPtr User;
            public uint Flags, Loops;
            public IntPtr Next, Reserved;
        }

        [DllImport("winmm.dll")] static extern uint waveOutOpen(out IntPtr handle, uint id, ref WaveFormat format, IntPtr callback, IntPtr instance, uint flags);
        [DllImport("winmm.dll")] static extern uint waveOutPrepareHeader(IntPtr handle, IntPtr header, int size);
        [DllImport("winmm.dll")] static extern uint waveOutWrite(IntPtr handle, IntPtr header, int size);
        [DllImport("winmm.dll")] static extern uint waveOutReset(IntPtr handle);
        [DllImport("winmm.dll")] static extern uint waveOutUnprepareHeader(IntPtr handle, IntPtr header, int size);
        [DllImport("winmm.dll")] static extern uint waveOutClose(IntPtr handle);

        static readonly int HeaderSize = Marshal.SizeOf(typeof(WaveHeader));
        static readonly int FlagsOffset = Marshal.OffsetOf(typeof(WaveHeader), "Flags").ToInt32();
        IntPtr handle, header;
        GCHandle pin;
        bool prepared;
        public bool Finished => header == IntPtr.Zero || (Marshal.ReadInt32(header, FlagsOffset) & 1) != 0;

        public Voice(short[] pcm, bool repeat)
        {
            WaveFormat format = new WaveFormat {
                Format = 1, Channels = 1, Samples = Rate, Bytes = 2 * Rate, Alignment = 2, Bits = 16
            };
            // No audio device is a valid configuration for the preview.
            if (pcm.Length == 0 || waveOutOpen(out handle, uint.MaxValue, ref format, IntPtr.Zero, IntPtr.Zero, 0) != 0) return;
            pin = GCHandle.Alloc(pcm, GCHandleType.Pinned);
            header = Marshal.AllocHGlobal(HeaderSize);
            Marshal.StructureToPtr(new WaveHeader {
                Data = pin.AddrOfPinnedObject(), Length = (uint)pcm.Length * 2,
                Loops = repeat ? uint.MaxValue : 0
            }, header, false);
            prepared = waveOutPrepareHeader(handle, header, HeaderSize) == 0;
            // WHDR_BEGINLOOP and WHDR_ENDLOOP mark a single, repeating PCM buffer.
            if (prepared && repeat) Marshal.WriteInt32(header, FlagsOffset, Marshal.ReadInt32(header, FlagsOffset) | 12);
            if (!prepared || waveOutWrite(handle, header, HeaderSize) != 0) Dispose();
        }

        public void Dispose()
        {
            if (header == IntPtr.Zero) return;
            waveOutReset(handle);
            if (prepared) waveOutUnprepareHeader(handle, header, HeaderSize);
            waveOutClose(handle);
            Marshal.FreeHGlobal(header);
            header = IntPtr.Zero;
            pin.Free();
        }
    }
}
