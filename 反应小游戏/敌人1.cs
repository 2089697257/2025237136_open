using UnityEngine;
using System.Collections;

public class 敌人 : MonoBehaviour
{
    [Header("移动速度")]
    public float 移动速度 = 1.2f;

    [Header("追踪设置")]
    public Transform 玩家;           // 拖入玩家的 Transform
    public float 追踪距离 = 2f;      // 当与玩家距离小于此值时开始追踪

    [Header("碰撞转向冷却")]
    public float 转向冷却时间 = 0.2f;

    [Header("持续伤害")]
    public float 伤害间隔 = 0.5f;
    public float 伤害范围半径 = 0.6f;

    [Header("血量组件（独立血条）")]
    public MonoBehaviour 血量组件;

    private Rigidbody2D rb;
    private bool 面向右 = true;
    private bool 正在追踪 = false;
    private float 下次伤害时间 = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        // 获取玩家脚本，检查玩家是否存活
        One 玩家脚本 = null;
        bool 玩家存活 = false;
        if (玩家 != null)
        {
            玩家脚本 = 玩家.GetComponent<One>();
            if (玩家脚本 != null)
                玩家存活 = !玩家脚本.是否已死亡;
        }

        // ========== 1. 持续伤害检测（仅当玩家存活） ==========
        if (玩家存活 && Time.time >= 下次伤害时间)
        {
            float 距离 = Vector2.Distance(rb.position, 玩家.position);
            if (距离 <= 伤害范围半径)
            {
                玩家脚本.掉血(1);
                Debug.Log($"持续扣血，距离={距离}");
            }
            下次伤害时间 = Time.time + 伤害间隔;
        }

        // ========== 2. 移动逻辑 ==========
        if (玩家 == null || !玩家存活)
        {
            // 玩家不存在或已死亡：执行巡逻（简单左右移动）
            float 当前速度 = 面向右 ? 移动速度 : -移动速度;
            rb.velocity = new Vector2(当前速度, 0);
            return;
        }

        float 水平距离 = Mathf.Abs(rb.position.x - 玩家.position.x);
        bool 玩家在追踪范围内 = 水平距离 < 追踪距离 && (玩家.position.y <= rb.position.y);
        正在追踪 = 玩家在追踪范围内;

        if (正在追踪)
        {
            int 方向 = 玩家.position.x > rb.position.x ? 1 : -1;
            rb.velocity = new Vector2(方向 * 移动速度, 0);
            if ((方向 == 1 && !面向右) || (方向 == -1 && 面向右))
            {
                面向右 = !面向右;
                Vector3 scale = transform.localScale;
                scale.x = Mathf.Abs(scale.x) * (面向右 ? 1 : -1);
                transform.localScale = scale;
            }
        }
        else
        {
            // 巡逻：简单左右移动
            float 当前速度 = 面向右 ? 移动速度 : -移动速度;
            rb.velocity = new Vector2(当前速度, 0);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (玩家 != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, 追踪距离);
        }
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 伤害范围半径);
    }
}