namespace UnityEngine.ResourceManagement.AsyncOperations;

internal class GetDownloadSizeOperation
{
	private IEnumerable<IResourceLocation> m_Locations; //Field offset: 0x98
	private bool m_Started; //Field offset: 0xA0

	public GetDownloadSizeOperation() { }

	private void Calculate() { }

	protected override void Execute() { }

	public void Init(IEnumerable<IResourceLocation> locations, ResourceManager resourceManager) { }

	protected override bool InvokeWaitForCompletion() { }

}
