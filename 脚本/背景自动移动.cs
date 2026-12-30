using UnityEngine;

public class 背景自动移动 : MonoBehaviour
{
    public Transform 小球;
    // 单张背景的宽度
    private float 单张宽度;
    private float 固定Y;

    void Start()
    {
        // 自动获取背景宽度
        单张宽度 = GetComponent<SpriteRenderer>().bounds.size.x;
        固定Y = transform.position.y;
    }

    void Update()
    {
        float 水平输入 = Input.GetAxisRaw("Horizontal");
        if (小球.position.x >= 0 && 水平输入 == 1)
        {
            // 背景向左移动
            transform.Translate(Vector3.left * 小球.GetComponent<One>().角色速度 * Time.deltaTime);
            // 仅加保险：锁死Y/Z轴，不抖动、不挡小球
            transform.position = new Vector3(transform.position.x, 固定Y, -5);
        }
        // 核心：移出屏幕后，瞬移到最右侧（3张图循环）
        if (transform.position.x < -单张宽度*1.5)
        {
            transform.position += new Vector3(单张宽度 * 3, 0, 0);
        }
    }
}