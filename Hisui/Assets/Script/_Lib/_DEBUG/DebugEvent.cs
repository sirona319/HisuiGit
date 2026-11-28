using UnityEngine;
using UnityEngine.Events;

public class DebugEvent : MonoBehaviour
{

    public UnityEvent[] OnDebug;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        foreach (var debugEvent in OnDebug)
        {
            debugEvent?.Invoke();
        }

    }

}
