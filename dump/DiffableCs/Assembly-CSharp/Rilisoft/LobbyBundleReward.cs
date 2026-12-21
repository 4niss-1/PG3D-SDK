namespace Rilisoft;

public class LobbyBundleReward
{
	[SerializeField]
	private int _coinsCount; //Field offset: 0x10
	private Nullable<丅丂丈丄丆丟专丟万> _coinsRewardBase; //Field offset: 0x14
	[SerializeField]
	private int _gemsCount; //Field offset: 0x20
	private Nullable<丅丂丈丄丆丟专丟万> _gemsRewardBase; //Field offset: 0x24
	[SerializeField]
	private List<String> _weaponPrefabNames; //Field offset: 0x30

	public int CoinsRewardBase
	{
		 get { } //Length: 201
	}

	public int GemsRewardBase
	{
		 get { } //Length: 201
	}

	public List<String> WeaponPrefabNames
	{
		 get { } //Length: 5
	}

	public LobbyBundleReward() { }

	public int get_CoinsRewardBase() { }

	public int get_GemsRewardBase() { }

	public List<String> get_WeaponPrefabNames() { }

}
