//Type is in global namespace

internal sealed class ExtractionMobsSpawnSettings : VTableHolder, 业丐丌专七丞丙丘丌
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<上东丑丑丆丁丁七七, short> <>9__34_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal short 丏丟不丄七东丙丕下(上东丑丑丆丁丁七七 mob) { }

	}

	internal class EMSpawnPointSettings
	{
		[SerializeField]
		internal List<AreaInfo> chaseListArea; //Field offset: 0x10
		[SerializeField]
		internal List<AreaInfo> patrolListArea; //Field offset: 0x18
		[SerializeField]
		internal Vector3 centerPoint; //Field offset: 0x20
		[SerializeField]
		internal string[] nameMobs; //Field offset: 0x30
		[SerializeField]
		internal int numMobs; //Field offset: 0x38
		[SerializeField]
		internal int spawnTime; //Field offset: 0x3C

		public EMSpawnPointSettings() { }

	}

	internal class EMZoneSettings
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
	private sealed class 丘丅丁丗世丘一专丅
	{
		public short[] spawnedIds; //Field offset: 0x10

		public 丘丅丁丗世丘一专丅() { }

		internal bool 业万丁丏不丈东丘丒(上东丑丑丆丁丁七七 mob) { }

	}

	private static readonly string 丈专下丝专丞丐丈丝; //Field offset: 0x0
	private const short 七三丏一丏丈三丁丅; //Field offset: 0x0
	private const string 丕万七丕丛不专丕一; //Field offset: 0x0
	private static ExtractionMobsSpawnSettings 丙丞三东丐丈下丛丝; //Field offset: 0x8
	[SerializeField]
	private List<EMZoneSettings> _listSpawnZone; //Field offset: 0x30
	[SerializeField]
	private List<EMSpawnPointSettings> _bossSpawnPoint; //Field offset: 0x38
	internal ControllerChangePhotonOwnerAndActivateBotMesh 丞丘丝丂丑丄业三万; //Field offset: 0x40
	[CompilerGenerated]
	private BaseBot <一丝下丂七丑丟上丁>k__BackingField; //Field offset: 0x48
	private bool 丘丄丆丅三丅丂丞丈; //Field offset: 0x50
	private List<上东丑丑丆丁丁七七> 丆丙上丁丘丙万世丙; //Field offset: 0x58
	private List<上东丑丑丆丁丁七七> 丟世一丗丌不下东业; //Field offset: 0x60
	private List<上东丑丑丆丁丁七七> 丒不丌业丘业下一丌; //Field offset: 0x68
	private 上东丑丑丆丁丁七七 丈不丐丂丑丟东丏丝; //Field offset: 0x70
	private int 三丏不丞丏下丁与丈; //Field offset: 0x78
	private bool 与丐上丘丈一丙丘一; //Field offset: 0x7C

	internal BaseBot 丕丗丏丝丗丛丌七丗
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal static ExtractionMobsSpawnSettings 丞丙丞丈东丝丛丅专
	{
		 get { } //Length: 79
	}

	private static ExtractionMobsSpawnSettings() { }

	internal ExtractionMobsSpawnSettings() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void OnDisconnectedFromPhoton() { }

	public bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

	private void OnMasterClientSwitched(东丌不丁万万万丒七 丛丈三丞上一丗三丒) { }

	private void Update() { }

	private void 七不专丘丈丁万丑丛(short 一丂万丁世且世一丙, string 丑专且丏丄丕业丆三) { }

	private void 丄丗丂丏丟丌丕丝不(Hashtable 丛且丈丕丅上下世不) { }

	[CompilerGenerated]
	private void 三丑丕丆丛一丈上上(BaseBot 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal BaseBot 下丅丞不丘东专丗上() { }

	private void 丌丘丞丄丙丐丐丝专(object[] 丛且丈丕丅上下世不) { }

	private void 不丅七丑且下丑丒丐() { }

	internal static ExtractionMobsSpawnSettings 与丟丏丏丌丛丟专丝() { }

	private void 丐丟丌丁丈丕丂下业() { }

	private void 丗丗一与丗丒丝三丛() { }

	private void 丗且丞丕七且丁丕专(BotAiController 丐丑七丘丞丂三三丞) { }

	private string 丕丗不一丞上一丟丄(EMSpawnPointSettings 丙丈三丘丄与丙丁东, Random 丕世丙丌丂业不丒丈) { }

	private void 丙丟三丏世三丟业万(int 丗丘七丑丞丌丁丆丙) { }

}
