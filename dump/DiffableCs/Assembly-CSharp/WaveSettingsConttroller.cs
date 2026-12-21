//Type is in global namespace

internal sealed class WaveSettingsConttroller : VTableHolder
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SettingsSpawnMobWave, Int32> <>9__16_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int 三丄丑丞丝丒丘东业(SettingsSpawnMobWave x) { }

	}

	internal struct SettingsMob
	{
		public float delaySpawnMob; //Field offset: 0x0
		public int numberPoint; //Field offset: 0x4
		public string name; //Field offset: 0x8
		public 业丁丗丙不丛不丞一 Strength; //Field offset: 0x10
		public 丝丝三丄下上上丑不 ModuleType; //Field offset: 0x14

	}

	internal class WaveSettingsMob
	{
		public int countMob; //Field offset: 0x10
		public List<SettingsMob> listMobSettings; //Field offset: 0x18

		public WaveSettingsMob() { }

	}

	public struct 丐丏丗世丞东三上丄
	{
		internal float 与丙丈丘上东丟世丂; //Field offset: 0x0
		internal float 三丙丈丞丗丆丏三不; //Field offset: 0x4
		internal float 丟丒与丐丄丐丁三丗; //Field offset: 0x8
		internal float 丐东专专七万七且三; //Field offset: 0xC

	}

	private const int 下丗上业万丌丝业下; //Field offset: 0x0
	public List<Single> listTimeDelayWave; //Field offset: 0x30
	public float timeToStartGame; //Field offset: 0x38
	public int countWave; //Field offset: 0x3C
	public float damagePercent; //Field offset: 0x40
	public float healthPercent; //Field offset: 0x44
	private FortMobWavesController 丏丁专丂丈业丂与上; //Field offset: 0x48
	[SerializeField]
	private List<SettingsSpawnMobWave> _listPointSpawn; //Field offset: 0x50
	private List<WaveSettingsMob> 丞丁丟丄丈丟一丝且; //Field offset: 0x58
	private List<丐丏丗世丞东三上丄> 七丒且丐丞丑丘专丆; //Field offset: 0x60

	internal List<WaveSettingsMob> 丟一丞丂丞业世丑下
	{
		internal get { } //Length: 5
	}

	public WaveSettingsConttroller() { }

	public void ConvertWaveSettings(List<专不丟业一丙三下丁> 三东丄三一且丈专丄) { }

	public int GetCountMobs() { }

	public int GetCountMobsInWave(int 上丑不丗不丙七丏丟) { }

	public int GetLastWave() { }

	public void Initialize(FortMobWavesController 七一七丝世丞下丈七) { }

	private void OnDestroy() { }

	public void Parse(Dictionary<String, Object> 且丈丏丛丙下七丛丟) { }

	public void SetPointSpawn(List<SettingsSpawnMobWave> 丟上下不一业东万上) { }

	internal void 丁丑丑丁丈丘东下丕(List<丈丗丐丐一丁丈丗七> 三东丄三一且丈专丄) { }

	internal Nullable<丐丏丗世丞东三上丄> 七丕丂丕三世万与上(int 丄三东丂丘丅丅丄一) { }

	internal int 丆业万丅丕三丟丁丁(int 一专专世丞万丙一丞, int 丂不丒丆东丝丝丙一) { }

	private static int 万丝丄丂专与上丌丑(SettingsMob 丕丏丒世一丙业丁丈, SettingsMob 丙丌且丛上且与丆下) { }

	internal float 不丟业业下丑丑丕下(int 一专专世丞万丙一丞, int 丂不丒丆东丝丝丙一) { }

	internal void 丑丞丛业一丒丁丐丑(int 一专专世丞万丙一丞, int 丂不丒丆东丝丝丙一) { }

	internal ValueTuple<Single, Int32> 世业丛丆不丆丒丘世(int 一专专世丞万丙一丞, int 丂不丒丆东丝丝丙一, float 丝丂不丅丂丕丛三东) { }

	internal int 丝与丌万丄丝丌丈七(int 一专专世丞万丙一丞) { }

	internal List<WaveSettingsMob> 丞丟丞丑丂与丌世丑() { }

}
