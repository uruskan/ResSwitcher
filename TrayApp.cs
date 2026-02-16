using System.Runtime.InteropServices;

namespace ResSwitcher;

public class TrayApp : ApplicationContext
{
    private readonly NotifyIcon _trayIcon;
    private readonly ToolStripMenuItem _rustItem;
    private readonly ToolStripMenuItem _nativeItem;

    // --- Config: change these to your resolutions ---
    private const int RustWidth = 1600;
    private const int RustHeight = 1080;
    private const int NativeWidth = 2560;
    private const int NativeHeight = 1440;
    // ------------------------------------------------

    public TrayApp()
    {
        _rustItem = new ToolStripMenuItem($"Rust ({RustWidth}x{RustHeight})", null, OnRustClick);
        _nativeItem = new ToolStripMenuItem($"Native ({NativeWidth}x{NativeHeight})", null, OnNativeClick);

        var menu = new ContextMenuStrip();
        menu.Items.Add(_rustItem);
        menu.Items.Add(_nativeItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Exit", null, OnExit);

        _trayIcon = new NotifyIcon
        {
            Icon = CreateIcon(),
            Text = "ResSwitcher",
            Visible = true,
            ContextMenuStrip = menu
        };

        _trayIcon.MouseClick += OnTrayClick;
        UpdateCheckmarks();
    }

    private void OnTrayClick(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            // Left click = toggle between the two resolutions
            var (w, _) = GetCurrentResolution();
            if (w == RustWidth)
                SetResolution(NativeWidth, NativeHeight);
            else
                SetResolution(RustWidth, RustHeight);

            UpdateCheckmarks();
        }
    }

    private void OnRustClick(object? sender, EventArgs e)
    {
        SetResolution(RustWidth, RustHeight);
        UpdateCheckmarks();
    }

    private void OnNativeClick(object? sender, EventArgs e)
    {
        SetResolution(NativeWidth, NativeHeight);
        UpdateCheckmarks();
    }

    private void UpdateCheckmarks()
    {
        var (w, h) = GetCurrentResolution();
        _rustItem.Checked = (w == RustWidth && h == RustHeight);
        _nativeItem.Checked = (w == NativeWidth && h == NativeHeight);

        string label = (w == RustWidth && h == RustHeight) ? "RUST" : "NAT";
        _trayIcon.Text = $"ResSwitcher - {w}x{h}";
    }

    private void OnExit(object? sender, EventArgs e)
    {
        _trayIcon.Visible = false;
        _trayIcon.Dispose();
        Application.Exit();
    }

    // --- Win32 resolution change ---

    [DllImport("user32.dll")]
    private static extern int EnumDisplaySettingsW(string? deviceName, int modeNum, ref DEVMODE devMode);

    [DllImport("user32.dll")]
    private static extern int ChangeDisplaySettingsExW(string? deviceName, ref DEVMODE devMode, IntPtr hwnd, uint flags, IntPtr lParam);

    private const int ENUM_CURRENT_SETTINGS = -1;
    private const uint CDS_UPDATEREGISTRY = 0x01;
    private const uint CDS_GLOBAL = 0x08;

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct DEVMODE
    {
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
        public string dmDeviceName;
        public short dmSpecVersion;
        public short dmDriverVersion;
        public short dmSize;
        public short dmDriverExtra;
        public int dmFields;
        public int dmPositionX;
        public int dmPositionY;
        public int dmDisplayOrientation;
        public int dmDisplayFixedOutput;
        public short dmColor;
        public short dmDuplex;
        public short dmYResolution;
        public short dmTTOption;
        public short dmCollate;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
        public string dmFormName;
        public short dmLogPixels;
        public int dmBitsPerPel;
        public int dmPelsWidth;
        public int dmPelsHeight;
        public int dmDisplayFlags;
        public int dmDisplayFrequency;
        public int dmICMMethod;
        public int dmICMIntent;
        public int dmMediaType;
        public int dmDitherType;
        public int dmReserved1;
        public int dmReserved2;
        public int dmPanningWidth;
        public int dmPanningHeight;
    }

    private static (int width, int height) GetCurrentResolution()
    {
        var dm = new DEVMODE();
        dm.dmSize = (short)Marshal.SizeOf(typeof(DEVMODE));
        EnumDisplaySettingsW(null, ENUM_CURRENT_SETTINGS, ref dm);
        return (dm.dmPelsWidth, dm.dmPelsHeight);
    }

    private static void SetResolution(int width, int height)
    {
        var dm = new DEVMODE();
        dm.dmSize = (short)Marshal.SizeOf(typeof(DEVMODE));
        EnumDisplaySettingsW(null, ENUM_CURRENT_SETTINGS, ref dm);

        dm.dmPelsWidth = width;
        dm.dmPelsHeight = height;
        dm.dmFields = 0x80000 | 0x100000; // DM_PELSWIDTH | DM_PELSHEIGHT

        int result = ChangeDisplaySettingsExW(null, ref dm, IntPtr.Zero, CDS_UPDATEREGISTRY | CDS_GLOBAL, IntPtr.Zero);
        if (result != 0)
        {
            MessageBox.Show($"Failed to set resolution {width}x{height}.\nError code: {result}",
                "ResSwitcher", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // --- Generate a simple icon programmatically (no .ico file needed) ---
    private static Icon CreateIcon()
    {
        var bmp = new Bitmap(16, 16);
        using (var g = Graphics.FromImage(bmp))
        {
            g.Clear(Color.FromArgb(30, 30, 30));
            g.DrawRectangle(Pens.LimeGreen, 1, 1, 13, 13);
            using var font = new Font("Segoe UI", 7f, FontStyle.Bold);
            g.DrawString("R", font, Brushes.LimeGreen, 2, 1);
        }
        return Icon.FromHandle(bmp.GetHicon());
    }
}
