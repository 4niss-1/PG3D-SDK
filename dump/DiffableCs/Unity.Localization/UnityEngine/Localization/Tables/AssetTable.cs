namespace UnityEngine.Localization.Tables;

public class AssetTable : IPreloadRequired
{
	private AsyncOperationHandle m_PreloadOperationHandle; //Field offset: 0x48

	public virtual AsyncOperationHandle PreloadOperation
	{
		 get { } //Length: 106
	}

	private ResourceManager ResourceManager
	{
		 get { } //Length: 64
	}

	public AssetTable() { }

	public override AssetTableEntry CreateTableEntry() { }

	public virtual AsyncOperationHandle get_PreloadOperation() { }

	private ResourceManager get_ResourceManager() { }

	public AsyncOperationHandle<TObject> GetAssetAsync(TableEntryReference entryReference) { }

	internal AsyncOperationHandle<TObject> GetAssetAsync(AssetTableEntry entry) { }

	private AsyncOperationHandle PreloadAssets() { }

	public void ReleaseAsset(AssetTableEntry entry) { }

	public void ReleaseAsset(TableEntryReference entry) { }

	public void ReleaseAssets() { }

}
