using UnityEngine;
using TMPro;

public class DeckDebugger : MonoBehaviour {
  public GameManager gameManager;
  public TextMeshProUGUI deckText;

  void Update() {

    if(gameManager == null || gameManager.cardLibrary == null) return;

    string display = "当前卡池包含:\n";

    foreach (CardData card in gameManager.cardLibrary) {
      display += $"-卡牌名:({card.cardName}) (ATK {card.attack} / HP {card.health})\n";
    }

    deckText.text = display;

  }
}