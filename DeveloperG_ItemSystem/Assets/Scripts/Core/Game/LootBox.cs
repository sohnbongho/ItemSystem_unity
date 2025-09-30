using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LootBox : MonoBehaviour, IInteractable
{
    [Header("Setting")]
    [SerializeField]
    private bool isAutoDestroyWhenEmpty;
    [SerializeField]
    private float rangeToInteract;

    [Header("Drop Table")]
    [SerializeField]
    private DropTable dropTable;

    [Header("Container")]
    [SerializeField]
    private CurrencyContainer[] currencyContainers;
    [SerializeField]
    private ItemSelector[] itemSelectors;

    private List<IdentifiedObject> rewards = new();
    private Entity interactor;

    public List<IdentifiedObject> Rewards => rewards;

    void Awake()
    {
        Selects();
    }

    private void OnDestroy()
    {
        Deselects();
    }

    [ContextMenu("Selects")]
    public void Selects()
    {
        Deselects();

        var rewardCurrencies = new List<IdentifiedObject>();
        var rewardItems = new List<IdentifiedObject>();

        foreach (var currencyContainer in currencyContainers)
            rewardCurrencies.Add(CreateReward(currencyContainer));

        foreach (var itemSelector in itemSelectors)
            rewardItems.Add(CreateReward(itemSelector));

        if (dropTable)
        {
            var dropTableResults = dropTable.Selects();
            foreach (var dropTableResult in dropTableResults)
            {
                var value = dropTableResult.value;
                switch (value)
                {
                    case CurrencyContainer currencyContainer:
                        rewardCurrencies.Add(CreateReward(currencyContainer, dropTableResult.amount));
                        break;

                    case ItemSelector itemSelector:
                        rewardItems.Add(CreateReward(itemSelector));
                        break;

                    default:
                        Debug.LogError($"LootBox::Selects - 지원되지 않는 DropTable({dropTable.CodeName})입니다.");
                        break;
                }
            }
        }

        rewards.AddRange(rewardCurrencies);
        rewards.AddRange(rewardItems);
    }

    public void Deselects()
    {
        foreach (var reward in rewards)
            Destroy(reward);

        rewards.Clear();
    }

    private IdentifiedObject CreateReward(CurrencyContainer currencyContainer, int multiflier = 1)
    {
        var currency = currencyContainer.Item.Clone() as Currency;
        int totalAmount = currencyContainer.Amount * multiflier;
        currency.MaxAmount = currency.MaxAmount < totalAmount ? totalAmount : currency.MaxAmount;
        currency.Amount = totalAmount;

        return currency;
    }

    private IdentifiedObject CreateReward(ItemSelector itemSelector)
        => itemSelector.Create();

    public bool Give(IdentifiedObject reward)
    {
        Debug.Assert(rewards.Contains(reward), $"LootBox::Give({reward.CodeName}) - LootBox Reward가 아닙니다.");

        bool isGivedAll = false;
        if (reward is Currency currency)
            isGivedAll =  GiveCurrency(currency);
        else if (reward is Item item)
            isGivedAll =  GiveItem(item);

        if (isAutoDestroyWhenEmpty && rewards.Count == 0)
            Destroy(gameObject);

        return isGivedAll;
    }

    private bool GiveCurrency(Currency reward)
    {
        var inventory = interactor.Inventory;

        var maxCurrencyAmount = inventory.GetMaxAmount(reward);
        var currenrCurrencyAmount = inventory.GetAmount(reward);
        var remainingFreeAmount = maxCurrencyAmount - currenrCurrencyAmount;

        if (remainingFreeAmount == 0)
            return false;

        if (remainingFreeAmount < reward.Amount)
        {
            inventory.AddAmount(reward, remainingFreeAmount);
            reward.Amount -= remainingFreeAmount;

            return false;
        }
        else
        {
            inventory.AddAmount(reward);
            rewards.Remove(reward);
            Destroy(reward);

            return true;
        }
    }

    private bool GiveItem(Item item)
    {
        var inventory = interactor.Inventory;

        int totalFreeStackSize = inventory.GetTotalFreeStackSize(item);
        if (totalFreeStackSize >= item.Stack)
        {
            rewards.Remove(item);
            inventory.Store(item);

            return true;
        }
        else
        {
            if (totalFreeStackSize != 0)
            {
                inventory.AddItem(item, totalFreeStackSize);
                item.Stack -= totalFreeStackSize;
            }

            return false;
        }
    }

    public virtual bool CanInteract(Entity interactor)
    {
        if (!enabled)
            return false;

        var sqrDistance = (interactor.transform.position - transform.position).sqrMagnitude;
        return sqrDistance <= rangeToInteract * rangeToInteract;
    }

    public virtual void Interact(Entity interactor)
    {
        if (rewards.Count == 0)
            return;

        this.interactor = interactor;
        LootBoxView.Instance.Show(this);
    }
}
