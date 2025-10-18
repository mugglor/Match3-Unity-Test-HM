using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ItemSO : ScriptableObject
{
    public GameObject prefab;
    public Sprite sprite;

    public static List<ItemSO> itemSOs = new List<ItemSO>();

    public static void LoadItemSO()
    {
        itemSOs = Resources.LoadAll<ItemSO>("").ToList();
    }
}

[CreateAssetMenu(fileName = "BonusItemSO", menuName = "ItemSO/Bonus")]
public class BonusItemSO : ItemSO
{
    public eBonusType bonusType;

    public static BonusItemSO GetBonusItemSOByType(eBonusType type)
    {
        return itemSOs.Where(item => item is BonusItemSO).Cast<BonusItemSO>().FirstOrDefault();
    }
}

[CreateAssetMenu(fileName = "NormalItemSO", menuName = "ItemSO/Normal")]
public class NormalItemSO : ItemSO
{
    public static List<NormalItemSO> GetListNormalItemSO()
    {
        return itemSOs.Where(item => item is NormalItemSO).Cast<NormalItemSO>().ToList();
    }
}

public enum eBonusType
{
    NONE,
    HORIZONTAL,
    VERTICAL,
    ALL
}
