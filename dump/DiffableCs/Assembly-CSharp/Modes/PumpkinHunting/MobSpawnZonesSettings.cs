namespace Modes.PumpkinHunting;

internal sealed class MobSpawnZonesSettings : MonoBehaviour, 业丐丌专七丞丙丘丌
{
	internal class MobSpawnZoneInfo
	{
		[SerializeField]
		internal string spawnZoneName; //Field offset: 0x10
		[SerializeField]
		internal Vector3 centerPoint; //Field offset: 0x18
		[SerializeField]
		internal List<AreaInfo> spawnAreas; //Field offset: 0x28

		public MobSpawnZoneInfo() { }

	}

	private static MobSpawnZonesSettings 丙丞三东丐丈下丛丝; //Field offset: 0x0
	[SerializeField]
	private List<MobSpawnZoneInfo> _listSpawnZones; //Field offset: 0x28
	private bool 丑丗丛与丆业不七不; //Field offset: 0x30

	internal static MobSpawnZonesSettings 丞丙丞丈东丝丛丅专
	{
		 get { } //Length: 54
	}

	public MobSpawnZonesSettings() { }

	private void Awake() { }

	public bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

	private void Start() { }

	internal bool 丂丈与丆丟与七丁业(string 丌丑世丂东下丅丅丄, out Vector3 万丁丘三丅三丛丙世) { }

	private void 上丗东世丒丒丅丟丗() { }

	internal static MobSpawnZonesSettings 与丟丏丏丌丛丟专丝() { }

}
