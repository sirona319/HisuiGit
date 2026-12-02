using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

//utility
public static class MyLib
{
    //9
    #region　便利な関数まとめ

    #region デバッグ
    public static void DebugInfo(GameObject go)
    {
        Debug.Log(go.name + " " + go.tag + " " + go.layer+ "\n"+ go.GetType().FullName);
    }
    #endregion

    #region  sin移動

    //AI
    public static Vector3 GetSinMovePosition(
        Vector3 startPos,
        float elapsedTime,
        Vector3 sinVector,
        Vector3 moveVector,
        float angularSpeed = 1f)
    {
        return startPos
            + sinVector * Mathf.Sin(elapsedTime * angularSpeed)
            + moveVector * elapsedTime;
    }

    //    if(sinType == SinType.Add)
    //    addSinTime = Time.deltaTime;
    //else if(sinType == SinType.Sub)
    //    addSinTime = -Time.deltaTime;


    //毎フレーム位置にSin値を加算しているため、位置が累積していく問題
    //上下　浮遊のような動き
    //public static void LoopMotionSinWait(float sinTime,Transform t,float addX,float addY)
    //{
    //    //float sin = Mathf.Sin(Time.time);
    //    float sin = Mathf.Sin(sinTime);
    //    t.position = new Vector3(t.position.x + (sin * addX), t.position.y+(sin * addY), 0);
    //}

    //Vector3で移動方向　周期的なカーブ移動
    //public static void LoopMotionSinVector(float sinTime, Transform t, Vector3 addVec/*float addX, float addY*/, Vector3 v)
    //{
    //    float sin = Mathf.Sin(sinTime);
    //    t.position = new Vector3(t.position.x + (sin * addVec.x), t.position.y + (sin * addVec.y), 0);

    //    var tp = t.position;
    //    tp += v;
    //    t.position = tp;

    //}

    //public static void LoopMotionCosVector(Transform t, Vector3 addVec/*float addX, float addY*/, Vector3 v)
    //{
    //    float sin = Mathf.Cos(Time.time);
    //    t.position = new Vector3(t.position.x + (sin * addVec.x), t.position.y + (sin * addVec.y), 0);

    //    var tp = t.position;
    //    tp += v;
    //    t.position = tp;

    //}

    #endregion

    #region　トリガー　判定


    public static void SetClickTrigger(EventTrigger.Entry clickEvent, EventTrigger trigger, Action action)
    {
        //clickEvent.callback.AddListener((eventData) => { action(); });
        clickEvent.callback.AddListener(_ => action?.Invoke());

        trigger.triggers.Add(clickEvent);
    }



    #endregion

    #region　キャラ

    /// <summary>
    /// 一番近い敵の座標を取得
    /// </summary>
    /// <param name="pos">プレイヤーなどのオブジェクト座標</param>
    /// <returns>一番近い敵の座標を返す</returns>
    //public static Vector3 EnemysNearVec(Vector3 pos)
    //{
    //    var Enemys = GameObject.FindGameObjectsWithTag("Enemy");
    //    if (Enemys.Length == 0)
    //        return Vector3.zero;

    //    Vector3 nearVec = Enemys[0].transform.position;
    //    float nearLen = Vector3.Distance(pos, nearVec);
    //    foreach (GameObject enemy in Enemys)
    //    {
    //        float enemyLen = Vector3.Distance(pos, enemy.transform.position);
    //        if (enemyLen <= nearLen)
    //        {
    //            nearVec = enemy.transform.position;
    //            nearLen = enemyLen;//距離の更新
    //        }
    //    }

    //    return nearVec;
    //}

    ///// 一番近い敵を返す
    //public static EnemyBase EnemysNearScr(Vector3 pos)
    //{
    //    var Enemys = GameObject.FindGameObjectsWithTag(TagName.Enemy);
    //    if (Enemys.Length == 0)
    //        return null;

    //    Vector3 nearVec = Enemys[0].transform.position;
    //    float nearLen = Vector3.Distance(pos, nearVec);
    //    EnemyBase saveEnemy = null;
    //    foreach (GameObject enemy in Enemys)
    //    {
    //        var baseEnemy = enemy.GetComponent<EnemyBase>();
    //        //敵が死んでいたら無効　
    //        //if (baseEnemy.GetState() == (int)EnemyStateController.EnemyStateType.EnemyStateChild_Dead)
    //        //{
    //            //baseEnemy.rockImage.enabled = false;
    //           // continue;
    //       // }

    //        float enemyLen = Vector3.Distance(pos, baseEnemy.transform.position);
    //        if (enemyLen <= nearLen)
    //        {
    //            //nearVec = baseEnemy.transform.position;

    //            nearLen = enemyLen;//距離の更新

    //            saveEnemy = baseEnemy;//距離が近い敵の保存
    //        }
    //    }

    //    return saveEnemy;
    //}

    /// 一番近いキャラオブジェクトを返す
    public static CharaBase CharaNearScr(Vector3 pos, string tagName)
    {
        var charas = GameObject.FindGameObjectsWithTag(tagName);
        float nearLen = float.PositiveInfinity;
        CharaBase saveChara = null;
        foreach (GameObject chara in charas)
        {
            if (!chara.TryGetComponent(out CharaBase baseChara))
                continue;

            float charaLen = (pos - baseChara.transform.position).sqrMagnitude;
            if (charaLen >= nearLen)
                continue;

            nearLen = charaLen;//距離の更新

            saveChara = baseChara;//距離が近い敵の保存

        }

        return saveChara;
    }

    #endregion


    #region 揺れ

    //public static void Shake(float duration, float magnitude)
    //{
    //    StartCoroutine(DoShake(duration, magnitude));
    //}
    //https://baba-s.hatenablog.com/entry/2018/03/14/170400
    //オブジェクトを揺らし使い方
    /*StartCoroutine(MyLib.DoShake(0.5f, new Vector3(0.1f, 0f, 0.1f), transform));*/
    public static IEnumerator DoShake(
        float duration,
        Vector3 magnitude,
        Transform trans)
    {
        Vector3 startPos = trans.localPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            Vector3 offset = new Vector3(
                Random.Range(-magnitude.x, magnitude.x),
                Random.Range(-magnitude.y, magnitude.y),
                Random.Range(-magnitude.z, magnitude.z)
            );

            trans.localPosition = startPos + offset;

            elapsed += Time.deltaTime;
            yield return null;
        }

        trans.localPosition = startPos;
    }


    //基準位置に戻さずランダム値を加算するため、徐々に位置がずれていきます
    //使い方　持続的に揺らすときなどに　Start関数などでループコルーチンを登録
    //const float power = 0.03f;
    //const int frame = 25;
    //StartCoroutine(MyLib.LoopDelayCoroutine(Time.deltaTime* frame, () =>
    //    {
    //    MyLib.DoShakeUpdate2D(power, transform);
    //}));
    public static void DoShakeUpdate2D(float magnitude, Transform trans,float zPos=0f)
    {

        var pos = trans.localPosition;


        var x = pos.x + Random.Range(-1f, 1f) * magnitude;
        var y = pos.y + Random.Range(-1f, 1f) * magnitude;

        trans.localPosition = new Vector3(x, y, zPos);


    }

    public static void DoShakeFromStartPos2D(
    Vector3 startPos, float magnitude, Transform trans)
    {
        float x = startPos.x + Random.Range(-1f, 1f) * magnitude;
        float y = startPos.y + Random.Range(-1f, 1f) * magnitude;

        trans.localPosition = new Vector3(x, y, startPos.z);
    }

    #endregion

    #region 回転

    public static Quaternion TargetRotation(Transform target, Transform myTrans, float rotSpeed, Vector3 axis)
    {
        //方向を向く回転の処理
        return TargetRotation(
            target.position,
            myTrans,
            rotSpeed,
            axis
        );

    }

    //Prefabをつかい内部のオブジェクトを前方方向に向かせて  transform.forward　で使用する方法もある
    public static Quaternion TargetRotation(Vector3 targetPos, Transform myTrans, float rotSpeed, Vector3 axis)
    {
        //方向を向く回転の処理
        var dir = targetPos - myTrans.position;

        if (dir.sqrMagnitude < 0.0001f)
            return myTrans.rotation;

        var lookAtRotation = Quaternion.LookRotation(dir, axis);

        return Quaternion.RotateTowards(myTrans.rotation, lookAtRotation, Time.deltaTime * rotSpeed);

    }

    public static Quaternion TargetRotationSprite3D(Vector3 targetPos, Transform myTrans, float interpolant)
    {
        //方向を向く回転の処理
        var dir = targetPos - myTrans.position;

        if (dir.sqrMagnitude < 0.0001f)
            return myTrans.rotation;

        Quaternion targetRot = Quaternion.LookRotation(dir) * Quaternion.Euler(0, -90, 0);
        return Quaternion.RotateTowards(myTrans.rotation, targetRot, Time.deltaTime * interpolant);

    }

    //AI
    public static Quaternion TargetRotation2D(
        Vector3 targetPos,
        Transform myTrans,
        float rotSpeed = 180f)
    {
        Vector2 dir = targetPos - myTrans.position;

        if (dir.sqrMagnitude < 0.0001f)
            return myTrans.rotation;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;

        Quaternion targetRot = Quaternion.Euler(0, 0, angle);

        return Quaternion.RotateTowards(
            myTrans.rotation,
            targetRot,
            rotSpeed * Time.deltaTime
        );
    }

    public static float GetTargetAngle2D(Vector3 targetPos, Transform myTrans)
    {
        Vector2 direction = targetPos - myTrans.position;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;//ターゲットへの角度を取得する

        return angle;
    }

    public static Vector2 SetVelocityAngle2DSpeed(float angle,float speed = 1f)
    {
        float rad = angle * Mathf.Deg2Rad;

        return new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * speed;
    }

    //Vector3用　引数
    //public static Vector2 SetVelocityAngle2D(Vector3 velocity, float angle, float speed)
    //{
    //    // X方向の移動量を設定する
    //    velocity.x = speed * Mathf.Cos(angle * Mathf.Deg2Rad);

    //    // Y方向の移動量を設定する
    //    velocity.y = speed * Mathf.Sin(angle * Mathf.Deg2Rad);

    //    return velocity;
    //}


    #endregion

    #region カメラ

    /// <summary>
    /// メインカメラからレイを飛ばして確認
    /// 映っているかの確認
    /// どちらも成功したらtrueを返す関数
    /// </summary>
    /// <param name="target"></param>
    /// <returns></returns>
    public static bool FrontCameraDrawObject(Vector3 target)
    {

        Vector3 cameraPos = Camera.main.transform.position;
        Vector3 targetDir = target - cameraPos;
        //レイの描画
        Debug.DrawRay(cameraPos, targetDir, Color.red);

        //カメラ内かどうかを判定
        var vp = Camera.main.WorldToViewportPoint(target);
        bool isActive = vp.x >= -0.5f && vp.x <= 1.5f && vp.y >= -0.5f && vp.y <= 1.5f && vp.z >= -0.5f;
        //bool isActive = vp.x >= -1.5f && vp.x <= 1.5f && vp.y >= -1.5f && vp.y <= 1.5f && vp.z >= -1.5f;
        if (isActive==false)
            return isActive;


        var ray = new Ray(cameraPos, targetDir);
        //レイの長さ
        float rayDistance = targetDir.magnitude;
        if (Physics.Raycast(ray, out RaycastHit hit, rayDistance))
        {
            //壁判定用
            if (hit.collider.gameObject.CompareTag("Block"))
                isActive = false;

        }

        return isActive;
    }

    public static bool IsVisibleByCamera(Vector3 target)
    {
        Vector3 viewPos = Camera.main.WorldToViewportPoint(target);
        // viewPosのx座標とy座標が0以上1以下かつzが0以上だったらみえる
        if (viewPos.x >= 0 && viewPos.x <= 1 &&
            viewPos.y >= 0 && viewPos.y <= 1 && viewPos.z >= 0)
        {
            //Debug.Log("カメラ内");
            return true;
        }
        else
        {
           // Debug.Log("カメラ外");
            return false;
        }
    }

    public static void TargetCamera(GameObject target,Transform tr,float interpolant)
    {
        var eDir = target.transform.position - tr.position;

        var elookAtRotation = Quaternion.LookRotation(eDir, Vector3.up);

        //const float INTERPOLANT = 5f;補間関数
        tr.rotation = Quaternion.Lerp(tr.rotation, elookAtRotation, Time.deltaTime * interpolant);
    }

    #endregion

    #region　レイ


    //    ・レイヤー
    //default	                        LayerMask = 0
    //0	                            対象レイヤーなし
    //Physics2D.DefaultRaycastLayers  Ignore Raycast以外
    //Physics2D.AllLayers 全レイヤー


    //AI

    //if (GetMouseRaycast(out RaycastHit hit))
    //{
    //    Vector3 pos = new Vector3(
    //        hit.point.x,
    //        0f,
    //        hit.point.z
    //    );
    //}
    /// <summary>
    /// マウス位置からRaycastを実行する
    /// </summary>
    /// <returns>オブジェクトに当たった場合 true</returns>
    public static bool GetMouseRaycast(
        out RaycastHit hit,
        float distance = 1000f,
        int layerMask = Physics.DefaultRaycastLayers,
        bool debugDraw = false)
    {
        hit = default;

        // Camera取得
        Camera cam = Camera.main;
        if (cam == null || Mouse.current == null)
            return false;

        // Ray生成
        Ray ray = cam.ScreenPointToRay(
            Mouse.current.position.ReadValue()
        );

        // Ray表示
        if (debugDraw)
            Debug.DrawRay(
                ray.origin,
                ray.direction * distance,
                Color.red,
                50f,
                false);

        return Physics.Raycast(
            ray,
            out hit,
            distance,
            layerMask);

    }


    /// <summary>
    /// マウス位置から2D Raycastを実行する Ai
    /// </summary>
    public static bool GetMouseRaycast2D(
        out RaycastHit2D hit,
        float distance = 1000f,
        int layerMask = Physics2D.DefaultRaycastLayers,
        bool debugDraw = false)
    {
        hit = default;

        Camera cam = Camera.main;
        if (cam == null || Mouse.current == null)
            return false;

        Ray ray = cam.ScreenPointToRay(
            Mouse.current.position.ReadValue()
        );

        if (debugDraw)
            Debug.DrawRay(ray.origin, ray.direction * distance, Color.red);

        hit = Physics2D.GetRayIntersection(ray, distance, layerMask);

        return hit.collider != null;
    }



    ////レイの表示Scene右上の球体Gizmob Onにする 使わない？
    //public static GameObject DebugRayViewCameraPosZ(bool DebugDraw = true)
    //{
    //    const float distance = 1000;   // 飛ばす&表示するRayの長さ
    //    const float duration = 50; // 表示期間（秒）

    //    Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

    //    if (DebugDraw)
    //        Debug.DrawRay(ray.origin, ray.direction * distance, Color.red, duration, false);

    //    RaycastHit hit = new RaycastHit();
    //    if (Physics.Raycast(ray, out hit, distance))
    //    {

    //        if (DebugDraw)
    //            Debug.Log(hit.collider.gameObject.name);

    //    }

    //    return hit.collider.gameObject;
    //}

    ////レイの表示Scene右上の球体Gizmob Onにする 座標を返す　オブジェクトがあたっていないときは飛ばした先の座標を返す　使わない？
    //public static Vector3 DebugRayViewCameraPosXZ(bool DebugDraw = true)
    //{
    //    const float distance = 1000;   // 飛ばす&表示するRayの長さ
    //    const float duration = 50; // 表示期間（秒）

    //    Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

    //    if (DebugDraw)
    //        Debug.DrawRay(ray.origin, ray.direction * distance, Color.red, duration, false);

    //    var hit = new RaycastHit();
    //    if (Physics.Raycast(ray, out hit, distance))
    //    {
    //        if (DebugDraw)
    //            Debug.Log(hit.collider.gameObject.name);

    //        return new Vector3(hit.point.x, 0f, hit.point.z);
    //    }

    //    return Vector3.zero;
    //}

    ////特定のレイヤーのみ
    ////public static GameObject DebugRayViewCameraPosZLayer(string layerName = "", bool DebugDraw = true)
    ////{
    ////    const float distance = 1000f;
    ////    const float duration = 50f;

    ////    Camera mainCam = Camera.main;
    ////    if (mainCam == null) return null;

    ////    Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

    ////    if (DebugDraw)
    ////    {
    ////        Debug.DrawRay(ray.origin, ray.direction * distance, Color.red, duration, false);
    ////    }

    ////    // レイヤーマスクの作成（引数が空なら全レイヤーを対象にする）
    ////    int layerMask = string.IsNullOrEmpty(layerName) ? Physics.DefaultRaycastLayers : 1 << LayerMask.NameToLayer(layerName);

    ////    // 引数に layerMask を追加
    ////    if (Physics.Raycast(ray, out RaycastHit hit, distance, layerMask))
    ////    {
    ////        if (DebugDraw) Debug.Log($"Hit [{layerName}]: {hit.collider.gameObject.name}");
    ////        return hit.collider.gameObject;
    ////    }

    ////    return null;
    ////}

    ////AI
    ////使わない


    ////
    //public static GameObject DebugRayViewCameraPosZLayer(
    //params string[] layerNames)
    //{
    //    //使わない
    //    return DebugRayViewCameraPosZLayer(true, layerNames);
    //}

    ////(1 << LayerMask.NameToLayer("Enemy")) | (1 << LayerMask.NameToLayer("NPC"))    //使わない
    ////AI
    //public static GameObject DebugRayViewCameraPosZLayer(
    //    bool debugDraw = true,
    //    params string[] layerNames)
    //{
    //    const float distance = 1000f;
    //    const float duration = 50f;

    //    Camera mainCam = Camera.main;
    //    if (mainCam == null || Mouse.current == null)
    //        return null;

    //    Vector2 mousePos = Mouse.current.position.ReadValue();
    //    Ray ray = mainCam.ScreenPointToRay(mousePos);

    //    if (debugDraw)
    //        Debug.DrawRay(ray.origin, ray.direction * distance, Color.red, duration);

    //    int layerMask = layerNames == null || layerNames.Length == 0
    //        ? Physics.DefaultRaycastLayers
    //        : LayerMask.GetMask(layerNames);

    //    if (!Physics.Raycast(ray, out RaycastHit hit, distance, layerMask))
    //        return null;

    //    if (debugDraw)
    //        Debug.Log($"Hit [{string.Join(", ", layerNames)}]: {hit.collider.gameObject.name}");

    //    return hit.collider.gameObject;
    //}

    //public static int GetLayerMask(params string[] layerNames)
    //{
    //    return LayerMask.GetMask(layerNames);
    //}

    //メインカメラのZ位置 cameraZ
    //public static GameObject DebugRayViewCameraZ(float cameraZ)
    //{
    //    Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, cameraZ));

    //    Vector3 targetDir = worldPos + new Vector3(0, 0, 100f);//(MousePos + Vector3.forward) - MousePos;

    //    //Debug.DrawRay(worldPos, targetDir * 100, Color.red, 100, false);        //レイの描画


    //    float distance = 1000;   // 飛ばす&表示するRayの長さ
    //    float duration = 50; // 表示期間（秒）

    //    Ray ray = Camera.main.ScreenPointToRay(worldPos);
    //    Debug.DrawRay(ray.origin, ray.direction * distance, Color.red, duration, false);

    //    RaycastHit hit = new RaycastHit();
    //    if (Physics.Raycast(ray, out hit, distance))
    //    {
    //        GameObject hitObject = hit.collider.gameObject;
    //        Debug.Log(hitObject.name);

    //        return hitObject;
    //    }

    //    return null;
    //}

    #endregion

    #region　コルーチン


    /*            
    StartCoroutine(MyLib.DelayCoroutine(1.5f, () =>
    {
        GameObject.FindGameObjectWithTag("TurnMgr").GetComponent<TurnMgr>().ChangeEnemyTurn(true);
        isTurnChange = false;
    }));
     */


    /// <summary>
    /// 一定時間後に処理を呼び出すコルーチン
    /// </summary>
    /// <param name="seconds">秒</param>
    /// <param name="action">関数内の処理</param>
    /// <returns></returns>
    public static IEnumerator DelayCoroutine(float seconds, Action action)
    {
        yield return new WaitForSeconds(seconds);
        action?.Invoke();
    }

    /// <summary>
    /// 条件がtrueなら呼び出すコルーチン
    /// </summary>
    /// <param name="seconds">秒</param>
    /// <param name="action">関数内の処理</param>
    /// <returns></returns>
    //public static IEnumerator DelayCoroutineIfUntil(bool flg, Action action)
    //{

    //    yield return new WaitUntil(() => flg);//trueなら


    //    action?.Invoke();
    //}

    //public static IEnumerator DelayCoroutineIfWhile(bool IfBreak, Action action)
    //{

    //    yield return new WaitWhile(() => IfBreak);//While  falseで実行

    //    action?.Invoke();

    //    yield break;
    //}

    /// <summary>
    /// 一定時間後に処理を定期的に呼び出すコルーチン　存在する限りずっと
    /// </summary>
    /// <param name="seconds">秒</param>
    /// <param name="action">関数内の処理</param>
    /// <returns></returns>
    public static IEnumerator LoopDelayCoroutine(float seconds, Action action)
    {
        while(true)
        {
            
            yield return new WaitForSeconds(seconds);
            action?.Invoke();

        }

    }

    //StartCoroutine(MyLib.LoopDelayCoroutineIf(
    //    () => isLoop,
    //    () => Debug.Log("実行"),
    //    1f
    //));
    public static IEnumerator LoopDelayCoroutineIf(
    Func<bool> condition, Action action, float seconds = 0)
    {
        while (condition())
        {
            yield return new WaitForSeconds(seconds);

            if (!condition())
                yield break;

            action?.Invoke();
        }
    }

    public static IEnumerator DelayCoroutineIf(
    Func<bool> condition, Action action, float seconds = 0)
    {
        if (!condition())
            yield break;

        yield return new WaitForSeconds(seconds);

        if (!condition())
            yield break;

        action?.Invoke();
    }

    /// <summary>
    /// 一定時間後に処理を定期的に呼び出すコルーチン　条件ででループ終了
    /// </summary>
    /// <param name="seconds">秒</param>
    /// <param name="action">関数内の処理</param>
    /// <returns></returns>
    //public static IEnumerator LoopDelayCoroutineIf(bool IfBreak, Action action, float seconds=0, string debug ="クラス名など")
    //{
    //    while (IfBreak)
    //    {
    //        //if (!IfBreak)
    //         //   break;

    //        yield return new WaitForSeconds(seconds);
    //        action?.Invoke();



    //    }

    //    Debug.Log(debug);

    //}


    /// <summary>
    /// 条件がtrueなら呼び出すコルーチン
    /// </summary>
    /// <param name="seconds">秒</param>
    /// <param name="action">関数内の処理</param>
    /// <returns></returns>
    //public static IEnumerator BoolDelayCoroutine(bool flg, Action action, float seconds = 0f)
    //{
    //    yield return new WaitForSeconds(seconds);

    //    yield return new WaitUntil(() => flg);//trueなら通る
    //    //yield return new WaitWhile(()=>flg);falseなら

    //    //yield return new WaitForSeconds(seconds);

    //    action?.Invoke();
    //}



    #endregion


    #endregion
}