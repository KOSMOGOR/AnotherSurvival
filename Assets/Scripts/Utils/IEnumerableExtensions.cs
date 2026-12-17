using System;
using System.Collections.Generic;
using System.Linq;
using Random = UnityEngine.Random;

public static class IEnumerableExtensions
{
    public static T RandomSelect<T>(this IEnumerable<T> values)
    {
        int len = values.Count();
        if (len == 0) return default;
        return values.ElementAt(Random.Range(0, values.Count()));
    }

    public static IEnumerable<T> RandomSelectMultiple<T>(this IEnumerable<T> values, int count)
    {
        if (count <= 0) yield break;
        int len = values.Count();
        if (len == 0 || count > len) yield break;
        List<T> valuesCopy = values.ToList();
        for (int i = 0; i < count; i++)
        {
            T randomElem = valuesCopy.RandomSelect();
            valuesCopy.Remove(randomElem);
            yield return randomElem;
        }
    }

    public static T RandomSelectWeight<T>(this IEnumerable<T> values, Func<T, float> weightFunc)
    {
        float[] weights = values.Select(value => weightFunc.Invoke(value)).ToArray();
        if (weights.Length == 0) return default;
        float totalWeight = weights.Sum();
        float selectedWeight = Random.Range(0f, totalWeight);
        float checkedWeight = 0f;
        for (int i = 0; i < weights.Length; i++)
        {
            checkedWeight += weights[i];
            if (selectedWeight <= checkedWeight) return values.ElementAt(i);
        }
        return values.ElementAt(0);
    }

    public static bool TryGet<T>(this IEnumerable<T> values, int i, out T value)
    {
        if (i < 0 || i >= values.Count())
        {
            value = default;
            return false;
        }
        value = values.ElementAt(i);
        return true;
    }
}