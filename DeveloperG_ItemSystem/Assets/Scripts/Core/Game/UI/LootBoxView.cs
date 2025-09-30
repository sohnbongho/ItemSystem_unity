using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class LootBoxView : MonoSingleton<LootBoxView>, IBeginDragHandler, IDragHandler
{
    [Header("UI")]
    [SerializeField]
    private RectTransform content;

    [Header("Prefab")]
    [SerializeField]
    private LootBoxRewardView rewardView;

    private LootBox viewingLootBox;
    private List<LootBoxRewardView> rewardViews = new();

    private Vector2 dragStartPosition;

    public LootBox ViewingLootBox
    {
        get => viewingLootBox;
        private set
        {
            viewingLootBox = value;
            var rewards = viewingLootBox.Rewards;

            while (rewards.Count > rewardViews.Count)
                CreateRewardView();

            for (int i = 0; i < rewardViews.Count; i++)
            {
                var rewardView = rewardViews[i];

                if (i < rewards.Count)
                {
                    rewardView.Show(viewingLootBox, rewards[i]);
                    rewardView.gameObject.SetActive(true);
                }
                else
                    rewardView.gameObject.SetActive(false);
            }
        }
    }

    private void Start()
    {
        gameObject.SetActive(false);
    }

    private void CreateRewardView()
    {
        var newRewardView = Instantiate(rewardView.gameObject, content).GetComponent<LootBoxRewardView>();
        rewardViews.Add(newRewardView);
    }

    public void Show(LootBox lootBox)
    {
        ViewingLootBox = lootBox;
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        dragStartPosition = Mouse.current.position.ReadValue();
    }

    public void OnDrag(PointerEventData eventData)
    {
        var mousePosition = Mouse.current.position.ReadValue();
        var deltaPosition = mousePosition - dragStartPosition;
        transform.Translate(deltaPosition);
        dragStartPosition = mousePosition;
    }
}
