using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public partial class IODatabase : ScriptableObject
{
    [SerializeField]
    private List<IdentifiedObject> datas = new();

    public IReadOnlyList<IdentifiedObject> Datas => datas;
    public int Count => datas.Count;

    public IdentifiedObject this[int index] => datas[index];

    private void SetID(IdentifiedObject target, int id)
    {
        // IdentifiedObject의 id 변수 찾아옴
        // BindingFlags.NonPublic = 한정자가 public이 아니여야함, BindingFlags.Instance = static type이 아니여야함
        var field = typeof(IdentifiedObject).GetField("id", BindingFlags.NonPublic | BindingFlags.Instance);
        // 가져온 id 변수 정보로 토대로 target의 id 변수 값을 수정함
        field.SetValue(target, id);
        // Serialize 변수(여기서는 id 변수)를 code상에서 수정했을 경우 EditorUtility.SetDirty를 통해서 Serailize 변수가 수정되었음을 Unity에 알려줘야함
        // 그렇지 않으면 수정한 값이 반영되지 않고 이전 값으로 돌아감
        // 여기서는 값이 수정되었다고 Unity에 알려줄뿐, 실제로 값이 저장될려면 Editor Code에서 ApplyModifiedProperties 함수 혹은
        // 프로젝트 전체를 저장하는 AssetDatabase.SaveAssets 함수가 호출되어야함
        // 여기서는 나중에 다른 곳에서 AssetDatabase.SaveAssets를 호출 할 것이기 따로 작성하지 않음.
#if UNITY_EDITOR
        EditorUtility.SetDirty(target);
#endif
    }

    // index 순서로 IdentifiedObjects의 id를 재설정함
    private void ReorderDatas()
    {
        var field = typeof(IdentifiedObject).GetField("id", BindingFlags.NonPublic | BindingFlags.Instance);
        for (int i = 0; i < datas.Count; i++)
        {
            field.SetValue(datas[i], i);
#if UNITY_EDITOR
            EditorUtility.SetDirty(datas[i]);
#endif
        }
    }

    public void Add(IdentifiedObject newData)
    {
        datas.Add(newData);
        SetID(newData, datas.Count - 1);
    }

    public void Remove(IdentifiedObject data)
    {
        datas.Remove(data);
        ReorderDatas();
    }


    public IdentifiedObject Select(int id)
        => datas[id];
    public T Select<T>(int id) where T : IdentifiedObject
        => Select(id) as T;

    public IdentifiedObject Select(string codeName)
        => datas.Find(item => item.CodeName == codeName);
    public T Select<T>(string codeName) where T : IdentifiedObject
        => Select(codeName) as T;

    public IdentifiedObject Select(Func<IdentifiedObject, bool> predicate)
        => datas.FirstOrDefault(predicate);
    public T Select<T>(Func<T, bool> predicate) where T : IdentifiedObject
        => datas.FirstOrDefault(x => predicate(x as T)) as T;

    public IdentifiedObject[] Selects(Func<IdentifiedObject, bool> predicate)
        => datas.Where(predicate).ToArray();
    public T[] Selects<T>(Func<T, bool> predicate) where T : IdentifiedObject
        => datas.Where(x => predicate(x as T)).Cast<T>().ToArray();

    public T[] GetDatas<T>() => datas.Cast<T>().ToArray();

    // Data를 CodeName을 기준으로 오름차순으로 정렬함
    public void SortByCodeName()
    {
        datas.Sort((x, y) => x.CodeName.CompareTo(y.CodeName));
        ReorderDatas();
    }
}

public partial class IODatabase
{
    // Load한 Database를 Caching해둘 변수
    private readonly static Dictionary<Type, IODatabase> databasesByType = new();

    public static IODatabase GetDatabase(Type type)
    {
        // Database가 한번 불렸다는건 다음에 또 불릴 수도 있다는 소리이므로,
        // 다음에 바로 찾아올 수 있게 Caching함
        if (!databasesByType.ContainsKey(type))
            databasesByType[type] = Resources.Load<IODatabase>($"Database/{type.Name}Database");
        return databasesByType[type];
    }

    public static IODatabase GetDatabase<T>() where T : IdentifiedObject
        => GetDatabase(typeof(T));

    public static T StaticSelect<T>(int id) where T : IdentifiedObject
        => GetDatabase<T>().Select<T>(id);
    public static T StaticSelect<T>(string codeName) where T : IdentifiedObject
        => GetDatabase<T>().Select<T>(codeName);
    public static T StaticSelect<T>(Func<T, bool> predicate) where T : IdentifiedObject
        => GetDatabase<T>().Select(predicate);

    public static IdentifiedObject StaticSelect(Type type, Func<IdentifiedObject, bool> predicate)
        => GetDatabase(type).Select(predicate);
    public static IdentifiedObject StaticSelect(Type type, int id)
        => GetDatabase(type).Select(id);
    public static IdentifiedObject StaticSelect(Type type, string codeName)
        => GetDatabase(type).Select(codeName);

    public static T[] StaticSelects<T>(Func<T, bool> predicate) where T : IdentifiedObject
        => GetDatabase<T>().Selects(predicate);
    public static IdentifiedObject[] StaticSelects(Type type, Func<IdentifiedObject, bool> predicate)
        => GetDatabase(type).Selects(predicate);
}