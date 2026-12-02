using DG.Tweening;
using UnityEngine;

public class DOScale : EffectBase
{

    [SerializeField] float targetVal = 1f;


    [SerializeField] MonoBehaviour comp;
    [SerializeField] float enableTime = 1f;


    private void OnEnable()
    {
        gameObject.transform.DOScaleX(targetVal, 1f).onComplete = () =>
        {

            StartCoroutine(MyLib.DelayCoroutine(enableTime, () =>
            {
                Complete();
                //if(comp!=null)
                  //  comp.enabled = true;
            }));
        };
    }

}
