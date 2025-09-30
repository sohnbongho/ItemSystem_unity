using Newtonsoft.Json.Linq;
using UnityEngine;

public class SimpeSave : MonoBehaviour
{
    private void Awake()
    {
        Load();
    }

    public void Save()
    {
        var playerEntity = GameObject.FindGameObjectWithTag("Player").GetComponent<RPGEntity>();
        var saveJson = playerEntity.ToJsonObject().ToString(Newtonsoft.Json.Formatting.None);

        PlayerPrefs.SetString("saveFile", saveJson);
        PlayerPrefs.Save();
    }

    public void Load()
    {
        var saveJson = PlayerPrefs.GetString("saveFile", null);

        if (string.IsNullOrEmpty(saveJson))
            return;

        var playerEntity = GameObject.FindGameObjectWithTag("Player").GetComponent<RPGEntity>();
        playerEntity.FromJsonObject(JObject.Parse(saveJson));
    }

    [ContextMenu("Clear")]
    public void Clear()
    {
        PlayerPrefs.DeleteKey("saveFile");
    }
}
