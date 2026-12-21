namespace Rilisoft;

public class LobbyBundleRewardData
{
	[SerializeField]
	public string BundleId; //Field offset: 0x10
	internal 丅丂丈丄丆丟专丟万 CoinsRewardBase; //Field offset: 0x18
	internal 丅丂丈丄丆丟专丟万 GemsRewardBase; //Field offset: 0x20
	[SerializeField]
	public List<String> ItemsIds; //Field offset: 0x28
	internal 丘东丏不丟七丌一一 Real; //Field offset: 0x30
	[SerializeField]
	public List<String> WeaponPrefabNames; //Field offset: 0x38

	public LobbyBundleRewardData() { }

}
