static void LogMessage(object? sender, ThresholdReachedEventArgs e)
{
    Console.WriteLine($"Log: threshold {e.Threshold} reached at {e.CurrentValue}.");
}

static void AlertUser(object? sender, ThresholdReachedEventArgs e)
{
    Console.WriteLine("Alert: counter reached the trigger value.");
}

var counter = new Counter(5);
counter.ThresholdReached += LogMessage;
counter.ThresholdReached += AlertUser;

for (var i = 0; i < 6; i++)
{
    counter.Increment();
    Console.WriteLine($"Counter incremented to {i + 1}");
}
public delegate void ThresholdReachedHandler(object? sender, ThresholdReachedEventArgs e);

public sealed class ThresholdReachedEventArgs : EventArgs
{
    public int Threshold { get; }
    public int CurrentValue { get; }

    public ThresholdReachedEventArgs(int threshold, int currentValue)
    {
        Threshold = threshold;
        CurrentValue = currentValue;
    }
}

public sealed class Counter
{
    public event ThresholdReachedHandler? ThresholdReached;
    private readonly int _threshold;
    private int _count;

    public Counter(int threshold)
    {
        _threshold = threshold;
    }

    public void Increment()
    {
        _count++;
        if (_count >= _threshold)
        {
            ThresholdReached?.Invoke(this, new ThresholdReachedEventArgs(_threshold, _count));
        }
    }
}


