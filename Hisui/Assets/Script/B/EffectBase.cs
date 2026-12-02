using System;
using UnityEngine;

public abstract class EffectBase : MonoBehaviour
{
    public bool IsComplete { get; private set; }

    public event Action OnComplete;

    protected void Complete()
    {
        if (IsComplete) return;

        IsComplete = true;
        OnComplete?.Invoke();
    }
}
