using Newtonsoft.Json.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 캐릭터의 능력치(예: 체력, 공격력)를 나타내는 클래스.
public class Stat : IdentifiedObject
{
    #region Event
    // 능력치 값이 변경되었을 때 호출될 이벤트
    public delegate void ValueChangedHandler(Stat stat, float currentValue, float prevValue);
    #endregion

    // 이 능력치가 백분율(%)로 표시되는지 여부 (예: 1 = 100%)
    [SerializeField]
    private bool isPercentType;
    // 이 능력치의 최댓값.
    [SerializeField]
    private float maxValue;
    // 이 능력치의 최솟값.
    [SerializeField]
    private float minValue;
    // 이 능력치의 기본값.
    [SerializeField]
    private float defaultValue;

    // 다양한 출처(key)로부터 오는 보너스 능력치(value)를 저장.
    // 각 출처는 여러 하위 출처(subKey)를 가질 수 있음 (예: 장비 A의 세트 효과 1, 세트 효과 2).
    private Dictionary<object, Dictionary<object, float>> bonusValuesByKey = new();
    // 다양한 출처로부터 오는 보너스 능력치 배율을 저장. (기본값 + 보너스 값)에 곱해짐.
    private Dictionary<object, Dictionary<object, float>> bonusScalesByKey = new();

    // 모든 bonusValuesByKey에 저장된 값들의 합계.
    private float bonusValue;
    // 모든 bonusScalesByKey에 저장된 값들의 합계.
    private float bonusScale;

    public bool IsPercentType => isPercentType;

    public float MaxValue
    {
        get => maxValue;
        set
        {
            // 최댓값은 항상 최솟값보다 크거나 같아야 함.
            UnityEngine.Debug.Assert(value >= MinValue, $"Stat({CodeName}) - MaxValue({value})는 MinValue({MinValue})보다 작을 수 없습니다.");

            if (Mathf.Approximately(value, maxValue))
                return;

            var prevMaxValue = maxValue;
            maxValue = value;

            onMaxValueChanged?.Invoke(this, maxValue, prevMaxValue);

            // 기본값이 새로운 최댓값을 초과하면 조정.
            if (DefaultValue > maxValue)
                DefaultValue = maxValue;
        }
    }

    public float MinValue
    {
        get => minValue;
        set
        {
            // 최솟값은 항상 최댓값보다 작거나 같아야 함.
            UnityEngine.Debug.Assert(value <= MaxValue, $"Stat({CodeName}) - MinValue({value})는 MaxValue({MaxValue})보다 클 수 없습니다.");

            if (Mathf.Approximately(value, minValue))
                return;

            var prevMinValue = minValue;
            minValue = value;

            onMinValueChanged?.Invoke(this, minValue, prevMinValue); // 최솟값 변경 이벤트 발생

            // 기본값이 새로운 최솟값보다 작으면 조정.
            if (DefaultValue < minValue)
                DefaultValue = minValue;
        }
    }

    public float DefaultValue
    {
        get => defaultValue;
        set
        {
            if (Mathf.Approximately(value, defaultValue))
                return;

            float prevValue = Value; // 변경 전의 최종 값(Value)을 저장.
            // 기본값은 항상 최솟값과 최댓값 사이로 제한됨.
            defaultValue = Mathf.Clamp(value, MinValue, MaxValue);
            // 최종 값이 실제로 변경되었는지 확인하고 관련 이벤트를 발생시킴.
            TryInvokeValueChangedEvent(Value, prevValue);
        }
    }

    public float BonusValue => bonusValue;
    public float BonusScale => bonusScale;

    // 능력치의 최종 계산된 값: (기본값 + 총 보너스 값) * (1 + 총 보너스 배율). MinValue와 MaxValue 사이로 제한됨.
    public float Value => Mathf.Clamp((defaultValue + BonusValue) * (1 + BonusScale), MinValue, MaxValue);

    public bool IsMax => Mathf.Approximately(Value, MaxValue);
    public bool IsMin => Mathf.Approximately(Value, MinValue);

    // 최댓값이 변경될 때 발생.
    public event ValueChangedHandler onMaxValueChanged;
    // 최솟값이 변경될 때 발생.
    public event ValueChangedHandler onMinValueChanged;
    // 최종 값(Value)이 변경될 때 발생.
    public event ValueChangedHandler onValueChanged;
    // 최종 값(Value)이 최댓값에 도달했을 때 발생.
    public event ValueChangedHandler onValueMax;
    // 최종 값(Value)이 최솟값에 도달했을 때 발생.
    public event ValueChangedHandler onValueMin;

    // 현재 값과 이전 값을 비교하여, 값이 실제로 변경되었으면 관련 이벤트를 호출.
    private void TryInvokeValueChangedEvent(float currentValue, float prevValue)
    {
        if (!Mathf.Approximately(currentValue, prevValue)) 
        {
            onValueChanged?.Invoke(this, currentValue, prevValue);
            if (Mathf.Approximately(currentValue, MaxValue))
                onValueMax?.Invoke(this, MaxValue, prevValue);
            else if (Mathf.Approximately(currentValue, MinValue))
                onValueMin?.Invoke(this, MinValue, prevValue);
        }
    }

    #region BonusValue
    // 지정된 키와 하위 키에 보너스 값을 설정하거나 업데이트.
    public void SetBonusValue(object key, object subKey, float value)
        => SetBonus(bonusValuesByKey, ref bonusValue, key, subKey, value);
    // 하위 키 없이 보너스 값 설정
    public void SetBonusValue(object key, float value)
        => SetBonus(bonusValuesByKey, ref bonusValue, key, value);

    public float GetBonusValue(object key)
        => GetBonus(bonusValuesByKey, key);
    public float GetBonusValue(object key, object subKey)
        => GetBonus(bonusValuesByKey, key, subKey);

    // 지정된 키 또는 키와 하위 키에 해당하는 보너스 값을 제거.
    public bool RemoveBonusValue(object key)
        => RemoveBonus(bonusValuesByKey, ref bonusValue, key);
    public bool RemoveBonusValue(object key, object subKey)
        => RemoveBonus(bonusValuesByKey, ref bonusValue, key, subKey);

    public bool ContainsBonusValue(object key)
        => ContainsBonus(bonusValuesByKey, key);
    public bool ContainsBonusValue(object key, object subKey)
        => ContainsBonus(bonusValuesByKey, key, subKey);
    #endregion

    #region BonusScale
    // 지정된 키와 하위 키에 보너스 배율을 설정하거나 업데이트.
    public void SetBonusScale(object key, object subKey, float value)
        => SetBonus(bonusScalesByKey, ref bonusScale, key, subKey, value);
    // 하위 키 없이 보너스 배율 설정
    public void SetBonusScale(object key, float value)
        => SetBonus(bonusScalesByKey, ref bonusScale, key, value);

    public float GetBonusScale(object key)
        => GetBonus(bonusScalesByKey, key);
    public float GetBonusScale(object key, object subKey)
        => GetBonus(bonusScalesByKey, key, subKey);

    // 지정된 키 또는 키와 하위 키에 해당하는 보너스 배율을 제거.
    public bool RemoveBonusScale(object key)
        => RemoveBonus(bonusScalesByKey, ref bonusScale, key);
    public bool RemoveBonusScale(object key, object subKey)
        => RemoveBonus(bonusScalesByKey, ref bonusScale, key, subKey);

    public bool ContainsBonusScale(object key)
        => ContainsBonus(bonusScalesByKey, key);
    public bool ContainsBonusScale(object key, object subKey)
        => ContainsBonus(bonusScalesByKey, key, subKey);
    #endregion

    // 보너스 값 또는 배율을 내부 딕셔너리에 설정하고 총합을 업데이트하는 핵심 로직.
    private void SetBonus(Dictionary<object, Dictionary<object, float>> bonusDictionary, ref float bonus, object key, object subKey, float value)
    {
        // 해당 key에 대한 하위 딕셔너리가 없으면 새로 생성.
        if (!bonusDictionary.ContainsKey(key))
            bonusDictionary[key] = new Dictionary<object, float>();
        // 이미 해당 key와 subKey에 값이 존재하면, 기존 값을 총합에서 먼저 제외 (갱신을 위해).
        else if (bonusDictionary[key].ContainsKey(subKey))
            bonus -= bonusDictionary[key][subKey];

        // 최종 값 변경 감지를 위해 이전 값을 저장.
        float prevValue = Value;
        // 새 값을 설정.
        bonusDictionary[key][subKey] = value;
        // 총합에 새 값을 더함.
        bonus += value;

        // 최종 값 변경 시 이벤트 발생
        TryInvokeValueChangedEvent(Value, prevValue);
    }

    // 하위 키가 없는 경우 string.Empty를 기본 하위 키로 사용.
    private void SetBonus(Dictionary<object, Dictionary<object, float>> bonusDictionary, ref float bonus, object key, float value)
        => SetBonus(bonusDictionary, ref bonus, key, string.Empty, value);

    // 지정된 키에 해당하는 모든 보너스(값 또는 배율)의 합을 가져옴.
    private float GetBonus(Dictionary<object, Dictionary<object, float>> bonusDictionary, object key)
        => bonusDictionary.TryGetValue(key, out var bonusesBySubkey) ? bonusesBySubkey.Sum(x => x.Value) : 0f;

    // 지정된 키와 하위 키에 해당하는 특정 보너스(값 또는 배율)를 가져옴.
    private float GetBonus(Dictionary<object, Dictionary<object, float>> bonusDictionary, object key, object subKey)
    {
        if (bonusDictionary.TryGetValue(key, out var bonusesBySubKey))
        {
            if (bonusesBySubKey.TryGetValue(subKey, out var value))
                return value;
        }
        return 0f;
    }

    // 지정된 키에 해당하는 모든 보너스(값 또는 배율)를 제거하고 총합을 업데이트.
    private bool RemoveBonus(Dictionary<object, Dictionary<object, float>> bonusDictionary, ref float bonus, object key)
    {
        if (bonusDictionary.TryGetValue(key, out var bonusesBySubKey))
        {
            float prevValue = Value;
            // 제거될 값들의 합을 총합에서 뺌
            bonus -= bonusesBySubKey.Values.Sum();
            // 해당 키의 모든 보너스를 제거.
            bonusDictionary.Remove(key);

            TryInvokeValueChangedEvent(Value, prevValue);
            return true;
        }
        return false;
    }

    // 지정된 키와 하위 키에 해당하는 특정 보너스(값 또는 배율)를 제거하고 총합을 업데이트.
    private bool RemoveBonus(Dictionary<object, Dictionary<object, float>> bonusDictionary, ref float bonus, object key, object subKey)
    {
        if (bonusDictionary.TryGetValue(key, out var bonusesBySubkey))
        {
            // 특정 하위 키의 보너스를 제거
            if (bonusesBySubkey.Remove(subKey, out var value))
            {
                var prevValue = Value;
                // 제거된 값을 총합에서 뺌
                bonus -= value;

                // 만약 해당 키의 하위 딕셔너리가 비게 되면, 그 키 자체도 제거.
                if (bonusesBySubkey.Count == 0)
                    bonusDictionary.Remove(key);

                TryInvokeValueChangedEvent(Value, prevValue);
                return true;
            }
        }
        return false;
    }

    private bool ContainsBonus(Dictionary<object, Dictionary<object, float>> bonusDictionary, object key)
        => bonusDictionary.ContainsKey(key);

    private bool ContainsBonus(Dictionary<object, Dictionary<object, float>> bonusDictionary, object key, object subKey)
        => bonusDictionary.TryGetValue(key, out var bonusesBySubKey) ? bonusesBySubKey.ContainsKey(subKey) : false;

    public override JObject ToJsonObject()
    {
        var root = base.ToJsonObject();
        root[nameof(maxValue)] = maxValue;
        root[nameof(minValue)] = minValue;
        root[nameof(defaultValue)] = defaultValue;

        return root;
    }

    public override void FromJsonObject(JObject jObject)
    {
        base.FromJsonObject(jObject);

        maxValue = jObject[nameof(maxValue)].Value<float>();
        minValue = jObject[nameof(minValue)].Value<float>();
        defaultValue = jObject[nameof(defaultValue)].Value<float>();
    }
}