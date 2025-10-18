using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "BonusItemSO", menuName = "ItemSO/Bonus")]
public class BonusItemSO : ItemSO
{
    public eBonusType bonusType;

    public static BonusItemSO GetBonusItemSOByType(eBonusType type)
    {
        return itemSOs.Where(item => item is BonusItemSO).Cast<BonusItemSO>().FirstOrDefault();
    }
}