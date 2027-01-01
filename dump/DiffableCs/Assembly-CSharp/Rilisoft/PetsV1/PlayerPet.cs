namespace Rilisoft.PetsV1;

public class PlayerPet : ISerializationCallbackReceiver
{
	private PetInfo _info; //Field offset: 0x10
	[SerializeField]
	private string _infoId; //Field offset: 0x18
	[SerializeField]
	private long m_timestamp; //Field offset: 0x20
	public string PetName; //Field offset: 0x28
	[SerializeField]
	private int Points; //Field offset: 0x30
	private 丝且世丝丐业丏丂丟 _pointsContainer; //Field offset: 0x34
	private int upgradeIndex; //Field offset: 0x3C

	public int ExistsPoints
	{
		 get { } //Length: 11
		 set { } //Length: 69
	}

	public PetInfo Info
	{
		 get { } //Length: 107
	}

	public string InfoId
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public long NameTimestamp
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	public int UpgradeIndex
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public PlayerPet() { }

	public PlayerPet(PlayerPet 丑丗且丅上丞丂丙丘) { }

	public int get_ExistsPoints() { }

	public PetInfo get_Info() { }

	public string get_InfoId() { }

	public long get_NameTimestamp() { }

	public int get_UpgradeIndex() { }

	public void OnAfterDeserialize() { }

	public void OnBeforeSerialize() { }

	public void set_ExistsPoints(int 丁丗世下七丒丑丏丒) { }

	public void set_InfoId(string 丁丗世下七丒丑丏丒) { }

	public void set_NameTimestamp(long 丁丗世下七丒丑丏丒) { }

	public void set_UpgradeIndex(int 丁丗世下七丒丑丏丒) { }

	public static Dictionary<string, object> 丂丕丙东丙一丅且三(PlayerPet 丑丗且丅上丞丂丙丘) { }

	public static PlayerPet 丄三丅丗且万丌业丘(string 不丟丏丑丆丄丝丛丑, Dictionary<string, object> 七上业丄丙七三丏下) { }

	public static PlayerPet 万不世丒三上丘丘丞(PlayerPet 丑丗且丅上丞丂丙丘) { }

}
