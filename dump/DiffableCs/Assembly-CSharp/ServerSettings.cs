//Type is in global namespace

public class ServerSettings : ScriptableObject
{
	internal enum 三丞丕万丟丑下丏丞 : int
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
	public 三丞丕万丟丑下丏丞 HostType; //Field offset: 0x30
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
	public List<String> RpcList; //Field offset: 0x60
	[HideInInspector]
	public bool DisableAutoOpenWizard; //Field offset: 0x68

	public static CloudRegionCode BestRegionCodeInPreferences
	{
		 get { } //Length: 7
	}

	public ServerSettings() { }

	public static CloudRegionCode get_BestRegionCodeInPreferences() { }

	public virtual string ToString() { }

	public void 丌丒万不业丁丆专不(string 丙丗丌丑东上且丒且, int 丑丛与与万丏丅丐业, string 丏丕丕丅一丟业丛丈) { }

	public void 丑业丛业且丄东且业(string 下丙丞东业丕丑世丂) { }

	public static void 丙丐丙业丘丂世丑且() { }

	public static bool 东下且丈上丏万丟丕(string 东万丝丗东丏七丅丆) { }

	public void 丝丈丟一专丞且丅丛(string 下丙丞东业丕丑世丂) { }

	public void 丝丈丟一专丞且丅丛(string 下丙丞东业丕丑世丂, CloudRegionCode 丂丞七不丌下专丆丝) { }

}
