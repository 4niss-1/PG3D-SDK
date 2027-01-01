namespace UnityEngine.AddressableAssets;

public class AssetReference : IKeyEvaluator
{
	[FormerlySerializedAs("m_assetGUID")]
	[SerializeField]
	protected internal string m_AssetGUID; //Field offset: 0x10
	[SerializeField]
	private string m_SubObjectName; //Field offset: 0x18
	[SerializeField]
	private string m_SubObjectType; //Field offset: 0x20
	private AsyncOperationHandle m_Operation; //Field offset: 0x28

	public virtual Object Asset
	{
		 get { } //Length: 147
	}

	public virtual string AssetGUID
	{
		 get { } //Length: 5
	}

	public bool IsDone
	{
		 get { } //Length: 11
	}

	public AsyncOperationHandle OperationHandle
	{
		 get { } //Length: 21
		internal set { } //Length: 28
	}

	public virtual object RuntimeKey
	{
		 get { } //Length: 126
	}

	public virtual string SubObjectName
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	internal virtual Type SubObjectType
	{
		 get { } //Length: 131
	}

	public AssetReference(string guid) { }

	public AssetReference() { }

	private static AsyncOperationHandle<T> CreateFailedOperation() { }

	public virtual Object get_Asset() { }

	public virtual string get_AssetGUID() { }

	public bool get_IsDone() { }

	public AsyncOperationHandle get_OperationHandle() { }

	public virtual object get_RuntimeKey() { }

	public virtual string get_SubObjectName() { }

	internal virtual Type get_SubObjectType() { }

	public virtual AsyncOperationHandle<GameObject> InstantiateAsync(Transform parent = null, bool instantiateInWorldSpace = false) { }

	public virtual AsyncOperationHandle<GameObject> InstantiateAsync(Vector3 position, Quaternion rotation, Transform parent = null) { }

	public bool IsValid() { }

	public virtual AsyncOperationHandle<TObject> LoadAssetAsync() { }

	public virtual AsyncOperationHandle<SceneInstance> LoadSceneAsync(LoadSceneMode loadMode = 0, bool activateOnLoad = true, int priority = 100) { }

	public virtual void ReleaseAsset() { }

	public virtual void ReleaseInstance(GameObject obj) { }

	public virtual bool RuntimeKeyIsValid() { }

	internal void set_OperationHandle(AsyncOperationHandle value) { }

	public virtual void set_SubObjectName(string value) { }

	public override string ToString() { }

	public virtual AsyncOperationHandle<SceneInstance> UnLoadScene() { }

	public virtual bool ValidateAsset(Object obj) { }

	public virtual bool ValidateAsset(string path) { }

}
