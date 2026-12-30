using UnityEngine;
using UnityEngine.SceneManagement;

public class GameUI : MonoBehaviour
{
    public GameObject 游戏结束面板;   // 拖入 GameOverPanel
    public GameObject 胜利面板;       // 拖入 VictoryPanel

    void Start()
    {
        if (游戏结束面板 != null) 游戏结束面板.SetActive(false);
        if (胜利面板 != null) 胜利面板.SetActive(false);
    }

    public void 显示游戏结束()
    {
        if (游戏结束面板 != null) 游戏结束面板.SetActive(true);
        Time.timeScale = 0; // 暂停游戏
    }

    public void 显示胜利()
    {
        Debug.Log("显示胜利被调用");
        if (胜利面板 != null) 胜利面板.SetActive(true);
        Time.timeScale = 0;
    }

    public void 重新开始()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void 返回主菜单()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("页面场景");
    }
}