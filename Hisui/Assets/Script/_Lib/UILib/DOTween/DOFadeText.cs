using DG.Tweening;
using TMPro;
using UnityEngine;

public class DOFadeText : EffectBase
{

    //TextMeshProUGUIはCanvas用
    TextMeshProUGUI textUgui;

    [Range(0, 100f)]
    [SerializeField] float duration = 1f;
    [SerializeField] Ease easeType;

    [Range(0,1f)]
    [SerializeField] float targetAlpha = 1f;

    [SerializeField] bool isStart = true;

    void Start()
    {
        textUgui = GetComponent<TextMeshProUGUI>();

         if(isStart)
            ShowWindow();

    }

    public void ShowWindow()
    {
        var color = textUgui.color;
        color.a = targetAlpha;

        textUgui.DOColor(color, duration)
            .SetEase(easeType)
            .SetLink(gameObject)
            .OnComplete(() => {
                this.enabled = false;
                Complete();
            });
    }

    public void Skip()
    {
        if (IsComplete) return;

        textUgui.DOComplete();

        Complete();
        this.enabled = false;
    }

}
