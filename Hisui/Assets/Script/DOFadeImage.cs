using DG.Tweening;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class DOFadeImage : EffectBase
{
    //Image
    [SerializeField] Image[] image;

    [Range(0, 100f)]
    [SerializeField] float duration = 1f;
    [SerializeField] Ease easeType;

    [Range(0, 1f)]
    [SerializeField] float targetAlpha = 1f;

    [SerializeField] bool isStart = true;

    //bool IsShowEnd = false;
    void Start()
    {

        if (isStart)
            ShowWindow();

    }

    public void ShowWindow()
    {
        image.ToList().ForEach(x  =>
        {

            var color = x.color;
            color.a = targetAlpha;

            x.DOColor(color, duration)
                .SetEase(easeType)
                .SetLink(gameObject)
                .OnComplete(() => {
                    this.enabled = false;
                   // IsShowEnd = true;
                    Complete();
                });
        });

    }

    public void Skip()
    {
        if (IsComplete) return;

       // IsShowEnd = true;
        //ShowWindow();
        Complete();

        image.ToList().ForEach(x =>
        {
            x.DOComplete();

        });

        this.enabled = false;
    }
}
