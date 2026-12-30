using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Boss血量 : MonoBehaviour
{
    [Header("血量设置")]
    public int 最大血量 = 30;
    public float 当前血量;   // public 以便外部访问
    public Slider 主血条Slider;
    public Image 缓冲条Image;
    public TextMeshProUGUI 血量数字;

    [Header("缓冲效果")]
    public float 缓冲速度 = 5f;
    public float 缓冲阈值 = 0.005f;

    private bool 已死亡 = false;
    public bool 是否已死亡 => 已死亡;

    private Boss行为 boss行为;

    void Start()
    {
        boss行为 = GetComponent<Boss行为>();
        if (boss行为 == null) Debug.LogError("未找到 Boss行为 组件！");

        当前血量 = 最大血量;
        主血条Slider.maxValue = 最大血量;
        主血条Slider.value = 当前血量;
        更新UI();
    }

    void Update()
    {
        if (已死亡) return;
        if (缓冲条Image != null)
        {
            float 目标 = (float)当前血量 / 最大血量;
            if (目标 > 缓冲条Image.fillAmount)
                缓冲条Image.fillAmount = 目标;
            else
            {
                缓冲条Image.fillAmount = Mathf.Lerp(缓冲条Image.fillAmount, 目标, 缓冲速度 * Time.deltaTime);
                if (Mathf.Abs(缓冲条Image.fillAmount - 目标) < 缓冲阈值)
                    缓冲条Image.fillAmount = 目标;
            }
        }
    }

    public void 受到伤害(int 伤害值)
    {
        if (已死亡) return;
        int 旧血量 = (int)当前血量;
        当前血量 = Mathf.Max(当前血量 - 伤害值, 0);
        主血条Slider.value = 当前血量;
        更新UI();

        int 损失血量 = (int)(旧血量 - 当前血量);
        Debug.Log($"Boss受到伤害 {伤害值}，旧血量={旧血量}，新血量={当前血量}，损失血量={损失血量}");

        if (boss行为 != null && !已死亡 && 损失血量 > 0)
        {
            for (int i = 0; i < 损失血量; i++)
            {
                Debug.Log($"调用增加属性，第 {i + 1} 次");
                boss行为.增加移速();
                boss行为.增加攻击力();
            }
        }

        if (当前血量 <= 0) 死亡();
    }

    void 更新UI()
    {
        if (血量数字 != null) 血量数字.text = $"{当前血量}/{最大血量}";
    }

    void 死亡()
    {
        已死亡 = true;
        主血条Slider?.gameObject.SetActive(false);
        缓冲条Image?.gameObject.SetActive(false);
        血量数字?.gameObject.SetActive(false);
        if (boss行为 != null) boss行为.触发死亡();
        else Destroy(gameObject, 1.5f);
    }

    void OnEnable()
    {
        if (主血条Slider != null) 主血条Slider.gameObject.SetActive(true);
        if (缓冲条Image != null) 缓冲条Image.gameObject.SetActive(true);
        if (血量数字 != null) 血量数字.gameObject.SetActive(true);
    }

    void OnDisable()
    {
        if (主血条Slider != null) 主血条Slider.gameObject.SetActive(false);
        if (缓冲条Image != null) 缓冲条Image.gameObject.SetActive(false);
        if (血量数字 != null) 血量数字.gameObject.SetActive(false);
    }
}