using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 环形缓冲血条优化版 : MonoBehaviour, 血量接口
{
    [Header("组件引用")]
    public Slider 主血条Slider;
    public Image 缓冲条Image;
    public Transform 角色本体;
    public TextMeshProUGUI 血量数字;

    [Header("缓冲设置")]
    [Range(0.1f, 10f)] public float 缓冲平滑速度 = 5f;
    public float 缓冲阈值 = 0.005f;

    [Header("血量设置")]
    public float 最大血量 = 5f;
    public float 每次加减血量 = 1f;

    [Header("死亡效果")]
    public float 渐隐速度 = 1.2f;

    private float 当前血量;
    private float 当前缓冲百分比 = 1f;
    private bool 已死亡 = false;

    void Start()
    {
        当前血量 = 最大血量;
        当前缓冲百分比 = 1f;
        主血条Slider.maxValue = 最大血量;
        主血条Slider.value = 当前血量;
        缓冲条Image.fillAmount = 当前缓冲百分比;
        更新数字显示();
    }

    void Update()
    {
        if (已死亡) return;

        float 目标百分比 = Mathf.Clamp01(当前血量 / 最大血量);
        当前缓冲百分比 = Mathf.Lerp(当前缓冲百分比, 目标百分比, 缓冲平滑速度 * Time.deltaTime);
        if (Mathf.Abs(当前缓冲百分比 - 目标百分比) < 缓冲阈值)
            当前缓冲百分比 = 目标百分比;

        缓冲条Image.fillAmount = 当前缓冲百分比;
    }

    void 判断死亡()
    {
        if (当前血量 <= 0 && !已死亡)
        {
            已死亡 = true;
            // 通知玩家小怪死亡
            One player = FindObjectOfType<One>();
            if (player != null) player.小怪死亡();
            死亡彻底执行();
        }
    }

    void 死亡彻底执行()
    {
        if (角色本体 == null)
        {
            Destroy(gameObject);
            return;
        }

        if (角色本体.TryGetComponent<Collider2D>(out var col))
            col.enabled = false;
        if (角色本体.TryGetComponent<Rigidbody2D>(out var rb))
        {
            rb.velocity = Vector2.zero;
            rb.isKinematic = true;
        }
        if (角色本体.TryGetComponent<Animator>(out var anim))
            anim.enabled = false;

        foreach (var script in 角色本体.GetComponents<MonoBehaviour>())
        {
            if (script != this) script.enabled = false;
        }

        StartCoroutine(渐隐后同步销毁());
    }

    IEnumerator 渐隐后同步销毁()
    {
        SpriteRenderer sr = 角色本体.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            float a = 1;
            while (a > 0)
            {
                a -= Time.deltaTime * 渐隐速度;
                sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, a);
                yield return null;
            }
        }
        else
        {
            yield return new WaitForSeconds(0.8f);
        }
        Destroy(角色本体.gameObject);
        Destroy(gameObject);
    }

    void 更新数字显示()
    {
        if (血量数字 != null)
            血量数字.text = $"{当前血量}";
    }

    public void 受到伤害(int 伤害值)
    {
        if (已死亡) return;
        当前血量 = Mathf.Max(当前血量 - 伤害值, 0);
        主血条Slider.value = 当前血量;
        更新数字显示();
        判断死亡();
    }

    public void Set血量(float 新血量)
    {
        if (已死亡) return;
        当前血量 = Mathf.Clamp(新血量, 0, 最大血量);
        主血条Slider.value = 当前血量;
        更新数字显示();
        判断死亡();
    }
}