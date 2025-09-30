using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GlobalItemView : ItemView
{
    #region Singleton
    private static GlobalItemView instance;
    private static bool isQuitting;

    public static GlobalItemView Instance
    {
        get
        {
            if (instance == null && !isQuitting)
                instance = FindAnyObjectByType<GlobalItemView>(FindObjectsInactive.Include);
            return instance;
        }
    }
    #endregion

    [Header("UI")]
    [SerializeField]
    private GameObject priceGroup;
    [SerializeField]
    private Image priceIcon;
    [SerializeField]
    private TextMeshProUGUI priceText;
    [SerializeField]
    private ItemSetView itemSetView;

    [Header("Button")]
    [SerializeField]
    private Button deleteButton;
    [SerializeField]
    private Button equipButton;
    [SerializeField]
    private Button unequipButton;
    [SerializeField]
    private Button useButton;
    [SerializeField]
    private Button enhancementButton;
    [SerializeField]
    private Button sellButton;

    private Entity showingItemOwner;
    private StatView.ValueOption showingStatValueOption;

    private void OnApplicationQuit() => isQuitting = true;

    private void Awake()
    {
        deleteButton.onClick.AddListener(DeleteItem);
        equipButton.onClick.AddListener(EquipItem);
        unequipButton.onClick.AddListener(UnequipItem);
        useButton.onClick.AddListener(UseItem);
        enhancementButton.onClick.AddListener(EnhanceItem);
        sellButton.onClick.AddListener(SellItem);
    }

    public override void Show(Item item, StatView.ValueOption statValueOption)
    {
        UnregisterEvents();

        base.Show(item, statValueOption);

        showingStatValueOption = statValueOption;
        showingItemOwner = ShowingItem.Owner;

        RegisterEvents();

        if (priceIcon != null && item.IsSellable)
        {
            priceIcon.sprite = item.Price.Icon;
            priceText.text = "X " + item.PriceValue.ToString();
            priceGroup.SetActive(true);
        }
        else
            priceGroup.SetActive(false);

        bool isEquipped = item.IsEquipped;
        deleteButton.gameObject.SetActive(item.IsDeletable && !isEquipped);
        equipButton.gameObject.SetActive(item.IsEquipable(showingItemOwner) && !isEquipped);
        unequipButton.gameObject.SetActive(isEquipped);
        useButton.gameObject.SetActive(item.IsUseable(showingItemOwner) && !isEquipped);
        enhancementButton.gameObject.SetActive(item.CanLevelUp && !isEquipped);
        sellButton.gameObject.SetActive(item.IsSellable && CatalogueView.Instance.gameObject.activeInHierarchy);

        var itemSets = ItemSet.FindItemSets(item);
        itemSetView.Hide();
        if (itemSets.Length != 0)
            itemSetView.Show(itemSets[0], item.Owner);
    }

    public override void Hide()
    {
        UnregisterEvents();

        base.Hide();

        itemSetView.Hide();
    }

    private void RegisterEvents()
    {
        showingItemOwner.onItemEquipped += OnItemEquipped;
        showingItemOwner.onItemUnequipped += OnItemUnequipped;
    }

    private void UnregisterEvents()
    {
        if (showingItemOwner == null)
            return;

        showingItemOwner.onItemEquipped -= OnItemEquipped;
        showingItemOwner.onItemUnequipped -= OnItemUnequipped;
    }

    public void DeleteItem()
    {
        var itemOwner = ShowingItem.Owner;
        itemOwner.Inventory.DeleteItem(ShowingItem);

        Hide();
    }

    public void UnequipItem()
    {
        var itemOwner = ShowingItem.Owner;
        var equippedItem = itemOwner.Unequip(ShowingItem);
        itemOwner.Inventory.Store(equippedItem);
    }

    public void EquipItem()
    {
        var itemOwner = ShowingItem.Owner;
        // 인벤토리에서 현재 보고 있는 아이템을 꺼내옴
        var equippableItem = itemOwner.Inventory.PopItem(ShowingItem);

        // 비어있는 장착 슬롯을 찾아옴
        var emptySlot = itemOwner.FindEmptyEquipmentSlot(equippableItem.EquipmentCategory);
        // 비어있는 슬롯이 없다면, 아이템이 장착된 슬롯을 비우고 현재 아이템을 장착시킴.
        if (emptySlot == null)
        {
            var equipmentSlot = itemOwner.GetEquipmentSlots(equippableItem.EquipmentCategory)[0];
            itemOwner.Inventory.Store(equipmentSlot.Unequip());

            equipmentSlot.Equip(equippableItem);
        }
        // 비어있는 슬롯이 있다면 해당 슬롯에 현재 아이템을 장착 시킴.
        else
            emptySlot.Equip(equippableItem);
    }

    public void EnhanceItem()
    {
        ShowingItem.LevelUp();

        Show(ShowingItem, showingStatValueOption);
    }

    public void UseItem()
    {
        if (!ShowingItem.IsUseable(showingItemOwner))
            return;

        ShowingItem.Use(showingItemOwner);

        if (ShowingItem.Stack == 0)
            Hide();
    }

    public void SellItem()
    {
        var itemOwner = ShowingItem.Owner;
        ShowingItem.Price.AddCostTo(itemOwner);
        itemOwner.Inventory.DeleteItem(ShowingItem);

        Hide();
    }

    private void OnItemEquipped(Entity owner, EquipmentSlot slot, Item item, ItemObject spawnedItemObject)
    {
        Hide();
    }

    private void OnItemUnequipped(Entity owner, EquipmentSlot slot, Item item, ItemObject spawnedItemObject)
    {
        Hide();
    }
}
