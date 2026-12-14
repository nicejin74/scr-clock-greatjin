namespace ClockSaver;

/// <summary>
/// WebView2가 마우스 이벤트를 가져가도 확실히 종료되도록 커서 위치를 직접 감시.
/// 책상 진동 같은 미세한 움직임은 무시한다.
/// </summary>
internal sealed class InputWatcher
{
    private const int Threshold = 12; // px
    private readonly Point _start = Cursor.Position;
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 100 };

    public event EventHandler? InputDetected;

    public InputWatcher()
    {
        _timer.Tick += (_, _) =>
        {
            var p = Cursor.Position;
            if (Math.Abs(p.X - _start.X) > Threshold || Math.Abs(p.Y - _start.Y) > Threshold)
            {
                _timer.Stop();
                InputDetected?.Invoke(this, EventArgs.Empty);
            }
        };
        _timer.Start();
    }
}
