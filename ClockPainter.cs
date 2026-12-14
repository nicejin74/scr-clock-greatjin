using System.Drawing.Text;

namespace ClockSaver;

/// <summary>WebView2를 쓸 수 없을 때(미리보기, 런타임 없음, 로딩 중) 그리는 단순한 시계.</summary>
internal static class ClockPainter
{
    public static void Draw(Graphics g, Rectangle area)
    {
        if (area.Width <= 0 || area.Height <= 0) return;

        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        var text = DateTime.Now.ToString("HH:mm");
        var size = Math.Max(6f, area.Height * 0.28f);

        using var font = new Font("Segoe UI Light", size, GraphicsUnit.Pixel);
        using var brush = new SolidBrush(Color.FromArgb(235, 235, 235));
        using var format = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center,
        };
        g.DrawString(text, font, brush, area, format);
    }
}
