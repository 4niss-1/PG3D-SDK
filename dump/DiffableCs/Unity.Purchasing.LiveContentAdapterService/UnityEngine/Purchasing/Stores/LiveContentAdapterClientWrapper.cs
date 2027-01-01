namespace UnityEngine.Purchasing.Stores;

internal class LiveContentAdapterClientWrapper : ILiveContentAdapterClientWrapper
{
	private ILiveContentAdapterService m_LiveContentAdapterService; //Field offset: 0x10

	public LiveContentAdapterClientWrapper() { }

	public void CreateLiveContentAdapterService(IAccessToken accessToken, IEnvironmentId environmentId, string baseUrl) { }

	public ILiveContentAdapterService GetLiveContentAdapterService() { }

}
