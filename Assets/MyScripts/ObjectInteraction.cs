using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ObjectInteraction : MonoBehaviour
{
    public OVRInput.Controller rightController = OVRInput.Controller.RTouch; // 右コントローラー
    public OVRInput.Controller leftController = OVRInput.Controller.LTouch; // 左コントローラー
    public GameObject targetObject; // 対象となるオブジェクト
    public Text displayText; // UI テキストコンポーネント
    public float interactionDistance = 0.2f; // 判定距離

    void Update()
    {
        if (targetObject == null)
            return;

        // RTouchとターゲットオブジェクトの距離を計算
        Vector3 rightControllerPosition = OVRInput.GetLocalControllerPosition(rightController);
        float distance = Vector3.Distance(rightControllerPosition, targetObject.transform.position);

        // 距離が判定範囲内か確認
        if (distance <= interactionDistance)
        {
            // LTouchのトリガーを押した場合
            if (OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger, leftController))
            {
                // 「￥100」を表示
                displayText.text = "￥100";
                displayText.gameObject.SetActive(true);

                // 1秒後にUIを非表示にする
                StartCoroutine(HideTextAfterDelay(1.0f));

                // ターゲットオブジェクトを削除
                Destroy(targetObject);
            }
        }
    }

    // 指定秒数後にUIを非表示にするコルーチン
    IEnumerator HideTextAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        displayText.gameObject.SetActive(false);
    }
}
