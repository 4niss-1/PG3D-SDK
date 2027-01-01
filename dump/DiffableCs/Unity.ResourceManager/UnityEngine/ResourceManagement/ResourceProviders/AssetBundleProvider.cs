namespace UnityEngine.ResourceManagement.ResourceProviders;

[DisplayName("AssetBundle Provider")]
public class AssetBundleProvider : ResourceProviderBase
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public IResourceLocation location; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		internal void <Release>b__0(AsyncOperation op) { }

	}

	internal static Dictionary<string, AssetBundleUnloadOperation> m_UnloadingBundles; //Field offset: 0x0

	internal static int AssetBundleCount
	{
		 get { } //Length: 108
	}

	internal static int UnloadingAssetBundleCount
	{
		 get { } //Length: 111
	}

	protected internal static Dictionary<string, AssetBundleUnloadOperation> UnloadingBundles
	{
		 get { } //Length: 78
		internal set { } //Length: 105
	}

	private static AssetBundleProvider() { }

	public AssetBundleProvider() { }

	internal virtual IOperationCacheKey CreateCacheKeyForLocation(ResourceManager rm, IResourceLocation location, Type desiredType) { }

	internal static int get_AssetBundleCount() { }

	internal static int get_UnloadingAssetBundleCount() { }

	protected internal static Dictionary<string, AssetBundleUnloadOperation> get_UnloadingBundles() { }

	public override Type GetDefaultType(IResourceLocation location) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void Init() { }

	public override void Provide(ProvideHandle providerInterface) { }

	public override void Release(IResourceLocation location, object asset) { }

	internal static void set_UnloadingBundles(Dictionary<string, AssetBundleUnloadOperation> value) { }

	public virtual bool ShouldRetryDownloadError(UnityWebRequestResult uwrResult) { }

	internal static void WaitForAllUnloadingBundlesToComplete() { }

}
