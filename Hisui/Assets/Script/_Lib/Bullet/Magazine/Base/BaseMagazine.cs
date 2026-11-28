using UnityEngine;

public abstract class BaseMagazine : MonoBehaviour
{

    public virtual void Initialize() { }

    public virtual void MagazineEnter() { }

    public virtual void MagazineUpdate() { }

    [SerializeField] protected float bulletSpeed = 5f;

    protected virtual GameObject BulletAtk(float angle, Vector3 pos, Quaternion rot, GameObject charaBullet = null)
    {

        if (charaBullet == null) return null;

        charaBullet.transform.position = pos;
        charaBullet.transform.rotation = rot;
        var bullet = Instantiate(charaBullet);

        // var bullet = poolCtr.GetGameObject(charaBullet,pos,rot);//Instantiate(charaBullet);


        // 自分のプールを登録する
        //var release = bullet.GetComponent<ReleaseDestroyer>();
        //release.pool = poolCtr;
        // if (bullet.GetComponent<NormalBullet>() != null)
        // {
        var normalBullet = bullet.GetComponent<NormalBullet>();
            normalBullet.SetSpeed(bulletSpeed);
            normalBullet.angle = angle;
            normalBullet.BulletInit();
       // }

        return bullet;
    }
}
