//Type is in global namespace

public class ServerSettings : ScriptableObject
{
	public enum 丕丅丁业丌三一丙专
	{
		NotSet = 0,
		PhotonCloud = 1,
		SelfHosted = 2,
		OfflineMode = 3,
		BestRegion = 4,
	}

	public string AppID; //Field offset: 0x18
	public string VoiceAppID; //Field offset: 0x20
	public string ChatAppID; //Field offset: 0x28
	public 丕丅丁业丌三一丙专 HostType; //Field offset: 0x30
	public CloudRegionCode PreferredRegion; //Field offset: 0x34
	public CloudRegionFlag EnabledRegions; //Field offset: 0x38
	public ConnectionProtocol Protocol; //Field offset: 0x3C
	public string ServerAddress; //Field offset: 0x40
	public int ServerPort; //Field offset: 0x48
	public int VoiceServerPort; //Field offset: 0x4C
	public bool JoinLobby; //Field offset: 0x50
	public bool EnableLobbyStatistics; //Field offset: 0x51
	public PhotonLogLevel PunLogging; //Field offset: 0x54
	public DebugLevel NetworkLogging; //Field offset: 0x58
	public bool RunInBackground; //Field offset: 0x59
	public List<string> RpcList; //Field offset: 0x60
	[HideInInspector]
	public bool DisableAutoOpenWizard; //Field offset: 0x68

	public static CloudRegionCode BestRegionCodeInPreferences
	{
		 get { } //Length: 7
	}

	public ServerSettings() { }

	public static CloudRegionCode get_BestRegionCodeInPreferences() { }

	public override string ToString() { }

	public static bool 七丆丄丂丒丂业丌不(string 丝丁万丒七丄丈七丙) { }

	public void 万丆丌丏上且丗丐丟(string 丕丟专三丗丕下丈业) { }

	public void 万丆丌丏上且丗丐丟(string 丕丟专三丗丕下丈业, CloudRegionCode 丑东丁丌丒丐丑丄万) { }

	public void 丑丝丙丂世丒万丗东(string 丕丟专三丗丕下丈业) { }

	public static void 且丁三三三丛丐下丑() { }

	public void 丟且丅丐丐与世丌专(string 七丅丈丛业丑丛丅世, int 七丛且不丆丗丆丈上, string 业丐东丛丛丞专专下) { }

}
