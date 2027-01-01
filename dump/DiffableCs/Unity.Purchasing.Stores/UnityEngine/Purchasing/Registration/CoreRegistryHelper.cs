namespace UnityEngine.Purchasing.Registration;

[Nullable(0)]
[NullableContext(2)]
internal sealed class CoreRegistryHelper : ICoreRegistryHelper
{
	private IEngineInstallationId m_InstallationId; //Field offset: 0x10
	private ICloudProjectId m_CloudProjectId; //Field offset: 0x18
	private IEnvironmentId m_EnvironmentId; //Field offset: 0x20
	private IPlayerId m_PlayerId; //Field offset: 0x28
	private IExternalUserId m_ExternalUserId; //Field offset: 0x30
	private IProjectConfiguration m_ProjectConfiguration; //Field offset: 0x38

	public string CloudEnvironment
	{
		 get { } //Length: 123
	}

	public string CloudProjectId
	{
		 get { } //Length: 98
	}

	public string EnvironmentId
	{
		 get { } //Length: 98
	}

	public string ExternalUserId
	{
		 get { } //Length: 98
	}

	public string InstallationId
	{
		 get { } //Length: 98
	}

	public string PlayerId
	{
		 get { } //Length: 98
	}

	public CoreRegistryHelper() { }

	public string get_CloudEnvironment() { }

	public string get_CloudProjectId() { }

	public string get_EnvironmentId() { }

	public string get_ExternalUserId() { }

	public string get_InstallationId() { }

	public string get_PlayerId() { }

	[NullableContext(1)]
	private static T Resolve(ref T cached) { }

}
