using UnityEngine;
using UnityEngine.InputSystem;
//using UnityEngine.InputSystem; ProjectSetting→Player→OtherSettings→ActiveInputHandlingをInputSystemPackageにする必要がある
public class MouseControl : MonoBehaviour
{
    public GameObject selectObj;

    [SerializeField] float XLIMIT = 8.5f;
  //  [SerializeField] float YLIMIT = 0f;
    [SerializeField] float ZLIMIT = 8.5f;

    [SerializeField] bool selectObjMove=false;

    void Update()
    {

        SetlectObjMove();
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            //MyLib.DebugRayViewCameraZ();

            int mask = LayerMask.GetMask("Enemy");


            if (MyLib.GetMouseRaycast(out var hit, 1000, mask, true))
            {
                //selectObj = hit.transform.gameObject;

                Debug.Log(hit.collider.name);
            }

            //selectObj = MyLib.DebugRayViewCameraPosZ();

            if (selectObj!= null )
            if(selectObj.isStatic)
            {
                selectObj = null;
            }
        }

       
    }

    void SetlectObjMove()
    {
        if (!Mouse.current.leftButton.isPressed) return;
        if (selectObj == null) return;
        if (!selectObjMove) return;
        const float SPEED = 0.4f;



        //selectObj.transform.position=
        selectObj.transform.position += Camera.main.transform.right * Input.GetAxis("Mouse X") * SPEED +
            Camera.main.transform.up * Input.GetAxis("Mouse Y") * SPEED;

        selectObj.transform.position = MoveLimit(selectObj.transform.position);
    }

    Vector3 MoveLimit(Vector3 pos)
    {

        //Vector3 resultPos = pos;
        pos.x = Mathf.Clamp(pos.x, -XLIMIT, XLIMIT);
        pos.z = Mathf.Clamp(pos.z, -ZLIMIT, ZLIMIT);

        return pos;
    }
}
