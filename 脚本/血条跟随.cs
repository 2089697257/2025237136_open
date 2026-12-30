using UnityEngine;

public class 血条跟随 : MonoBehaviour
{
    public Transform 血条Canvas;      // 拖入独立的血条 Canvas
    public Vector3 头顶偏移 = new Vector3(0, 0.55f, 0); // 根据角色高度调整

    void LateUpdate()
    {
        if (血条Canvas != null)
        {
            血条Canvas.position = transform.position + 头顶偏移;
        }
    }
}