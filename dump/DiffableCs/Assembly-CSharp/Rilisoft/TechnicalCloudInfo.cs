namespace Rilisoft;

public class TechnicalCloudInfo
{
	internal const string TECHNICAL_CLOUD_INFO_STORAGER_KEY; //Field offset: 0x0
	[SerializeField]
	private float _inGameSeconds; //Field offset: 0x10
	[SerializeField]
	private int _sessionDayCount; //Field offset: 0x14
	[SerializeField]
	private int _totalInapps; //Field offset: 0x18
	[SerializeField]
	private List<string> m_playerIds; //Field offset: 0x20

	public float InGameSeconds
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public List<string> PlayerIds
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public int SessionDayCount
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public int TotalInapps
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public TechnicalCloudInfo() { }

	public float get_InGameSeconds() { }

	public List<string> get_PlayerIds() { }

	public int get_SessionDayCount() { }

	public int get_TotalInapps() { }

	public void set_InGameSeconds(float 丁丗世下七丒丑丏丒) { }

	public void set_PlayerIds(List<string> 丁丗世下七丒丑丏丒) { }

	public void set_SessionDayCount(int 丁丗世下七丒丑丏丒) { }

	public void set_TotalInapps(int 丁丗世下七丒丑丏丒) { }

}
