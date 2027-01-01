namespace UnityEngine.Purchasing.Stores;

internal class WebshopClientWrapper : IWebshopClientWrapper
{
	private IWebshopService m_WebshopService; //Field offset: 0x10

	public bool WebshopClientIsAvailable
	{
		 get { } //Length: 9
	}

	public WebshopClientWrapper() { }

	public void CreateWebshopService(IAccessToken accessToken, IEnvironmentId environmentId, ICloudProjectId cloudProjectId, string baseUrl = null) { }

	public bool get_WebshopClientIsAvailable() { }

	public IWebshopService GetWebshopService() { }

}
