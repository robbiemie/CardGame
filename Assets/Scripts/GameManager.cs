using UnityEngine;

public class GameManager : MonoBehaviour
{
    public Transform handArea;        // 手牌区域
    public GameObject cardPrefab;     // 卡牌 Prefab
    public CardData[] cardLibrary;    // 所有可用卡牌（牌库）

    void Awake()
    {
        // 自动从 Resources 文件夹加载所有 CardData
        cardLibrary = Resources.LoadAll<CardData>("Cards");
    }

    void Start()
    {
        // 开局抽 3 张
        for (int i = 0; i < 3; i++)
        {
            DrawCard();
        }
    }

    public void DrawCard()
    {
        if (cardLibrary == null || cardLibrary.Length == 0)
        {
            Debug.LogWarning("⚠️ Card Library 为空，请确保你在 Resources/Cards 里有卡牌 ScriptableObject！");
            return;
        }

        int randomIndex = Random.Range(0, cardLibrary.Length);
        CardData cardData = cardLibrary[randomIndex];

        GameObject cardObj = Instantiate(cardPrefab, handArea);
        CardUI cardUI = cardObj.GetComponent<CardUI>();
        cardUI.Setup(cardData);
    }
}
