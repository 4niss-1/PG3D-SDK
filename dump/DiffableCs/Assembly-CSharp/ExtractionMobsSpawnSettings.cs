//Type is in global namespace

internal sealed class ExtractionMobsSpawnSettings : VTableHolder, 丂丘东丈三丏专丈专
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<专丁且丈业一丞一丞, Int16> <>9__34_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal short 丂丘与丄丘丞丄万下(专丁且丈业一丞一丞 mob) { }

	}

	public class EMSpawnPointSettings
	{
		[SerializeField]
		internal List<AreaInfo> chaseListArea; //Field offset: 0x10
		[SerializeField]
		internal List<AreaInfo> patrolListArea; //Field offset: 0x18
		[SerializeField]
		internal Vector3 centerPoint; //Field offset: 0x20
		[SerializeField]
		internal String[] nameMobs; //Field offset: 0x30
		[SerializeField]
		internal int numMobs; //Field offset: 0x38
		[SerializeField]
		internal int spawnTime; //Field offset: 0x3C

		public EMSpawnPointSettings() { }

	}

	public class EMZoneSettings
	{
		[SerializeField]
		internal string nameZone; //Field offset: 0x10
		[SerializeField]
		internal Vector3 centerPoint; //Field offset: 0x18
		[SerializeField]
		internal List<EMSpawnPointSettings> listPointSpawnDungeonMob; //Field offset: 0x28

		public EMZoneSettings() { }

	}

	[CompilerGenerated]
	private sealed class 丒且丕丈且三万丙丏
	{
		public Int16[] spawnedIds; //Field offset: 0x10

		public 丒且丕丈且三万丙丏() { }

		internal bool 业丏东与丆丁且万且(专丁且丈业一丞一丞 mob) { }

	}

	private static readonly string 丈丐万丅一业丑下丘; //Field offset: 0x0
	private const short 业专不七丘丅且丆丂; //Field offset: 0x0
	private const string 丈且丟世丅丗一丌世; //Field offset: 0x0
	private static ExtractionMobsSpawnSettings 丏世丑丌且丂业丒世; //Field offset: 0x8
	[SerializeField]
	private List<EMZoneSettings> _listSpawnZone; //Field offset: 0x30
	[SerializeField]
	private List<EMSpawnPointSettings> _bossSpawnPoint; //Field offset: 0x38
	internal ControllerChangePhotonOwnerAndActivateBotMesh 丙丕丒丒丒丌丆专世; //Field offset: 0x40
	[CompilerGenerated]
	private BaseBot <丂丁丕丒丈业丕丁丙>k__BackingField; //Field offset: 0x48
	private bool 丈一丝七世丈丝丈丙; //Field offset: 0x50
	private List<专丁且丈业一丞一丞> 丟丐丙丝丘世丞丛三; //Field offset: 0x58
	private List<专丁且丈业一丞一丞> 与上与世与一业丂七; //Field offset: 0x60
	private List<专丁且丈业一丞一丞> 与与丞丗业丄丑一丆; //Field offset: 0x68
	private 专丁且丈业一丞一丞 丁丐丕万丕丌三丛丆; //Field offset: 0x70
	private int 丂万丅丄三不丕丂丛; //Field offset: 0x78
	private bool 丆丈丕与且丟且一一; //Field offset: 0x7C

	internal static ExtractionMobsSpawnSettings 下专专丆丞下东丂万
	{
		internal get { } //Length: 79
	}

	internal BaseBot 丘丑七下一东丅世专
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private static ExtractionMobsSpawnSettings() { }

	internal ExtractionMobsSpawnSettings() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnDisconnectedFromPhoton() { }

	public override bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	private void OnMasterClientSwitched(万不丝丐丝丘丈且丌 万丈丁丕下与丝丂丈) { }

	private void Update() { }

	private string 丄丒丌世丈且业且丌(EMSpawnPointSettings 三东丄三一且丈专丄, Random 专丁三丞下丝丗一丅) { }

	private void 三与丈世丙丌丒上丂(BotAiController 三专三与丝丏不丏丟) { }

	private void 三丕万丂丁三丁丁丘() { }

	private void 不丆丄丈丁三世三且(Object[] 丅丆丏丄七丂丑世七) { }

	[CompilerGenerated]
	internal BaseBot 不丏世丏丂丈丘丕丘() { }

	private void 丑东丄下一七丒三万() { }

	internal static ExtractionMobsSpawnSettings 专丅丈丅丗七一丕丛() { }

	private void 专丏上丏业丛丈丅丌(Hashtable 丅丆丏丄七丂丑世七) { }

	private void 丗丛丅三丏丐且丞丅() { }

	private void 世一东丆丏上丛丑世(int 东丅三丙丟丅一丘下) { }

	[CompilerGenerated]
	private void 世丏丁一丂丈丏丟丛(BaseBot 丒丂丐丘丂三丅丐丕) { }

	private void 丞七丕下且东万丕丝(short 丌东丒丕专丗丁与丄, string 丙丘丄上上与丛丆不) { }

}
