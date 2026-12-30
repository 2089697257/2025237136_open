using UnityEngine;

public class 面向主相机 : MonoBehaviour
{
    void LateUpdate()
    {
        // 使血条正面始终面向摄像机
        transform.LookAt(Camera.main.transform);
        // UI 元素需要将正面（Z轴正方向）指向摄像机，但 LookAt 会使 Z 轴指向摄像机，导致 UI 背对，因此旋转180度
        transform.Rotate(0, 180, 0);
    }
}