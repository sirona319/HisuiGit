using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;

public class TimelineControl : MonoBehaviour
{
    public bool isPlayTrigger = false;
    bool isPlay = false;


    PlayableDirector playableDirector;
    // Start is called before the first frame update
    void Start()
    {
        playableDirector = gameObject.GetComponent<PlayableDirector>();
    }

    // Update is called once per frame
    void Update()
    {

        //範囲内に入ったらプレイヤーを止めて　メッセージ再生
        if (isPlayTrigger && !isPlay)
        {
            playableDirector.Play();
            isPlay = true;
        }


        if (!isPlay) return;

#if ENABLE_INPUT_SYSTEM
        // New input system backends are enabled.
        if (Mouse.current.leftButton.wasPressedThisFrame)
            playableDirector.Resume();

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            //Resume　再開
            playableDirector.Resume();


        }
#endif


    }

    public void FlgReset()
    {
        isPlayTrigger = false;
        isPlay = false;
    }

    public void FlgActive()
    {
        isPlayTrigger = true;
    }
}
