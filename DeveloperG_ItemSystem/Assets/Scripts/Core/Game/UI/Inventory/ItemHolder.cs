using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ItemHolder : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField]
    private Image itemIconImage;
    [SerializeField]
    private TextMeshProUGUI stackText;

    [Header("Option")]
    [SerializeField]
    private bool isShowStack;

    // Drag 시작 전의 원래 부모 Transform
    private Transform parent;
    private Item item;

    public Item Item
    {
        get => item;
        set
        {
            if (item == value)
                return;

            if (item && isShowStack)
                item.onStackChanged -= OnItemStackChanged;

            item = value;
            itemIconImage.sprite = item?.Icon;
            gameObject.SetActive(item != null);

            if (item && isShowStack)
            {
                item.onStackChanged += OnItemStackChanged;
                OnItemStackChanged(item, item.Stack, 0);
            }
        }
    }

    private void Awake()
    {
        parent = transform.parent;
        stackText.gameObject.SetActive(isShowStack);
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (item)
            item.onStackChanged -= OnItemStackChanged;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        GlobalItemView.Instance.Show(item, StatView.ValueOption.Value);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // 1. 드래그 중인 아이콘이 다른 UI 요소 위에 그려지도록 최상위 캔버스로 부모를 변경.
        transform.SetParent(transform.root);
        // 캔버스 내에서 가장 마지막에 그려지도록 순서를 맨 뒤로 보냄 (맨 위에 보임).
        transform.SetAsLastSibling();
        // 2. 드래그 중에는 아이콘 자체가 마우스 이벤트를 가로채지 않도록 raycastTarget을 비활성화.
        //    이렇게 해야 마우스 아래에 있는 드롭 대상(ItemSlotView)이 이벤트를 받을 수 있음.
        itemIconImage.raycastTarget = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        // 아이콘의 위치를 현재 마우스 위치로 계속 업데이트.
        transform.position = Mouse.current.position.ReadValue();
    }

    // 드래그를 마쳤을 때 호출됨 (드롭 성공 여부와 상관없이).
    public void OnEndDrag(PointerEventData eventData)
    {
        // 1. 아이콘을 원래의 부모(슬롯)로 되돌림.
        transform.SetParent(parent);
        // 2. 아이콘의 위치를 슬롯의 중앙으로 리셋.
        transform.localPosition = Vector3.zero;
        // 3. 다시 클릭 등의 이벤트를 받을 수 있도록 raycastTarget을 활성화.
        itemIconImage.raycastTarget = true;
    }

    private void OnItemStackChanged(Item item, int currentStack, int prevStack)
    {
        if (currentStack == 0)
            Item = null;
        else
            stackText.text = currentStack.ToString();
    }
}
