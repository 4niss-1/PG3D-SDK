namespace UnityEngine.Localization;

internal class AddressablesInterface
{
	private static AddressablesInterface s_Instance; //Field offset: 0x0

	public static AddressablesInterface Instance
	{
		 get { } //Length: 141
		 set { } //Length: 81
	}

	public static ResourceManager ResourceManager
	{
		 get { } //Length: 64
	}

	public AddressablesInterface() { }

	public static void Acquire(AsyncOperationHandle handle) { }

	internal virtual void AcquireInternal(AsyncOperationHandle handle) { }

	public static AsyncOperationHandle<IList<AsyncOperationHandle>> CreateGroupOperation(List<AsyncOperationHandle> asyncOperations) { }

	public static AddressablesInterface get_Instance() { }

	public static ResourceManager get_ResourceManager() { }

	internal virtual AsyncOperationHandle<IResourceLocator> InitializeAddressablesAsync() { }

	public static AsyncOperationHandle<TObject> LoadAssetFromGUID(string guid) { }

	internal virtual AsyncOperationHandle<TObject> LoadAssetFromGUIDInternal(string guid) { }

	public static AsyncOperationHandle<TObject> LoadAssetFromName(string name) { }

	internal virtual AsyncOperationHandle<TObject> LoadAssetFromNameInternal(string name) { }

	public static AsyncOperationHandle<IList<TObject>> LoadAssetsFromLocations(IList<IResourceLocation> locations, Action<TObject> callback) { }

	internal virtual AsyncOperationHandle<IList<TObject>> LoadAssetsFromLocationsInternal(IList<IResourceLocation> locations, Action<TObject> callback) { }

	public static AsyncOperationHandle<IList<TObject>> LoadAssetsWithLabel(string label, Action<TObject> callback) { }

	internal virtual AsyncOperationHandle<IList<TObject>> LoadAssetsWithLabelInternal(string label, Action<TObject> callback) { }

	public static AsyncOperationHandle<IList<IResourceLocation>> LoadResourceLocationsWithLabelsAsync(IEnumerable labels, MergeMode mode, Type type = null) { }

	internal virtual AsyncOperationHandle<IList<IResourceLocation>> LoadResourceLocationsWithLabelsAsyncInternal(IEnumerable labels, MergeMode mode, Type type = null) { }

	public static AsyncOperationHandle<TObject> LoadTableFromLocation(IResourceLocation location) { }

	internal virtual AsyncOperationHandle<TObject> LoadTableFromLocationInternal(IResourceLocation location) { }

	public static AsyncOperationHandle<IList<IResourceLocation>> LoadTableLocationsAsync(string tableName, LocaleIdentifier id, Type type) { }

	internal virtual AsyncOperationHandle<IList<IResourceLocation>> LoadTableLocationsAsyncInternal(string tableName, LocaleIdentifier id, Type type) { }

	public static void Release(AsyncOperationHandle handle) { }

	public static void ReleaseAndReset(ref AsyncOperationHandle<TObject> handle) { }

	internal virtual void ReleaseInternal(AsyncOperationHandle handle) { }

	public static void SafeRelease(AsyncOperationHandle handle) { }

	public static void set_Instance(AddressablesInterface value) { }

}
