using UnityEngine;

public class JerryCircleMag : BaseJerryMag
{
    [SerializeField] AudioClip clip;
    AudioSource audioSource;

    float intervalTime = 1f;
    [SerializeField] float intervalTimeMax = 1f;

    [SerializeField] GameObject bullet;

    [SerializeField] Transform target;

    [SerializeField] int bulletNum = 35;

    float shotAngle = 0;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        if (target == null)
            target = GameObject.FindWithTag("Player").transform;
    }

    void Update()
    {
        if (target == null) return;

        intervalTime -= Time.deltaTime;

        if (intervalTime > 0) return;

        audioSource.PlayOneShot(clip);
        //MyLib.MyPlayOneSound(clip, audioSource); // 水滴
        CircleOneShot();

        intervalTime = intervalTimeMax;


    }

    void CircleOneShot()
    {
        shotAngle = 0;
        for (int i = 0; i <= bulletNum; i++)
        {
            shotAngle += 10;

            BulletAtk(shotAngle, transform.position, transform.rotation, bullet);

        }

    }

}
