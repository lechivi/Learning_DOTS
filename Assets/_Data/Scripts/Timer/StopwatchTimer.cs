using System;
using UnityEngine;

/// <summary>
/// Timer that counts up from zero to infinity.  Great for measuring durations.
/// </summary>
public class StopwatchTimer : Timer
{
    public Action OnTick = delegate { };

    public StopwatchTimer() : base(0) { }

    public override void Tick()
    {
        if (IsRunning)
        {
            CurrentTime += Time.deltaTime;
            OnTick.Invoke();
        }
    }

    public override bool IsFinished => false;
}