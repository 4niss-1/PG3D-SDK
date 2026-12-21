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
	private 丅丂丈丄丆丟专丟万 _pointsContainer; //Field offset: 0x34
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

	public PlayerPet(PlayerPet 丗世丌丏丒东丁丏一) { }

	public int get_ExistsPoints() { }

	public PetInfo get_Info() { }

	public string get_InfoId() { }

	public long get_NameTimestamp() { }

	public int get_UpgradeIndex() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	public void set_ExistsPoints(int 丒丂丐丘丂三丅丐丕) { }

	public void set_InfoId(string 丒丂丐丘丂三丅丐丕) { }

	public void set_NameTimestamp(long 丒丂丐丘丂三丅丐丕) { }

	public void set_UpgradeIndex(int 丒丂丐丘丂三丅丐丕) { }

	public static PlayerPet 丈万一丏专丞丞丞丛(string 丅丐丝与一丌丛丑丒, Dictionary<String, Object> 业丑丞世丝丟丞丂丕) { }

	public static PlayerPet 与丑世丐丐上不不丈(PlayerPet 丗世丌丏丒东丁丏一) { }

	public static Dictionary<String, Object> 世业丑下七不一东丝(PlayerPet 丗世丌丏丒东丁丏一) { }

}
