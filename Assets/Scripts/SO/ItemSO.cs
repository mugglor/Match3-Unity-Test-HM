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

public enum eBonusType
{
    NONE,
    HORIZONTAL,
    VERTICAL,
    ALL
}
