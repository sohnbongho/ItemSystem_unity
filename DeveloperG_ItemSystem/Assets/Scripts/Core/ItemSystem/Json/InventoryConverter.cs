using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class InventoryConverter : JsonConverter<Inventory>
{
    public override Inventory ReadJson(JsonReader reader, Type objectType, Inventory existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        var root = JObject.Load(reader);

        int size = root["size"].Value<int>();
        bool canAutoResize = root["isUseAutoResize"].Value<bool>();

        var inventory = new Inventory(null, size, canAutoResize);

        var currencyDatabase = IODatabase.GetDatabase<Currency>();
        var currenciesArray = root["currencies"].Value<JArray>();
        foreach (JObject currencyJson in currenciesArray)
        {
            var currency = currencyDatabase.Select<Currency>(currencyJson["id"].Value<int>());
            inventory.SetAmount(currency, 0);

            currency = inventory.GetCurrency(currency);
            currency.FromJsonObject(currencyJson);
        }

        var itemDatabase = IODatabase.GetDatabase<Item>();
        var itemsBySlotArray = root["items"].Value<JArray>();
        foreach (JObject itemInfo in itemsBySlotArray)
        {
            var slot = itemInfo["slot"].Value<int>();
            var itemJson = itemInfo["item"].Value<JObject>();

            var item = itemDatabase.Select(itemJson["id"].Value<int>());
            var cloneItem = item.Clone() as Item;
            cloneItem.FromJsonObject(itemJson);

            inventory.SetSlot(slot, cloneItem);
        }

        return inventory;
    }

    public override void WriteJson(JsonWriter writer, Inventory value, JsonSerializer serializer)
    {
        var root = new JObject();

        root["size"] = value.Size;
        root["isUseAutoResize"] = value.IsUseAutoResize;

        var currenciesArray = new JArray();
        foreach (var currency in value.Currencies)
            currenciesArray.Add(currency.ToJsonObject());

        var itemsBySlotArray = new JArray();
        foreach (var itemBySlot in value.ItemsBySlot)
        {
            var slotInfo = new JObject();
            slotInfo["slot"] = itemBySlot.Key;
            slotInfo["item"] = itemBySlot.Value.ToJsonObject();

            itemsBySlotArray.Add(slotInfo);
        }

        root["currencies"] = currenciesArray;
        root["items"] = itemsBySlotArray;

        root.WriteTo(writer);
    }

    public override bool CanWrite => true;
    public override bool CanRead => true;
}