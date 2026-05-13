using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShowManual : MonoBehaviour
{
    public Canvas DisplayCanvas0; // 表示用のUIテキスト0
    public Canvas DisplayCanvas1; // 表示用のUIテキスト1
    public Canvas DisplayCanvas2; // 表示用のUIテキスト2

    void Start()
    {
        // 初期状態でCanvasを非表示にする
        if (DisplayCanvas0 != null)
        {
            DisplayCanvas0.gameObject.SetActive(false);
        }

        if (DisplayCanvas1 != null)
        {
            DisplayCanvas1.gameObject.SetActive(false);
        }

        if (DisplayCanvas2 != null)
        {
            DisplayCanvas2.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        // Canvasが設定されていない場合は何もしない
        if (DisplayCanvas0 == null || DisplayCanvas1 == null || DisplayCanvas2 == null)
            return;

        // ボタンが押されている間、Canvasを表示
        if (OVRInput.Get(OVRInput.Button.Four))
        {
            DisplayCanvas0.gameObject.SetActive(true);
            DisplayCanvas1.gameObject.SetActive(true);
            DisplayCanvas2.gameObject.SetActive(true);
        }
        else
        {
            // ボタンが離されたらCanvasを非表示
            DisplayCanvas0.gameObject.SetActive(false);
            DisplayCanvas1.gameObject.SetActive(false);
            DisplayCanvas2.gameObject.SetActive(false);
        }
    }
}
