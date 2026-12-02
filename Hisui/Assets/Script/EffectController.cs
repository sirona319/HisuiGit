using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public class EffectController : MonoBehaviour
{
    [SerializeField] EffectBase[] effects;

    [SerializeField] UnityEvent onAllComplete;

    bool IsComplete;

    private void Start()
    {
        foreach (var effect in effects)
        {
            effect.OnComplete += CheckComplete;
        }

        CheckComplete();
    }

    void CheckComplete()
    {
        if (IsComplete) return;

        if (effects.Any(x => x == null || !x.IsComplete))
            return;

        IsComplete = true;
        onAllComplete?.Invoke();
    }
}