namespace PGCompany;

internal sealed class WeaponSkinsDataStorage : ScriptableObject
{
	internal struct WeaponToSkinsData
	{
		[SerializeField]
		internal int weaponIndex; //Field offset: 0x0
		[SerializeField]
		internal List<int> skinIndexes; //Field offset: 0x8

	}

	internal const string RESOURCE_PATH; //Field offset: 0x0
	internal const string PreloadSetId; //Field offset: 0x0
	private const float MissRetrySeconds; //Field offset: 0x0
	private static float _missAt; //Field offset: 0x0
	private static WeaponSkinsDataStorage _instance; //Field offset: 0x8
	[SerializeField]
	internal List<WeaponToSkinsData> WeaponToSkinsDatas; //Field offset: 0x18
	private Dictionary<int, List<int>> _weaponIndexToSkinIndexes; //Field offset: 0x20

	internal static WeaponSkinsDataStorage Instance
	{
		 get { } //Length: 768
	}

	private static WeaponSkinsDataStorage() { }

	public WeaponSkinsDataStorage() { }

	internal static WeaponSkinsDataStorage get_Instance() { }

	private void 七万丒丈与丗丅不上() { }

	private static WeaponSkinsDataStorage 丘业丂东东丐与丅上() { }

	internal List<int> 丞丏丒专七丛专丘丑(int 丞一丙丐业不丝丐丟) { }

}
