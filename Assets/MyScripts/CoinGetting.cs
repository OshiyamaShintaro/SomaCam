using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CoinGetting : MonoBehaviour
{
    public GameObject objectA; // 一つ目のオブジェクト
    public GameObject objectB; // 二つ目のオブジェクト
    public float checkDistance = 1.0f; // 判定距離
    public Text displayText; // 表示用のUIテキスト
    public AudioClip destroySound; // 再生するサウンド
    public float textDisplayDuration = 2.0f; // テキストを表示する時間

    private AudioSource audioSource; // オーディオソース

    void Start()
    {
        // AudioSourceを取得または追加
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // 初期状態でテキストを非表示にする
        if (displayText != null)
        {
            displayText.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        // オブジェクトが設定されていない場合は何もしない
        if (objectA == null || objectB == null)
            return;

        // 二つのオブジェクト間の距離を計算
        float distance = Vector3.Distance(objectA.transform.position, objectB.transform.position);

        // 距離が指定値以下の場合、objectAを削除してテキスト表示と音の再生を行う
        if (distance <= checkDistance && OVRInput.GetDown(OVRInput.RawButton.LIndexTrigger))
        {
            Destroy(objectA);
            Debug.Log("Object A has been destroyed!");

            // テキスト表示
            if (displayText != null)
            {
                displayText.text = "￥100";
                displayText.gameObject.SetActive(true);
                StartCoroutine(HideTextAfterDelay());
            }

            // 音の再生
            if (destroySound != null)
            {
                audioSource.PlayOneShot(destroySound);
            }
        }
    }

    // 一定時間後にテキストを非表示にするコルーチン
    private IEnumerator HideTextAfterDelay()
    {
        yield return new WaitForSeconds(textDisplayDuration);
        if (displayText != null)
        {
            displayText.gameObject.SetActive(false);
        }
    }
}
