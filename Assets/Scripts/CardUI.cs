using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CardUI : MonoBehaviour {
  public Image artwork;
  public TMP_Text attackText;
  public TMP_Text healthText;

  private CardData data;

  public void Setup(CardData cardData) {
    data = cardData;

    if(artwork != null && data.artwork != null) {
      artwork.sprite = data.artwork;
    }

    if(attackText != null) {
      attackText.text = data.attack.ToString();
    }

    if(healthText != null) {
      healthText.text = data.health.ToString();
    }
  }
}