using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewCard", menuName = "Card")]
public class CardData : ScriptableObject
{
    public string cardName;   // 卡牌名字
    public int attack;        // 攻击力
    public int health;        // 血量
    public Sprite artwork;    // 卡牌插画
}
