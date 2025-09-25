using System;
using UnityEngine;

/// <summary>
/// Timer that counts down from a specific value to zero.
/// </summary>
public class CountdownTimer : Timer
{
    public Action OnTick = delegate { };

    public CountdownTimer(float value) : base(value) { }

    public override void Tick()
    {
        if (IsRunning && CurrentTime > 0)
        {
            CurrentTime -= Time.deltaTime;
            OnTick.Invoke();
        }

        if (IsRunning && CurrentTime <= 0)
        {
            Stop();
        }
    }

    public override bool IsFinished => CurrentTime <= 0;
}