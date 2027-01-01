namespace Unity.Services.Core.Device;

internal class UnityEngineIdentifier : IUserIdentifierProvider
{
	internal IEngineInstallationId EngineInstallationId; //Field offset: 0x10

	public string UserId
	{
		 get { } //Length: 70
		 set { } //Length: 3
	}

	public UnityEngineIdentifier(IEngineInstallationId engineInstallationId) { }

	public string get_UserId() { }

	public void set_UserId(string value) { }

}
