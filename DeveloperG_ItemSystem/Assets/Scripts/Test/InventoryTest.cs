using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;

public class InventoryTest : MonoBehaviour
{
    IEnumerator Start()
    {
        Debug.Log("<color=yellow>Inventory Test Start</color>");
        var inventory = new Inventory();
        var currencies = IODatabase.GetDatabase<Currency>().GetDatas<Currency>();
        var items = IODatabase.GetDatabase<Item>().GetDatas<Item>();

        foreach (var currency in currencies)
        {
            inventory.AddAmount(currency, 100);
            Debug.Log($"Currency:{currency.CodeName}, Amount:{inventory.GetAmount(currency)}");
        }

        Debug.Log($"Inventory Size:{inventory.Size}");

        foreach (var item in items)
        {
            inventory.AddItem(item);

            var addedItem = inventory.FindItem(item);
            Debug.Log($"Index:{addedItem.Key}, Item:{addedItem.Value.CodeName}, Stack:{addedItem.Value.Stack}");
            Debug.Log($"Inventory Size:{inventory.Size}");
        }

        Debug.Log("First Slot Item: " + inventory.Slots[0].CodeName);
        var popItem = inventory.PopItem(items[0]);       
        Debug.Log($"Pop Item:{popItem.CodeName}, Stack:{popItem.Stack}");
        Debug.Log("First Slot Item: " + (inventory.Slots[0] == null ? "null" : inventory.Slots[0].CodeName));

        Debug.Log($"Store Item {popItem.CodeName}");
        inventory.Store(popItem);
        Debug.Log("First Slot Item: " + inventory.Slots[0].CodeName);

        yield return null;

        Debug.Log($"Pop Item: " + (popItem == null ? "null" : popItem.CodeName));

        var inventorySavedData = JsonConvert.SerializeObject(inventory);
        Debug.Log("Inventory1 Save: " + inventorySavedData);

        Debug.Log("Load Inventory As Inventory2");
        var inventory2 = JsonConvert.DeserializeObject<Inventory>(inventorySavedData);
        inventorySavedData = JsonConvert.SerializeObject(inventory2);
        Debug.Log("Inventory2 Save: " + inventorySavedData);

        inventory.Dispose();
        inventory2.Dispose();
        Debug.Log("<color=green>Inventory Test Completed</color>");
    }
}
