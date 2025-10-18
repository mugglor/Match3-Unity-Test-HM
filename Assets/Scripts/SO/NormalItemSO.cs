using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "NormalItemSO", menuName = "ItemSO/Normal")]
public class NormalItemSO : ItemSO
{
    public static List<NormalItemSO> GetListNormalItemSO()
    {
        return itemSOs.Where(item => item is NormalItemSO).Cast<NormalItemSO>().ToList();
    }
}
