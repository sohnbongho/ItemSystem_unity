using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class StatsView : MonoBehaviour
{
    [SerializeField]
    private StatGaugeView statGaugeView;
    [SerializeField]
    private StatView statView;

    void Start()
    {
        var playerEntity = GameObject.FindGameObjectWithTag("Player").GetComponent<Entity>();
        var playerStats = playerEntity.Stats as RPGStats;

        var newStatGaugeView = Instantiate(statGaugeView.gameObject, transform).GetComponent<StatGaugeView>();
        newStatGaugeView.ViewingStat = playerStats.HP;

        foreach (var stat in playerStats.All)
        {
            if (stat == playerStats.HP || stat == playerStats.MaxHP)
                continue;

            var newStatView = Instantiate(statView.gameObject, transform).GetComponent<StatView>();
            newStatView.Show(stat);
        }
    }
}
