using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 矩形血条控制器 : MonoBehaviour, 血量接口
{
    [Header("血条组件引用")]
    public Image 主血条;
    public Image 缓冲条;
    public Transform 角色;
    public TextMeshProUGUI 血量数字;

    [Header("血量参数设置")]
    public float 最大血量 = 3f;
    public float 每次加减血量 = 1f;

    [Header("缓冲平滑度")]
    public float 缓冲平滑速度 = 5f;
    public float 缓冲阈值 = 0.005f;

    private float 当前血量;
    private bool 已死亡 = false;

    void Start()
    {
        当前血量 = 最大血量;
        刷新主血条();
        缓冲条.fillAmount = 主血条.fillAmount;
        更新数字显示();
    }

    void Update()
    {
        if (已死亡) return;

        缓冲条.fillAmount = Mathf.Lerp(缓冲条.fillAmount, 主血条.fillAmount, 缓冲平滑速度 * Time.deltaTime);
        if (Mathf.Abs(缓冲条.fillAmount - 主血条.fillAmount) < 缓冲阈值)
            缓冲条.fillAmount = 主血条.fillAmount;
    }

    void 判断死亡()
    {
        if (当前血量 <= 0 && !已死亡)
        {
            已死亡 = true;
            // 通知玩家小怪死亡
            One player = FindObjectOfType<One>();
            if (player != null) player.小怪死亡();
            死亡冻结并渐消();
        }
    }

    void 死亡冻结并渐消()
    {
        if (角色 == null) return;

        if (角色.TryGetComponent<Collider2D>(out var 碰撞体))
            碰撞体.enabled = false;
        if (角色.TryGetComponent<Rigidbody2D>(out var 刚体))
        {
            刚体.velocity = Vector2.zero;
            刚体.angularVelocity = 0;
            刚体.isKinematic = true;
        }
        if (角色.TryGetComponent<Animator>(out var 动画器))
            动画器.enabled = false;

        MonoBehaviour[] 所有脚本 = 角色.GetComponents<MonoBehaviour>();
        foreach (var 脚本 in 所有脚本)
        {
            if (脚本 != this)
                脚本.enabled = false;
        }
        StartCoroutine(原地渐隐消失(角色));
    }

    IEnumerator 原地渐隐消失(Transform 角色)
    {
        SpriteRenderer 渲染器 = 角色.GetComponent<SpriteRenderer>();
        if (渲染器 == null)
        {
            yield return new WaitForSeconds(0.8f);
            Destroy(角色.gameObject);
            Destroy(gameObject);
            yield break;
        }
        float 透明度 = 1f;
        while (透明度 > 0)
        {
            透明度 -= Time.deltaTime * 1.2f;
            渲染器.color = new Color(渲染器.color.r, 渲染器.color.g, 渲染器.color.b, 透明度);
            yield return null;
        }
        Destroy(角色.gameObject);
        Destroy(gameObject);
    }

    void 刷新主血条()
    {
        主血条.fillAmount = Mathf.Clamp01(当前血量 / 最大血量);
        更新数字显示();
    }

    void 更新数字显示()
    {
        if (血量数字 != null)
            血量数字.text = $"{当前血量}";
    }

    public void 受到伤害(int 伤害值)
    {
        if (已死亡) return;
        当前血量 = Mathf.Max(当前血量 - 伤害值, 0f);
        刷新主血条();
        判断死亡();
    }

    public void Set血量(float 新血量)
    {
        当前血量 = Mathf.Clamp(新血量, 0f, 最大血量);
        刷新主血条();
        判断死亡();
    }
}