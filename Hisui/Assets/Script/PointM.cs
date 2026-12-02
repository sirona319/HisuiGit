using System.Collections.Generic;
using UnityEngine;

public class PointM : BaseMove
{
    [SerializeField] protected List<Transform> moveTrans;
    [SerializeField] List<float> endLength;
    [SerializeField] float speed = 4f;

    protected int targetNo = 0;

    Vector3 direction;
    void Start()
    {
        direction = (moveTrans[targetNo].position - transform.position).normalized;
    }

    void Update()
    {

        PointUpdate();

    }

    void PointUpdate()
    {

        transform.position += direction * speed * Time.deltaTime;

        float len = Vector3.Distance(transform.position, moveTrans[targetNo].position);
        if (len >= endLength[targetNo]) return;

        targetNo++;
        if (targetNo > moveTrans.Count - 1)
            Destroy(gameObject);

    }

}
