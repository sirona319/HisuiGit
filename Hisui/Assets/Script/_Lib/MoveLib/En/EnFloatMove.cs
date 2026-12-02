using UnityEngine;

public class EnFloatMove : BaseMove
{
    [SerializeField] float floatSpeed = 0.005f;
    [SerializeField] float rotSpeed = 10f;
    float elapsedTime = 0;

    Vector3 startPos;
    private void Start()
    {
        startPos = transform.position;
    }

    void FixedUpdate()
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

        transform.rotation = MyLib.TargetRotation2D((transform.position + Vector3.up), transform, rotSpeed);

    }
}
