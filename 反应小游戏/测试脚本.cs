using UnityEngine;

public class Boss死亡 : MonoBehaviour
{
    public GameObject 爆炸预制体;  // 拖入做好的爆炸预制体
    private bool 已死亡 = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M) && !已死亡)
        {
            死亡();
        }
    }

    public void 死亡()
    {
        if (已死亡) return;
        已死亡 = true;

        if (爆炸预制体 != null)
        {
            GameObject 爆炸 = Instantiate(爆炸预制体, transform.position, Quaternion.identity);
            Destroy(爆炸, 1f); // 1秒后自动销毁特效
        }

        Destroy(gameObject, 0.1f); // 短暂延迟后销毁Boss
    }
}