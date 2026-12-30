using UnityEngine;

public class 骷髅 : MonoBehaviour
{
    public int 伤害 = 2;
    public float 飞行速度 = 5f;
    public float 存活时间 = 3f;
    public float 命中半径 = 0.3f;

    private Rigidbody2D rb;
    private Transform 玩家;

    void Awake()
    {
        // 在 Awake 中获取组件，确保早于 Start
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError("【骷髅】子弹缺少 Rigidbody2D 组件，将无法移动！");
            Destroy(gameObject);
            return;
        }
        // 可选：设置刚体类型为运动学（如果希望代码控制速度且不受物理影响）
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    void Start()
    {
        玩家 = GameObject.FindGameObjectWithTag("玩家")?.transform;
        Destroy(gameObject, 存活时间);
    }

    public void 设置方向(Vector2 方向)
    {
        if (rb == null)
        {
            Debug.LogError("【骷髅】设置方向时 rb 为空，请确保预制体有 Rigidbody2D 组件");
            return;
        }
        rb.velocity = 方向 * 飞行速度;
    }

    void Update()
    {
        if (玩家 == null) return;
        float 距离 = Vector2.Distance(transform.position, 玩家.position);
        if (距离 <= 命中半径)
        {
            One 玩家脚本 = 玩家.GetComponent<One>();
            if (玩家脚本 != null)
                玩家脚本.掉血(伤害);
            Destroy(gameObject);
        }
    }
}