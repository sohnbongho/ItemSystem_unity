using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public struct RandomItem<T>
{
    public T data;
    public float probability;

    public RandomItem(T data, float probability)
    {
        this.data = data;
        this.probability = probability;
    }
}

public static class RandomHelper
{
    public static RandomItem<T> Select<T>(IEnumerable<RandomItem<T>> datas)
    {
        datas = datas.OrderBy(x => x.probability);
        float totalProbability = datas.Sum(x => x.probability);

        float rand = Random.value;
        float currentProbability = 0f;

        foreach (var data in datas)
        {
            if (Mathf.Approximately(data.probability, 0f))
                continue;

            currentProbability += data.probability;
            var realProbability = currentProbability / totalProbability;
            if (rand <= realProbability)
                return new RandomItem<T>(data.data, realProbability);
        }

        return datas.Last();
    }

    public static RandomItem<T>[] SelectIndividually<T>(IEnumerable<RandomItem<T>> datas)
    {
        var selectedDatas = new List<RandomItem<T>>();

        datas = datas.OrderBy(x => x.probability);
        float totalProbability = datas.Sum(x => x.probability);

        foreach (var data in datas)
        {
            if (Mathf.Approximately(data.probability, 0f))
                continue;

            float rand = Random.value;
            float probability = Mathf.Min(data.probability, 1f);

            if (rand <= probability)
                selectedDatas.Add(new RandomItem<T>(data.data, probability));
        }

        return selectedDatas.ToArray();
    }
}
