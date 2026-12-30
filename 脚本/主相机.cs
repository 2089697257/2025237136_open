using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform 角色;
    public float 平滑速度 = 15f;  // 跟随顺滑度

    public float 左边界 = -5.55f;  // 相机可到达的最左 X 坐标
    public float 右边界 = 5.55f;   // 相机可到达的最右 X 坐标

    private float 固定Y轴;
    private float 固定z轴;

    void Start()
    {
        固定Y轴 = transform.position.y;
        固定z轴 = transform.position.z;
    }

    void LateUpdate()
    {
        // 1. 计算原始目标位置（只改变 X）
        float 目标X = 角色.position.x;

        // 2. 限制目标 X 在边界内
        目标X = Mathf.Clamp(目标X, 左边界, 右边界);

        Vector3 目标位置 = new Vector3(目标X, 固定Y轴, 固定z轴);

        // 3. 平滑移动（Lerp 会让相机逐渐接近目标位置，但不会超过边界）
        transform.position = Vector3.Lerp(transform.position, 目标位置, 平滑速度 * Time.deltaTime);
    }
}