using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;   // 重要！

public class 游戏内ui : MonoBehaviour
{
    public Button 暂停按钮;
    public TMP_Text 按钮文字;   // 改为 TMP_Text
    private bool 是否暂停 = false;

    void Start()
    {
        if (按钮文字 == null && 暂停按钮 != null)
            按钮文字 = 暂停按钮.GetComponentInChildren<TMP_Text>();
        更新按钮文字();
    }

    public void 切换暂停()
    {
        是否暂停 = !是否暂停;
        Time.timeScale = 是否暂停 ? 0 : 1;
        更新按钮文字();
    }

    private void 更新按钮文字()
    {
        if (按钮文字 != null)
            按钮文字.text = 是否暂停 ? "Resume" : "Pause";
    }

    public void 退出到主菜单()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("页面场景");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            切换暂停();
    }
}