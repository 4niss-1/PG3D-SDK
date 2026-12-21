namespace Modes.PumpkinHunting;

internal sealed class MobSpawnZonesSettings : MonoBehaviour, 丂丘东丈三丏专丈专
{
	public class MobSpawnZoneInfo
	{
		[SerializeField]
		internal string spawnZoneName; //Field offset: 0x10
		[SerializeField]
		internal Vector3 centerPoint; //Field offset: 0x18
		[SerializeField]
		internal List<AreaInfo> spawnAreas; //Field offset: 0x28

		public MobSpawnZoneInfo() { }

	}

	private static MobSpawnZonesSettings 丏世丑丌且丂业丒世; //Field offset: 0x0
	[SerializeField]
	private List<MobSpawnZoneInfo> _listSpawnZones; //Field offset: 0x28
	private bool 下丈且丆万上上东一; //Field offset: 0x30

	internal static MobSpawnZonesSettings 下专专丆丞下东丂万
	{
		internal get { } //Length: 54
	}

	public MobSpawnZonesSettings() { }

	private void Awake() { }

	public override bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	private void Start() { }

	internal bool 丏丒丘丒丁丄丛丏不(string 一丘丕丅丒丌七下丁, out Vector3 丁丆丑丝丟丑丄丞丒) { }

	internal static MobSpawnZonesSettings 专丅丈丅丗七一丕丛() { }

	private void 业与世专东三丘丁一() { }

}
