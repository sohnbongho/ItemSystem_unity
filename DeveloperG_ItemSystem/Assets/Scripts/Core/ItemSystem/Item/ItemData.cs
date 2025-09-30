using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct ItemData
{
    // 이 ItemData가 적용되는 아이템의 레벨.
    public int level;

    // 아이템의 희귀도.
    public Rarity rarity;

    // 아이템의 외형을 나타내는 프리팹을 로드하기 위한 정보.
    [UnderlineTitle("Prefab")]
    public GameObjectLoader gameObjectLoader;

    // 이 레벨에서 다음 레벨로 레벨업하는 데 필요한 비용 목록.
    [UnderlineTitle("Level")]
    [SerializeReference, SubclassSelector]
    public Cost[] levelUpCosts;

    // 아이템별로 특수한 데이터를 저장하기 위한 확장용 필드.
    [UnderlineTitle("Custom")]
    [SerializeReference, SubclassSelector]
    public ItemCustomData customData;

    // 사용(Use) 가능한 아이템인지 여부.
    [UnderlineTitle("Use")]
    public bool isUseable;
    // 아이템을 한 번 사용하는 데 필요한 최소 스택 수량.
    public int needStackToUse;
    // 아이템 사용 시 스택이 소모되는지 여부.
    public bool isConsumable;
    // 아이템 사용 시 캐릭터 애니메이터에서 발동시킬 파라미터 이름.
    public string useAnimationParameter;
    // 아이템을 사용하기 위한 조건 목록. (예: 특정 상태 이상이어야 함)
    [SerializeReference, SubclassSelector]
    public EntityCondition[] useConditions;
    // 아이템 사용 시 실행될 구체적인 효과 목록.
    [SerializeReference, SubclassSelector]
    public ItemUseAction[] useActions;

    // 아이템이 장착 가능한 여부.
    [UnderlineTitle("Equipment")]
    public bool isEquipable;
    // 아이템의 장비 카테고리 (예: 무기, 갑옷, 장신구 등).
    public Category equipmentCategory;
    // 아이템을 장착하기 위한 조건 목록.
    [SerializeReference, SubclassSelector]
    public EntityCondition[] equipConditions;
    // 아이템 장착 시 적용될 보너스 스탯 목록.
    public ItemBonusStat[] equipBonusStats;
    // 아이템 장착 시 실행될 구체적인 행동(효과) 목록
    [SerializeReference, SubclassSelector]
    public ItemEquipAction[] equipActions;

    // 아이템이 상점에 판매 가능한지 여부.
    [UnderlineTitle("Sell")]
    public bool isSellable;
    // 아이템 판매 시 받을 수 있는 비용
    [SerializeReference, SubclassSelector]
    public Cost price;
}