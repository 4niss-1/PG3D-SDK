namespace UnityEngine.AddressableAssets;

internal class CleanBundleCacheOperation : IUpdateReceiver
{
	private AddressablesImpl m_Addressables; //Field offset: 0x98
	private AsyncOperationHandle<IList<AsyncOperationHandle>> m_DepOp; //Field offset: 0xA0
	private List<string> m_CacheDirsForRemoval; //Field offset: 0xB8
	private Thread m_EnumerationThread; //Field offset: 0xC0
	private string m_BaseCachePath; //Field offset: 0xC8
	private bool m_UseMultiThreading; //Field offset: 0xD0

	public CleanBundleCacheOperation(AddressablesImpl aa, bool forceSingleThreading) { }

	public void CompleteInternal(bool result, bool success, string errorMsg) { }

	protected override void Destroy() { }

	private void DetermineCacheDirsNotInUse(object data) { }

	private void DetermineCacheDirsNotInUse(HashSet<string> cacheDirsInUse) { }

	protected override void Execute() { }

	private HashSet<string> GetCacheDirsInUse(IList<AsyncOperationHandle> catalogOps) { }

	public override void GetDependencies(List<AsyncOperationHandle> dependencies) { }

	protected override bool InvokeWaitForCompletion() { }

	private void RemoveCacheEntries() { }

	public AsyncOperationHandle<bool> Start(AsyncOperationHandle<IList<AsyncOperationHandle>> depOp) { }

	private void UnityEngine.ResourceManagement.IUpdateReceiver.Update(float unscaledDeltaTime) { }

}
