using System.Collections.Generic;
using UnityEngine;

public class RandomSpawnChild : MonoBehaviour
{
    [SerializeField] GameObject[] spawnGoType;

    [SerializeField] int spawnNum;

    [SerializeField] float spawnRndRangeMax = 1;
    [SerializeField] float spawnRndTimeMax = 1;

    [SerializeField] List<Transform> movePoints;

    void Start()
    {

        //spawnNumの数だけ生成
        for (int i = 0; i < spawnNum; i++)
        {
            int rndType = Random.Range(0, spawnGoType.Length);
            Debug.Log(rndType);

            var rndTime = Random.Range(0, spawnRndTimeMax);
           // Debug.Log(rndTime+"rndTime");

            Vector3 t = transform.position;
            Vector3 randPos = new Vector3
                (Random.Range(t.x + -spawnRndRangeMax, t.x + spawnRndRangeMax),
                Random.Range(t.y + -spawnRndRangeMax, t.y + spawnRndRangeMax),
                Random.Range(t.z + -spawnRndRangeMax, t.z + spawnRndRangeMax));


            StartCoroutine(MyLib.DelayCoroutine(rndTime, () =>
            {
                Instantiate(spawnGoType[rndType], randPos, transform.rotation);
                //It.GetComponent<SpriteMove>().moveTrans = new List<Transform>(movePoints);
            }));




            // IEnumerator DelaySpawnWave()
            //{
            //    yield return new WaitForSeconds(rndTime);
            //    var It=Instantiate(spawnGoType[rndType], randPos, transform.rotation);
            //    //It.GetComponent<SpriteMove>().moveTrans.Clear();
            //    It.GetComponent<SpriteMove>().moveTrans = movePoints;


            //}
        }


    }



}
