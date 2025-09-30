using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if USE_ADDRESSABLES
using UnityEngine.AddressableAssets;
#endif

public enum AssetLoaderPath
{
    Local,
#if USE_ADDRESSABLES
    Addressable
#endif
}

public abstract class AssetLoader<TObject>
    where TObject : UnityEngine.Object
{
    [SerializeField]
    private AssetLoaderPath path;
    [SerializeField]
    private TObject asset;
#if USE_ADDRESSABLES
    [SerializeField]
    private AssetReferenceT<TObject> assetReference;
#endif

    public AssetLoaderPath Path => path;
    public TObject CachedAsset { get; private set; }

    protected TObject Asset => asset;
#if USE_ADDRESSABLES
    protected AssetReferenceT<TObject> AssetReference => assetReference;
#endif

    public bool IsValid
    {
        get
        {
            if (path == AssetLoaderPath.Local)
                return asset != null;
#if USE_ADDRESSABLES
            else if (path == AssetLoaderPath.Addressable)
                return assetReference.RuntimeKeyIsValid();
#endif
            throw new Exception("path does not exist");
        }
    }

#if UNITY_EDITOR
    public string AssetPath
    {
        get
        {
            if (path == AssetLoaderPath.Local)
                return UnityEditor.AssetDatabase.GetAssetPath(asset);
#if USE_ADDRESSABLES
            else if (path == AssetLoaderPath.Addressable)
                return UnityEditor.AssetDatabase.GetAssetPath(assetReference.editorAsset);
#endif
            throw new Exception("path does not exist");
        }
    }

    public AssetLoader() { }

    public AssetLoader(AssetLoaderPath path, string assetPath)
    {
        this.path = path;

        if (path == AssetLoaderPath.Local)
            asset = UnityEditor.AssetDatabase.LoadAssetAtPath<TObject>(assetPath);
#if USE_ADDRESSABLES
        else if (path == AssetLoaderPath.Addressable)
        {
            var assetGUID = UnityEditor.AssetDatabase.AssetPathToGUID(assetPath); ;
            assetReference = new AssetReferenceT<TObject>(assetGUID);
        }
#endif
    }
#endif

    public void Cache()
    {
        if (CachedAsset != null)
            return;

        Debug.Assert(IsValid, "invalid loader");

        if (path == AssetLoaderPath.Local)
            CachedAsset = asset;
#if USE_ADDRESSABLES
        else if (path == AssetLoaderPath.Addressable)
            CachedAsset = assetReference.LoadAssetAsync().WaitForCompletion();
#endif
    }

    public TObject Load()
    {
        Cache();
        return CachedAsset;
    }

    public void Release()
    {
#if USE_ADDRESSABLES
        if (path == AssetLoaderPath.Addressable)
            Addressables.Release(CachedAsset);
#endif
        CachedAsset = null;
    }
}

[System.Serializable]
public class GameObjectLoader : AssetLoader<GameObject>
{
#if UNITY_EDITOR
    public GameObjectLoader() { }
    public GameObjectLoader(AssetLoaderPath path, string assetPath) : base(path, assetPath) { }
#endif

    public GameObject Instantiate(Vector3 position, Quaternion rotation, Transform parent = null)
    {
        Debug.Assert(IsValid, "invalid loader");

        if (Path == AssetLoaderPath.Local)
            return GameObject.Instantiate(Asset, position, rotation, parent);
#if USE_ADDRESSABLES
        else if (Path == AssetLoaderPath.Addressable)
            return AssetReference.InstantiateAsync(position, rotation, parent).WaitForCompletion();
#endif

        return null;
    }

    public GameObject Instantiate(Transform parent, bool instaniateInWorldSpace = false)
    {
        Debug.Assert(IsValid, "invalid loader");

        if (Path == AssetLoaderPath.Local)
            return GameObject.Instantiate(Asset, parent);
#if USE_ADDRESSABLES
        else if (Path == AssetLoaderPath.Addressable)
            return AssetReference.InstantiateAsync(parent, instaniateInWorldSpace).WaitForCompletion();
#endif

        return null;
    }

    public GameObject Instantiate()
        => Instantiate(null);
}
