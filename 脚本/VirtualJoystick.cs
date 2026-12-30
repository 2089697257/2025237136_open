using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class VirtualJoystick : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    public Image 手柄;
    public float 移动范围 = 50f;

    private RectTransform 背景Rect;
    private Vector2 初始手柄位置;
    private Vector2 输入方向;

    public float 水平 => 输入方向.x;

    void Start()
    {
        背景Rect = GetComponent<RectTransform>();
        初始手柄位置 = 手柄.rectTransform.anchoredPosition;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 局部点;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(背景Rect, eventData.position, eventData.pressEventCamera, out 局部点);
        Vector2 位移 = Vector2.ClampMagnitude(局部点, 移动范围);
        手柄.rectTransform.anchoredPosition = 初始手柄位置 + 位移;
        输入方向 = 位移 / 移动范围;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        手柄.rectTransform.anchoredPosition = 初始手柄位置;
        输入方向 = Vector2.zero;
    }
}