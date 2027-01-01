namespace Rilisoft;

public class LobbyBundleRewardData
{
	[SerializeField]
	public string BundleId; //Field offset: 0x10
	internal 丝且世丝丐业丏丂丟 CoinsRewardBase; //Field offset: 0x18
	internal 丝且世丝丐业丏丂丟 GemsRewardBase; //Field offset: 0x20
	[SerializeField]
	public List<string> ItemsIds; //Field offset: 0x28
	internal 丕万丑丗丏丟万东丟 Real; //Field offset: 0x30
	[SerializeField]
	public List<string> WeaponPrefabNames; //Field offset: 0x38

	public LobbyBundleRewardData() { }

}
