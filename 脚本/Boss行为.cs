using UnityEngine;
using System.Collections;

public class Boss行为 : MonoBehaviour
{
    [Header("移动参数")]
    public float 基础移动速度 = 0.6f;
    public float 理想距离 = 3f;

    [Header("攻击参数")]
    public int 碰撞伤害 = 1;
    public Transform 玩家;

    [Header("远程攻击")]
    public GameObject 子弹预制体;
    public float 远程攻击间隔 = 2f;
    private float 远程攻击冷却 = 0f;
    private float 登场时间;

    [Header("死亡效果")]
    public GameObject 头部预制体;

    [Header("动画")]
    public Animator 动画器;

    [Header("瞬移技能")]
    public float 瞬移冷却时间 = 10f;
    private float 瞬移冷却计时 = 0f;

    private Boss血量 血量组件;
    private Rigidbody2D rb;
    private bool 已触发半血击退 = false;

    private float 额外移速加成 = 0f;
    private float 额外攻击加成 = 0f;
    private int 基础子弹伤害 = 2;
    private float 子弹飞行速度 = 5f;   // 默认值，会从子弹预制体读取

    public float 当前移动速度 => 基础移动速度 + 额外移速加成;
    public float 当前子弹伤害 => 基础子弹伤害 + 额外攻击加成;

    void OnEnable()
    {
        登场时间 = Time.time;
    }

    void Start()
    {
        血量组件 = GetComponent<Boss血量>();
        rb = GetComponent<Rigidbody2D>();
        if (玩家 == null)
            玩家 = GameObject.FindGameObjectWithTag("玩家")?.transform;

        if (动画器 != null)
            动画器.SetBool("boss移动", false);

        if (子弹预制体 != null)
        {
            骷髅 子弹脚本 = 子弹预制体.GetComponent<骷髅>();
            if (子弹脚本 != null)
            {
                基础子弹伤害 = 子弹脚本.伤害;
                子弹飞行速度 = 子弹脚本.飞行速度;
            }
        }

        Debug.Log($"Boss初始速度: {当前移动速度}, 初始子弹伤害: {当前子弹伤害}, 子弹速度: {子弹飞行速度}");
    }

    public void 增加移速()
    {
        额外移速加成 += 0.1f;
        Debug.Log($"Boss移速增加，当前速度={当前移动速度}");
    }

    public void 增加攻击力()
    {
        额外攻击加成 += 0.1f;
        Debug.Log($"Boss攻击力增加，当前子弹伤害={当前子弹伤害}");
    }

    void FixedUpdate()
    {
        if (血量组件 != null && 血量组件.是否已死亡) return;

        One 玩家脚本 = null;
        if (玩家 != null)
            玩家脚本 = 玩家.GetComponent<One>();
        bool 玩家存活 = 玩家脚本 != null && !玩家脚本.是否已死亡;

        if (!玩家存活)
        {
            if (rb != null) rb.velocity = Vector2.zero;
            if (动画器 != null) 动画器.SetBool("boss移动", false);
            远程攻击冷却 = 远程攻击间隔;
            return;
        }

        if (瞬移冷却计时 > 0)
            瞬移冷却计时 -= Time.fixedDeltaTime;

        float 水平距离 = Mathf.Abs(rb.position.x - 玩家.position.x);
        bool 正在移动 = false;

        // 风筝逻辑：只改变水平速度
        if (水平距离 > 理想距离 + 0.5f)
        {
            float 方向 = Mathf.Sign(玩家.position.x - rb.position.x);
            rb.velocity = new Vector2(方向 * 当前移动速度, 0f);
            正在移动 = true;
        }
        else if (水平距离 < 理想距离 - 0.5f)
        {
            float 方向 = Mathf.Sign(rb.position.x - 玩家.position.x);
            rb.velocity = new Vector2(方向 * 当前移动速度, 0f);
            正在移动 = true;
        }
        else
        {
            rb.velocity = Vector2.zero;
            正在移动 = false;
        }

        // 瞬移技能（水平距离<1且冷却完毕）
        if (水平距离 < 1f && 瞬移冷却计时 <= 0f)
        {
            执行瞬移();
            瞬移冷却计时 = 瞬移冷却时间;
        }

        if (动画器 != null)
            动画器.SetBool("boss移动", 正在移动);

        // 面向玩家（X轴）
        if (玩家.position.x > transform.position.x)
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, 1);
        else if (玩家.position.x < transform.position.x)
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, 1);

        // 远程攻击（登场后3秒内不能发射）
        if (远程攻击冷却 <= 0f && (Time.time - 登场时间) >= 3f)
        {
            if (子弹预制体 != null)
            {
                // 获取玩家速度
                Vector2 玩家速度 = Vector2.zero;
                Rigidbody2D 玩家刚体 = 玩家.GetComponent<Rigidbody2D>();
                if (玩家刚体 != null) 玩家速度 = 玩家刚体.velocity;

                // 计算子弹预计飞行时间（假设子弹速度恒定）
                Vector2 当前距离 = (Vector2)玩家.position - (Vector2)transform.position;
                float 距离 = 当前距离.magnitude;
                float 飞行时间 = 距离 / 子弹飞行速度;
                // 限制最大预测时间（防止太远预测过头）
                float 最大预测时间 = 0.5f;
                if (飞行时间 > 最大预测时间) 飞行时间 = 最大预测时间;

                // 预测玩家位置
                Vector2 预测位置 = (Vector2)玩家.position + 玩家速度 * 飞行时间;

                // 计算子弹方向（从Boss指向预测位置，并向下偏移）
                Vector2 方向 = (预测位置 - (Vector2)transform.position).normalized;
                方向.y -= 0.2f;   // 保留向下偏移
                if (方向.sqrMagnitude > 0.0001f) 方向.Normalize();

                Vector3 发射位置 = transform.position + new Vector3(0, 0.5f, 0);
                GameObject 子弹 = Instantiate(子弹预制体, 发射位置, Quaternion.identity);
                骷髅 子弹脚本 = 子弹.GetComponent<骷髅>();
                if (子弹脚本 != null)
                {
                    子弹脚本.伤害 = Mathf.RoundToInt(当前子弹伤害);
                    子弹脚本.设置方向(方向);
                    Debug.Log($"发射子弹（预判飞行时间={飞行时间:F2}秒），伤害={子弹脚本.伤害}");
                }
            }
            远程攻击冷却 = 远程攻击间隔;
        }
        else
        {
            if (远程攻击冷却 > 0)
                远程攻击冷却 -= Time.fixedDeltaTime;
        }

        // 半血击退（仅一次）
        if (!已触发半血击退 && 血量组件 != null && 血量组件.当前血量 <= 血量组件.最大血量 / 2f)
        {
            已触发半血击退 = true;
            执行击退();
        }
    }

    private void 执行瞬移()
    {
        if (玩家 == null) return;
        float 玩家面向 = 玩家.localScale.x > 0 ? 1 : -1;
        Vector2 身后位置 = (Vector2)玩家.position + new Vector2(-玩家面向 * 2f, 0);
        身后位置.x = Mathf.Clamp(身后位置.x, -8.5f, 8.5f);
        身后位置.y = transform.position.y;   // 保持当前高度
        transform.position = 身后位置;
        if (rb != null) rb.velocity = Vector2.zero;
        Debug.Log("Boss瞬移到玩家身后，冷却开始");
    }

    private void 执行击退()
    {
        if (玩家 == null) return;
        Vector2 方向 = (玩家.position - transform.position).normalized;
        Vector2 新位置 = (Vector2)玩家.position + 方向 * 6f;
        玩家.position = 新位置;
        Debug.Log("半血击退触发：玩家被弹飞6单位");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (血量组件 != null && 血量组件.是否已死亡) return;
        if (collision.gameObject.CompareTag("玩家"))
        {
            One player = collision.gameObject.GetComponent<One>();
            if (player != null && !player.是否已死亡)
                player.掉血(碰撞伤害);
        }
    }

    public void 触发死亡()
    {
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.isKinematic = true;
        }
        Collider2D[] cols = GetComponents<Collider2D>();
        foreach (var col in cols) col.enabled = false;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.enabled = false;

        GameObject 头部 = null;
        if (头部预制体 != null)
        {
            Vector3 头部位置 = transform.position + new Vector3(0, 0.5f, 0);
            头部 = Instantiate(头部预制体, 头部位置, Quaternion.identity);
            float 方向 = Mathf.Sign(transform.localScale.x);
            Vector3 头部缩放 = 头部.transform.localScale;
            头部缩放.x = Mathf.Abs(头部缩放.x) * 方向;
            头部.transform.localScale = 头部缩放;
            Destroy(头部, 2f);
        }

        StartCoroutine(延迟显示胜利UIAndDestroy());
    }

    private IEnumerator 延迟显示胜利UIAndDestroy()
    {
        yield return new WaitForSecondsRealtime(2f);
        GameUI ui = FindObjectOfType<GameUI>();
        if (ui != null) ui.显示胜利();
        Destroy(gameObject);
    }
}