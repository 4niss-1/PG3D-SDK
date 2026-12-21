namespace PGCompany;

internal sealed class WeaponSkinsDataStorage : ScriptableObject
{
	public struct WeaponToSkinsData
	{
		[SerializeField]
		internal int weaponIndex; //Field offset: 0x0
		[SerializeField]
		internal List<Int32> skinIndexes; //Field offset: 0x8

	}

	internal const string RESOURCE_PATH; //Field offset: 0x0
	internal const string PreloadSetId; //Field offset: 0x0
	private const float MissRetrySeconds; //Field offset: 0x0
	private static float _missAt; //Field offset: 0x0
	private static WeaponSkinsDataStorage _instance; //Field offset: 0x8
	[SerializeField]
	internal List<WeaponToSkinsData> WeaponToSkinsDatas; //Field offset: 0x18
	private Dictionary<Int32, List`1<Int32>> _weaponIndexToSkinIndexes; //Field offset: 0x20

	internal static WeaponSkinsDataStorage Instance
	{
		internal get { } //Length: 768
	}

	private static WeaponSkinsDataStorage() { }

	public WeaponSkinsDataStorage() { }

	internal static WeaponSkinsDataStorage get_Instance() { }

	private void 丄丁一丒一丅业丝丒() { }

	internal List<Int32> 丈不丂且不丟丘七上(int 丗丘丄丄丁丘业丟丂) { }

	private static WeaponSkinsDataStorage 且下丒世丑丁业丁业() { }

}
