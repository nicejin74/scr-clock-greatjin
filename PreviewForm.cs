using System.Runtime.InteropServices;

namespace ClockSaver;

/// <summary>화면보호기 설정 창의 작은 미리보기 화면 (/p 모드).</summary>
internal sealed class PreviewForm : Form
{
    private const int WS_CHILD = 0x40000000;
    private const int WS_VISIBLE = 0x10000000;

    private readonly IntPtr _parent;
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 1000 };

    public PreviewForm(IntPtr parent)
    {
        _parent = parent;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        BackColor = Color.Black;
        ShowInTaskbar = false;
        DoubleBuffered = true;

        GetClientRect(parent, out var r);
        Bounds = new Rectangle(0, 0, r.Right - r.Left, r.Bottom - r.Top);

        _timer.Tick += (_, _) =>
        {
            if (!IsWindow(_parent)) { Close(); return; } // 설정 창이 닫힘
            Invalidate();
        };
        _timer.Start();
    }

    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            cp.Parent = _parent;
            cp.Style = WS_CHILD | WS_VISIBLE;
            return cp;
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        ClockPainter.Draw(e.Graphics, ClientRectangle);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _timer.Dispose();
        base.Dispose(disposing);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT { public int Left, Top, Right, Bottom; }

    [DllImport("user32.dll")]
    private static extern bool GetClientRect(IntPtr hWnd, out RECT rect);

    [DllImport("user32.dll")]
    private static extern bool IsWindow(IntPtr hWnd);
}
