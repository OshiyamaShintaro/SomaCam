using UnityEngine;
using UnityEngine.UI;


public class GuessAnswer : MonoBehaviour
{
    public GameObject objectA; // 一つ目のオブジェクト
    public GameObject objectB; // 二つ目のオブジェクト
    public float checkDistance = 1.0f; // 判定距離
    public Canvas DisplayCanvas; // 表示用のUIテキスト


    void Start()
    {
        // 初期状態でテキストを非表示にする
        if (DisplayCanvas != null)
        {
            DisplayCanvas.gameObject.SetActive(false);
        }
    }


    void Update()
    {
        // オブジェクトが設定されていない場合は何もしない
        if (objectA == null || objectB == null || DisplayCanvas == null)
            return;


        // 二つのオブジェクト間の距離を計算
        float distance = Vector3.Distance(objectA.transform.position, objectB.transform.position);


        // 距離が指定値以下でボタンが押されている間、テキストを表示
        if (distance <= checkDistance && OVRInput.Get(OVRInput.RawButton.LIndexTrigger))
        {
            //DisplayCanvas.Canvas = "赤パプリカ";
            DisplayCanvas.gameObject.SetActive(true);
        }
        else
        {
            // ボタンが離されたらテキストを非表示
            DisplayCanvas.gameObject.SetActive(false);
        }
    }
}