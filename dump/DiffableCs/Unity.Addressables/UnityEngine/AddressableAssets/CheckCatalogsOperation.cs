namespace UnityEngine.AddressableAssets;

internal class CheckCatalogsOperation
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IResourceProvider, bool> <>9__5_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Start>b__5_0(IResourceProvider rp) { }

	}

	private AddressablesImpl m_Addressables; //Field offset: 0x98
	private List<string> m_LocalHashes; //Field offset: 0xA0
	private List<ResourceLocatorInfo> m_LocatorInfos; //Field offset: 0xA8
	private AsyncOperationHandle<IList<AsyncOperationHandle>> m_DepOp; //Field offset: 0xB0

	public CheckCatalogsOperation(AddressablesImpl aa) { }

	protected override void Destroy() { }

	protected override void Execute() { }

	public override void GetDependencies(List<AsyncOperationHandle> dependencies) { }

	protected override bool InvokeWaitForCompletion() { }

	internal static List<string> ProcessDependentOpResults(IList<AsyncOperationHandle> results, List<ResourceLocatorInfo> locatorInfos, List<string> localHashes, out string errorString, out bool success) { }

	public AsyncOperationHandle<List<string>> Start(List<ResourceLocatorInfo> locatorInfos) { }

}
