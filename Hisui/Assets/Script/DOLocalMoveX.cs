using DG.Tweening;
using System.Linq;
using UnityEngine;

public class DOLocalMoveX : EffectBase
{
    [SerializeField] float targetVal = 1f;
    [SerializeField] float moveTime = 1f;
    [SerializeField] float enableTime = 0f;

    [Header("移動後の起動コンポーネント")]
    [SerializeField] MonoBehaviour[] comp;

    private void OnEnable()
    {
        gameObject.transform.DOLocalMoveX(targetVal, moveTime).onComplete = () =>
        {

            StartCoroutine(MyLib.DelayCoroutine(enableTime, () =>
            {
                //if (comp[0] != null)
                 //   comp.ToList().ForEach(x => x.enabled=true);
                Complete();
            }));
        };
    }

}
