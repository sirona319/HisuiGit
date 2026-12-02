using UnityEngine;

public class TitleSwordRot : MonoBehaviour
{

    // Update is called once per frame
    void Update()
    {
        const float ROLLSPEED = 7f;
        var rot = Quaternion.AngleAxis(ROLLSPEED, Vector3.right);

        transform.rotation = transform.rotation * rot;
    }
}
