using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using URandom = UnityEngine.Random;

public class Utils
{
    public static NormalItemSO GetRandomNormalType()
    {
        // Array values = Enum.GetValues(typeof(NormalItem.eNormalType));
        // NormalItem.eNormalType result = (NormalItem.eNormalType)values.GetValue(URandom.Range(0, values.Length));

        List<NormalItemSO> values = NormalItemSO.GetListNormalItemSO();
        NormalItemSO result = values[(URandom.Range(0, values.Count))];

        return result;
    }

    public static NormalItemSO GetRandomNormalTypeExcept(NormalItemSO[] types)
    {
        List<NormalItemSO> list = NormalItemSO.GetListNormalItemSO().Except(types).ToList();

        int rnd = URandom.Range(0, list.Count);
        NormalItemSO result = list[rnd];

        return result;
    }
}
