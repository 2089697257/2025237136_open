using UnityEngine;

public class 背景跟随移动 : MonoBehaviour
{
    public Transform 角色;
    private float 单张宽度;
    private float 固定Y;

    void Start()
    {
        单张宽度 = GetComponent<SpriteRenderer>().bounds.size.x;
        固定Y = transform.position.y;
    }

    void Update()
    {
        // 🔥 核心：和小球用同一个输入控制背景移动！
        float 水平输入 = Input.GetAxisRaw("Horizontal");
        if (角色.position.x%3 == 1f && 水平输入 == 1)
        {
            //transform.Translate(Vector3.left * 角色.GetComponent<One>().角色速度 * Time.deltaTime);
            transform.position += new Vector3(单张宽度 * 3, 0, 0);
        }
        
        // 固定Y轴、Z轴（不跳动、在小球后方）
        transform.position = new Vector3(transform.position.x, 固定Y, -5);

    }
}