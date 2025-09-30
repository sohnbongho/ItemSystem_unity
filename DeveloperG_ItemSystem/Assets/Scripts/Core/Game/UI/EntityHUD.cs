using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class EntityHUD : MonoSingleton<EntityHUD>
{
    [SerializeField]
    private TextMeshProUGUI entityNameText;
    [SerializeField]
    private StatGaugeView hpView;

    private Entity target;

    private void Start()
    {
        Hide();
    }

    public void Show(Entity target)
    {
        if (this.target == target)
            return;

        this.target = target;

        if (hpView.ViewingStat)
            hpView.ViewingStat.onValueMin -= OnHPValueMin;

        entityNameText.text = target.name;
        hpView.ViewingStat = (target.Stats as RPGStats).HP;
        hpView.ViewingStat.onValueMin += OnHPValueMin;

        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private void OnHPValueMin(Stat stat, float currentValue, float prevValue)
    {
        Hide();
    }
}
