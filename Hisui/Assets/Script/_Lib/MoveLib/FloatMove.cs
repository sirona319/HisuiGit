using UnityEngine;

public class FloatMove : BaseMove
{
    [SerializeField] float floatSpeed = 0.005f;
    const float rotSpeed = 5f;
    float elapsedTime = 0;

    Vector3 startPos;
    private void Start()
    {
        startPos = transform.position;
    }


    public override void Initialize()
    {
    }

    public override void MoveEnter()
    {

    }

    public override void MoveUpdate()
    {

        elapsedTime += Time.deltaTime;
        //エネミーにトレイルレンダーがついている場合持続する
        //MyLib.LoopMotionSinWait(sinTime, transform, 0, floatSpeed);
        transform.position = MyLib.GetSinMovePosition(
            startPos,
            elapsedTime,
            Vector3.up * 0.5f,
            Vector3.zero
        );

        //ワールド座標　上方向を向かせる
        //float targetAngle = MyLib.GetTargetAngle((transform.position + Vector3.up), transform);

        //var velocity = MyLib.SetVelocityAngle2D(targetAngle);

        transform.rotation = MyLib.TargetRotation2D((transform.position + Vector3.up), transform, rotSpeed);

    }
}
