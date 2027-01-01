namespace UnityEngine.ResourceManagement.AsyncOperations;

internal class InitalizationObjectsOperation
{
	private AsyncOperationHandle<ResourceManagerRuntimeData> m_RtdOp; //Field offset: 0x98
	private AddressablesImpl m_Addressables; //Field offset: 0xB0
	private AsyncOperationHandle<IList<AsyncOperationHandle>> m_DepOp; //Field offset: 0xB8

	protected override string DebugName
	{
		 get { } //Length: 44
	}

	public InitalizationObjectsOperation() { }

	[CompilerGenerated]
	private void <Execute>b__8_0(AsyncOperationHandle<IList<AsyncOperationHandle>> obj) { }

	protected override void Execute() { }

	protected override string get_DebugName() { }

	public void Init(AsyncOperationHandle<ResourceManagerRuntimeData> rtdOp, AddressablesImpl addressables) { }

	protected override bool InvokeWaitForCompletion() { }

	internal bool LogRuntimeWarnings(string pathToBuildLogs) { }

}
