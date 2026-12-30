using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class One : MonoBehaviour
{
    [Header("移动参数")]
    public float 角色速度 = 1.5f;
    public float 跳跃高度 = 4f;

    [Header("地面检测")]
    public Transform groundCheck;
    public float checkRadius = 0.1f;
    public LayerMask groundLayer;

    [Header("落地缓冲")]
    public float 落地缓冲时间 = 0.1f;

    [Header("起跳锁定")]
    public float 起跳锁定时间 = 0.08f;

    [Header("攻击")]
    public float 攻击冷却时间 = 0.5f;
    public Transform 攻击区域检测;
    public float 攻击检测半径 = 0.25f;
    public int 攻击伤害 = 1;
    private bool 攻击冷却中 = false;

    [Header("血量")]
    public Slider 血条滑块;
    public int 最大血量 = 10;
    public TextMeshProUGUI 血量数字;
    public Image 缓冲条;

    [Header("缓冲效果")]
    public float 缓冲速度 = 5f;
    public float 缓冲阈值 = 0.005f;

    [Header("死亡效果")]
    public GameObject 尸体预制体;
    public float 倒地旋转时间 = 0.3f;
    public GameObject 灵魂预制体;
    public float 灵魂上升高度 = 3f;
    public float 灵魂上升时间 = 1.5f;
    public float 灵魂X偏移 = 0f;
    private bool 已死亡 = false;

    [Header("Boss出现")]
    public GameObject Boss对象;
    private int 小怪死亡计数 = 0;
    private int 所需小怪总数 = 2;

    [Header("移动端控制")]
    public VirtualJoystick 摇杆;   // 虚拟摇杆组件

    private Rigidbody2D rb;
    private Animator 动画器;
    private float 水平输入;

    private bool 当前帧在地面;
    private bool 上一帧在地面;
    public bool 是否在地面 => 当前帧在地面;

    public enum 跳跃状态 { 落地, 一段跳, 二段跳 }
    private 跳跃状态 当前状态;

    private bool 落地冷却中 = false;
    private float 起跳时间 = -100f;

    private int 当前血量;
    public bool 是否已死亡 => 已死亡;

    private float 屏幕左边界 = -8.7f;
    private float 屏幕右边界 = 8.7f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        动画器 = GetComponent<Animator>();
        当前状态 = 跳跃状态.落地;

        当前血量 = 最大血量;
        血条滑块.maxValue = 最大血量;
        血条滑块.value = 当前血量;
        更新血量显示();

        if (缓冲条 != null)
            缓冲条.fillAmount = (float)当前血量 / 最大血量;
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (已死亡) return;
        if (col.gameObject.CompareTag("敌人"))
            掉血(1);
    }

    private void Update()
    {
        if (已死亡) return;

        if (缓冲条 != null)
        {
            float 目标百分比 = (float)当前血量 / 最大血量;
            if (目标百分比 > 缓冲条.fillAmount)
                缓冲条.fillAmount = 目标百分比;
            else
            {
                缓冲条.fillAmount = Mathf.Lerp(缓冲条.fillAmount, 目标百分比, 缓冲速度 * Time.deltaTime);
                if (Mathf.Abs(缓冲条.fillAmount - 目标百分比) < 缓冲阈值)
                    缓冲条.fillAmount = 目标百分比;
            }
        }

        // 获取水平输入：优先使用摇杆，否则用键盘
        if (摇杆 != null)
            水平输入 = 摇杆.水平;
        else
            水平输入 = Input.GetAxisRaw("Horizontal");

        if (水平输入 != 0)
        {
            float 原始X = Mathf.Abs(transform.localScale.x);
            transform.localScale = new Vector3(水平输入 > 0 ? 原始X : -原始X, transform.localScale.y, 1);
        }

        bool 最终地面值 = 当前帧在地面;
        if (Time.time - 起跳时间 < 起跳锁定时间)
            最终地面值 = false;

        动画器.SetBool("是否跑步", 水平输入 != 0);
        动画器.SetBool("在地面", 最终地面值);

        // 键盘攻击（保留调试）
        if (Input.GetKeyDown(KeyCode.Z) && !攻击冷却中)
            攻击按钮();

        // 键盘跳跃（保留调试）
        if (Input.GetKeyDown(KeyCode.Space) && !落地冷却中 && !攻击冷却中)
            跳跃按钮();

        if (Input.GetKeyDown(KeyCode.H))
        {
            当前血量 = Mathf.Max(当前血量 - 5, 0);
            血条滑块.value = 当前血量;
            更新血量显示();
        }
    }

    void FixedUpdate()
    {
        if (已死亡) return;

        当前帧在地面 = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer) != null;

        if (当前帧在地面 && !上一帧在地面)
        {
            if (!落地冷却中)
                StartCoroutine(落地缓冲());
        }
        上一帧在地面 = 当前帧在地面;

        rb.velocity = new Vector2(水平输入 * 角色速度, rb.velocity.y);

        Vector2 pos = rb.position;
        pos.x = Mathf.Clamp(pos.x, 屏幕左边界, 屏幕右边界);
        rb.position = pos;
    }

    IEnumerator 落地缓冲()
    {
        落地冷却中 = true;
        yield return new WaitForSeconds(落地缓冲时间);
        当前状态 = 跳跃状态.落地;
        落地冷却中 = false;
    }

    IEnumerator 攻击冷却恢复()
    {
        yield return new WaitForSeconds(攻击冷却时间);
        攻击冷却中 = false;
    }

    void 执行攻击判定()
    {
        if (攻击区域检测 == null)
        {
            Debug.LogWarning("未设置攻击区域检测点");
            return;
        }

        Collider2D[] 命中目标 = Physics2D.OverlapCircleAll(攻击区域检测.position, 攻击检测半径);
        foreach (var 目标 in 命中目标)
        {
            if (目标.CompareTag("敌人"))
            {
                敌人 敌人 = 目标.GetComponent<敌人>();
                if (敌人 != null && 敌人.血量组件 != null)
                {
                    if (敌人.血量组件 is 血量接口 生命接口)
                        生命接口.受到伤害(攻击伤害);
                    else
                        Debug.LogError($"敌人 {目标.name} 的血量组件没有实现血量接口");
                }
                else
                {
                    Debug.Log($"敌人 {目标.name} 没有找到血量组件");
                }
            }
            else if (目标.CompareTag("Boss"))
            {
                Boss血量 boss = 目标.GetComponent<Boss血量>();
                if (boss != null)
                    boss.受到伤害(攻击伤害);
                else
                    Debug.LogError($"Boss {目标.name} 没有找到 Boss 脚本");
            }
        }
    }

    void 执行跳跃()
    {
        if (当前状态 == 跳跃状态.二段跳) return;

        switch (当前状态)
        {
            case 跳跃状态.落地:
                rb.velocity = new Vector2(rb.velocity.x, 跳跃高度);
                当前状态 = 跳跃状态.一段跳;
                动画器.SetTrigger("跳跃");
                起跳时间 = Time.time;
                break;
            case 跳跃状态.一段跳:
                rb.velocity = new Vector2(rb.velocity.x, 跳跃高度);
                当前状态 = 跳跃状态.二段跳;
                动画器.SetTrigger("二段跳");
                起跳时间 = Time.time;
                break;
        }
    }

    // 供 UI 按钮调用的跳跃方法
    public void 跳跃按钮()
    {
        if (!落地冷却中 && !攻击冷却中)
            执行跳跃();
    }

    // 供 UI 按钮调用的攻击方法
    public void 攻击按钮()
    {
        if (!攻击冷却中)
        {
            攻击冷却中 = true;
            动画器.SetTrigger("攻击");
            执行攻击判定();
            StartCoroutine(攻击冷却恢复());
        }
    }

    public void 掉血(int 伤害值)
    {
        if (已死亡) return;
        当前血量 = Mathf.Clamp(当前血量 - 伤害值, 0, 最大血量);
        血条滑块.value = 当前血量;
        更新血量显示();
        if (当前血量 <= 0)
            死亡();
    }

    private void 死亡()
    {
        if (已死亡) return;
        已死亡 = true;

        StopAllCoroutines();

        this.enabled = false;
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.isKinematic = true;
        }
        Collider2D[] 碰撞体们 = GetComponents<Collider2D>();
        foreach (var col in 碰撞体们)
            col.enabled = false;
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
            sr.enabled = false;

        if (尸体预制体 != null)
        {
            GameObject 尸体 = Instantiate(尸体预制体, transform.position, Quaternion.identity);
            StartCoroutine(倒地旋转然后灵魂(尸体.transform));
        }
        else
        {
            Debug.LogWarning("未绑定尸体预制体");
        }
    }

    private IEnumerator 倒地旋转然后灵魂(Transform 尸体)
    {
        float 已过时间 = 0f;
        Quaternion 起始角度 = Quaternion.Euler(0, 0, 0);
        Quaternion 目标角度 = Quaternion.Euler(0, 0, 80);
        while (已过时间 < 倒地旋转时间)
        {
            已过时间 += Time.deltaTime;
            float t = 已过时间 / 倒地旋转时间;
            尸体.rotation = Quaternion.Lerp(起始角度, 目标角度, t);
            yield return null;
        }
        尸体.rotation = 目标角度;

        if (灵魂预制体 != null)
        {
            Vector3 灵魂位置 = transform.position + new Vector3(灵魂X偏移, 0.25f, 0);
            GameObject 灵魂 = Instantiate(灵魂预制体, 灵魂位置, Quaternion.identity);
            yield return StartCoroutine(灵魂上升(灵魂));
        }
        else
        {
            Debug.LogWarning("未绑定灵魂预制体");
        }
    }

    private IEnumerator 灵魂上升(GameObject 灵魂)
    {
        float 已过时间 = 0f;
        Vector3 起始位置 = 灵魂.transform.position;
        Vector3 目标位置 = 起始位置 + Vector3.up * 灵魂上升高度;
        SpriteRenderer 灵魂渲染 = 灵魂.GetComponent<SpriteRenderer>();
        Color 原始颜色 = 灵魂渲染 != null ? 灵魂渲染.color : Color.white;

        while (已过时间 < 灵魂上升时间)
        {
            已过时间 += Time.deltaTime;
            float t = 已过时间 / 灵魂上升时间;
            灵魂.transform.position = Vector3.Lerp(起始位置, 目标位置, t);
            if (灵魂渲染 != null)
            {
                float alpha = Mathf.Lerp(1f, 0f, t);
                灵魂渲染.color = new Color(原始颜色.r, 原始颜色.g, 原始颜色.b, alpha);
            }
            yield return null;
        }
        Destroy(灵魂);

        GameUI ui = FindObjectOfType<GameUI>();
        if (ui != null) ui.显示游戏结束();
    }

    private void 更新血量显示()
    {
        if (血量数字 != null)
            血量数字.text = $"{当前血量}";
    }

    public void 小怪死亡()
    {
        小怪死亡计数++;
        if (小怪死亡计数 >= 所需小怪总数 && Boss对象 != null)
        {
            Boss对象.SetActive(true);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
        }
        if (攻击区域检测 != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(攻击区域检测.position, 攻击检测半径);
        }
    }
}