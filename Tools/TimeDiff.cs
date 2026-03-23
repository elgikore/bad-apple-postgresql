using System.Diagnostics;

namespace BadApplePostgreSql.Tools;

public class TimeDiff
{
    private readonly Stopwatch _stopwatch = new Stopwatch();
    private long _lastFrameRenderTimeMs = 0;
    
    public void Start() { _stopwatch.Start(); }

    public void Stop()
    {
        _stopwatch.Stop();
        _stopwatch.Reset();
    }
    
    public string FormattedElapsedTime() { return _stopwatch.Elapsed.ToString(@"mm\:ss\.fff"); }
    
    public long GetLastFrameRenderMsAndUpdate()
    {
        long now = _stopwatch.ElapsedMilliseconds;
        long diffMs = now - _lastFrameRenderTimeMs;
        _lastFrameRenderTimeMs = now;
        
        return diffMs;
    }
}