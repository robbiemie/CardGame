using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class CardUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler {

    [Header("UI Elements")]
    public Image artwork;
    public TMP_Text nameText;
    public TMP_Text attackText;
    public TMP_Text healthText;

    private Transform originalParent; // 手牌区域
    private Canvas canvas;  // 拖拽位置
    private RectTransform rectTransform;
    private CardData data;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
    }

    public void Setup(CardData cardData)
    {
        data = cardData;
        // 设置卡牌 UI
        if (nameText != null) 
            nameText.text = cardData.cardName;

        if (attackText != null) 
            attackText.text = cardData.attack.ToString();

        if (healthText != null) 
            healthText.text = cardData.health.ToString();

        if (artwork != null) 
            artwork.sprite = cardData.artwork;
    }

    // 开始拖拽
    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent;
        transform.SetParent(transform.root); // 临时放到最顶层，避免被遮挡
    }

    // 拖拽中
    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta / transform.root.GetComponent<Canvas>().scaleFactor;
    }

    // 拖拽结束
    public void OnEndDrag(PointerEventData eventData) {
        
        // 检测是否拖到 Battlefield
        if (RectTransformUtility.RectangleContainsScreenPoint(
            GameObject.Find("Battlefield").GetComponent<RectTransform>(),
            Input.mousePosition,
            canvas.worldCamera))
        {
            Debug.Log($"{nameText.text} 被打出！");
            transform.SetParent(GameObject.Find("Battlefield").transform);
        }
        else
        {
            // 回到原位置
            transform.SetParent(originalParent);
            rectTransform.anchoredPosition = Vector2.zero;
        }
    }
}
