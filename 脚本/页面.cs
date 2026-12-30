using UnityEngine;
using UnityEngine.SceneManagement;

public class 页面 : MonoBehaviour
{
    public void Play()
    {
        SceneManager.LoadScene("GameScene"); // 你的游戏主场景名称
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }
}