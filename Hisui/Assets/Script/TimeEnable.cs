using System.Linq;
using UnityEngine;
using static Unity.Burst.Intrinsics.X86.Avx;

public class TimeEnable : MonoBehaviour
{

    [SerializeField]float activeTime = 1f;

    [SerializeField] MonoBehaviour[] comps;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(MyLib.DelayCoroutine(activeTime, () =>
        {
            comps.ToList().ForEach(x => x.enabled = false);

        }));

        
    }

    // Update is called once per frame
    //void Update()
    //{
    //    activeTime -= Time.deltaTime;

    //    if (activeTime > 0)
    //    {

    //    }
    //}
}
