//Type is in global namespace

internal sealed class WaveSettingsConttroller : VTableHolder
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SettingsSpawnMobWave, int> <>9__16_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int 丙与丟且下丟万丁丙(SettingsSpawnMobWave x) { }

	}

	public struct SettingsMob
	{
		public float delaySpawnMob; //Field offset: 0x0
		public int numberPoint; //Field offset: 0x4
		public string name; //Field offset: 0x8
		public 丈与上不丟丌世丏丄 Strength; //Field offset: 0x10
		public 万且丒丅不丈业一三 ModuleType; //Field offset: 0x14

	}

	public class WaveSettingsMob
	{
		public int countMob; //Field offset: 0x10
		public List<SettingsMob> listMobSettings; //Field offset: 0x18

		public WaveSettingsMob() { }

	}

	internal struct 丏不丗丞丆丅一丑七
	{
		internal float 丐一不丕丒万丒丕丞; //Field offset: 0x0
		internal float 东丂与丕专丆丒上不; //Field offset: 0x4
		internal float 丂丟丟丆丄下专七丞; //Field offset: 0x8
		internal float 丘丌丅业业丅下丗丗; //Field offset: 0xC

	}

	private const int 业七丌下丑下丏丘丗; //Field offset: 0x0
	public List<float> listTimeDelayWave; //Field offset: 0x30
	public float timeToStartGame; //Field offset: 0x38
	public int countWave; //Field offset: 0x3C
	public float damagePercent; //Field offset: 0x40
	public float healthPercent; //Field offset: 0x44
	private FortMobWavesController 丅一丗丞丝丞七七东; //Field offset: 0x48
	[SerializeField]
	private List<SettingsSpawnMobWave> _listPointSpawn; //Field offset: 0x50
	private List<WaveSettingsMob> 上丆与丗丁不不丙丁; //Field offset: 0x58
	private List<丏不丗丞丆丅一丑七> 丑七不世丛丌丈三业; //Field offset: 0x60

	internal List<WaveSettingsMob> 丝三丈丛与丝且丆丅
	{
		 get { } //Length: 5
	}

	public WaveSettingsConttroller() { }

	public void ConvertWaveSettings(List<丂丆丞一与丛丏七且> 丙丈三丘丄与丙丁东) { }

	public int GetCountMobs() { }

	public int GetCountMobsInWave(int 丅丈丒丈丘三下业丛) { }

	public int GetLastWave() { }

	public void Initialize(FortMobWavesController 丕丈且丞丅丙一丐万) { }

	private void OnDestroy() { }

	public void Parse(Dictionary<string, object> 且丑专丑七丐丙丄下) { }

	public void SetPointSpawn(List<SettingsSpawnMobWave> 业上丘丏丕不下上丆) { }

	internal int 丄下上丛专丌丟丝丛(int 世丝丗与丗专东上专) { }

	internal Nullable<丏不丗丞丆丅一丑七> 丅丂下丞世丟三丏丁(int 丒丐丑万丝丗七丕丑) { }

	internal List<WaveSettingsMob> 万专丁丗丛丗丕东七() { }

	internal void 丈丆丑丟丘一丈丟不(int 世丝丗与丗专东上专, int 丞丆丏丒丛丄丒丅丝) { }

	internal int 与且三三丈丐丞丆丟(int 世丝丗与丗专东上专, int 丞丆丏丒丛丄丒丅丝) { }

	private static int 与东丗不丒丘丑业且(SettingsMob 丛万丟丂丞一丒且丕, SettingsMob 丛丗丝丁与丆东专与) { }

	internal ValueTuple<float, int> 丏世丙丏丞下丗上丆(int 世丝丗与丗专东上专, int 丞丆丏丒丛丄丒丅丝, float 丅丑丆丂专下丏七与) { }

	internal void 丕丆丙丛丐丑不世丁(List<丂丌业丏丑万丆七且> 丙丈三丘丄与丙丁东) { }

	internal float 丙业世丑丕万世东丈(int 世丝丗与丗专东上专, int 丞丆丏丒丛丄丒丅丝) { }

}
