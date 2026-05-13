using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum CameraType{
    Head,
    HandRight,
    HandLeft,
}
public class MoveView : MonoBehaviour
{
    public Camera HeadCamera;        // 頭（HMD）のカメラ
    public Camera RightHandCamera;  // 右手のカメラ
    /// <summary>
    /// 左手のカメラ
    /// </summary>
    public Camera LeftHandCamera;

    [SerializeField]
    //private bool isRightHandViewActive = true; // 初期状態: 右手視点
    private CameraType _cameraType = CameraType.Head;

    void Start()
    {
        // 初期設定: 右手のカメラを有効化、頭のカメラを無効化
        UpdateCameraStates(_cameraType);
    }

    void Update()
    {
        // Oculus右手コントローラーのAボタンを確認
        if (OVRInput.GetDown(OVRInput.Button.Three)) // Aボタンが押された瞬間を検出
        //if (Input.GetKeyDown(KeyCode.Space))
        {
            // 現在の視点を反転
            //isRightHandViewActive = !isRightHandViewActive;
            _cameraType = (_cameraType) switch {
                CameraType.Head => CameraType.HandLeft,
                CameraType.HandLeft => CameraType.HandRight,
                CameraType.HandRight => CameraType.Head,
                _ => CameraType.Head
            };

            // カメラの状態を更新
            UpdateCameraStates(_cameraType);
        }
    }

    // カメラの有効化・無効化を切り替えるメソッド
    private void UpdateCameraStates(CameraType type)
    {
        /*
        if (isRightHandViewActive)
        {
            // 右手のカメラを有効化し、頭のカメラを無効化
            RightHandCamera.enabled = true;
            //HeadCamera.enabled = false;
            HeadCamera.gameObject.SetActive(false);
        }
        else
        {
            // 頭のカメラを有効化し、右手のカメラを無効化
            //HeadCamera.enabled = true;
            RightHandCamera.enabled = false;
            HeadCamera.gameObject.SetActive(true);
        }
        */
        HeadCamera.gameObject.SetActive(type == CameraType.Head);
        RightHandCamera.enabled = type == CameraType.HandRight;
        LeftHandCamera.enabled = type == CameraType.HandLeft;

        // ログで現在の状態を確認
        //Debug.Log(isRightHandViewActive ? "Switched to Right Hand View" : "Switched to Head View");
        Debug.Log($"MoveView.UpdateCameraStates: type -> {type.ToString()}");
    }
}
