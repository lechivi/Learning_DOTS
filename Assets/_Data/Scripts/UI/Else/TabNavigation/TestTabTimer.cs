using UnityEngine;

public class TestTabTimer : MonoBehaviour
{
    private StopwatchTimer timer;
    
    void Start()
    {
        timer = new StopwatchTimer();
        timer.OnTick += () => UITabNavigation.HandleTabNavigation();
        timer.OnTimerStop += () => Debug.Log("Timer stopped");
        timer.Start();
    }
    
    [EasyButtons.Button]
    private void StopTimer()
    {
        timer.Stop();
    }
}
