//Type is in global namespace

internal sealed class DungeonsController : VTableHolder, 丂丘东丈三丏专丈专
{
	internal enum 丌丄丑丌丙万丝与丑 : int
	{
		None = 0,
		WaitPlayers = 1,
		PrepareTimer = 2,
		InGame = 3,
		Finished = 4,
	}

	public enum 专丟丑丕与丏丐丘七 : int
	{
		SquadMember = 0,
		Boss = 1,
		Key = 2,
		Door = 3,
		Hive = 4,
		Stone = 5,
		Altar = 6,
	}

	public enum 丝丝下丙丙丆业与丈 : int
	{
		KillBoss = 0,
		GetKey = 1,
		DestroyGenerator = 2,
		GetFlask = 3,
	}

	internal static int 丐丝丂丏丂不丘丄万; //Field offset: 0x0
	private const int 丗丑丑丐一丐丙上丏; //Field offset: 0x0
	private const float 丐世一三丂丞丟七专; //Field offset: 0x0
	private const float 且丛下丈丕丐丙丞丆; //Field offset: 0x0
	internal static int 丈世丂丂丝上丑上东; //Field offset: 0x4
	internal static DungeonsController 三丄丌丛丏丅与丗丏; //Field offset: 0x8
	internal static bool 东世丒丟世丁丅丒丈; //Field offset: 0x10
	private static string 丈下世与丞丆丛丐丈; //Field offset: 0x18
	private static readonly string 丛三世且丛丆世丁丁; //Field offset: 0x20
	[CompilerGenerated]
	private static Action<万不丝丐丝丘丈且丌> 丝丒专东三丛丒一丙; //Field offset: 0x28
	[CompilerGenerated]
	private static Action 世丕东与世丒丈丝丐; //Field offset: 0x30
	[CompilerGenerated]
	private static Action<万不丝丐丝丘丈且丌> 业三一下丅丈丙丗业; //Field offset: 0x38
	[CompilerGenerated]
	private static Action<万不丝丐丝丘丈且丌> 东丝丂万丂下丐丁上; //Field offset: 0x40
	[CompilerGenerated]
	private static Action 丛一丟且丐丏丄丆业; //Field offset: 0x48
	private Nullable<与丅丌丒东丆丂丏丂> 世丟丆丅东不业丄丟; //Field offset: 0x30
	[东一七七丈不且丝丘]
	public 丌丄丑丌丙万丝与丑 roomStatus; //Field offset: 0x38
	[东一七七丈不且丝丘]
	public 丌丄丑丌丙万丝与丑 lastRoomStatus; //Field offset: 0x3C
	private bool 丁三丆丆丗丈万下一; //Field offset: 0x40
	private float 丛丛一丂丞世七与丄; //Field offset: 0x44
	private PhotonView 丙一丝丑下丑丞丈与; //Field offset: 0x48
	[SerializeField]
	internal List<NetworkStartTable> team; //Field offset: 0x50
	internal List<NetworkStartTable> 东上下丈丒下丐丁丄; //Field offset: 0x58
	public List<万不丝丐丝丘丈且丌> connectingTeam; //Field offset: 0x60
	private List<万不丝丐丝丘丈且丌> 丆三七不丄东丈与万; //Field offset: 0x68
	public bool playerStarted; //Field offset: 0x70
	public bool matchStarted; //Field offset: 0x71
	public bool goInterfaceShowed; //Field offset: 0x72
	private float 丙万丝丌七丄丈丘丞; //Field offset: 0x74
	private float 且丌丌丂丑业丌世且; //Field offset: 0x78
	private float 丒丒万丏丒丄丐丗世; //Field offset: 0x7C
	internal List<DungeonSpawnPoint> 下丘丕丌一丘丆丈三; //Field offset: 0x80
	public DungeonsPlayerPoints playerPoints; //Field offset: 0x88
	private bool 专且且万丆丌不丗一; //Field offset: 0x90
	internal bool 丆万一且且丕丛东丂; //Field offset: 0x91
	public Dictionary<Int32, 丂且丁丝世丐一丂丕> connectingPlayerCharacters; //Field offset: 0x98
	public Dictionary<Int32, 丂且丁丝世丐一丂丕> connectingPlayerCharactersBuffer; //Field offset: 0xA0
	private 丟丞专丕丕与三三业 丛东与丆丂丅丅不业; //Field offset: 0xA8
	[SerializeField]
	internal List<且且与丑万丄上丗丛> squadInfo; //Field offset: 0xB0
	private WorldPosIndicationItem_Distanced[] 丙上丆业上丒与丝业; //Field offset: 0xB8
	internal bool 丏与丏丅丏丐丑丏七; //Field offset: 0xC0
	private int 业丆丟丁丝世万丅丅; //Field offset: 0xC4
	private int 一丗丝丟万且丁丞丅; //Field offset: 0xC8
	[SerializeField]
	private List<BonuseWithWeight> _listBonuseWithWeight; //Field offset: 0xD0
	internal Dictionary<丆一专丅丏一丂丞丒, Single> 丏上丆丒下丐世七丈; //Field offset: 0xD8
	public float lifeTimeBonuse; //Field offset: 0xE0
	private bool 与东七丑丝专万丂三; //Field offset: 0xE4

	internal static event Action 世丕东与世丒丈丝丐
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal static event Action<万不丝丐丝丘丈且丌> 业三一下丅丈丙丗业
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static event Action 丛一丟且丐丏丄丆业
	{
		[CompilerGenerated]
		internal add { } //Length: 242
		[CompilerGenerated]
		internal remove { } //Length: 242
	}

	internal static event Action<万不丝丐丝丘丈且丌> 东丝丂万丂下丐丁上
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static event Action<万不丝丐丝丘丈且丌> 丝丒专东三丛丒一丙
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal static bool 一丐丗丛丁丛丁七丁
	{
		internal get { } //Length: 388
	}

	internal static int 七丞东上丙丁丑丙丏
	{
		internal get { } //Length: 398
	}

	public bool 丄业丛一丁一丛丞丁
	{
		 get { } //Length: 67
	}

	internal float 丆丝丂丕丂丘与丑丆
	{
		internal get { } //Length: 83
	}

	internal static int 三丄丄丝上丒丐专丄
	{
		internal get { } //Length: 398
	}

	internal static float 不业丌丛丑丘丆丙东
	{
		internal get { } //Length: 524
	}

	public bool 丒丗丟丌丘丈丆丄世
	{
		 get { } //Length: 64
	}

	internal static int 丗丐一专七丗丑丛且
	{
		internal get { } //Length: 386
	}

	public float 丗丟丞丌丁丕丞丁业
	{
		 get { } //Length: 83
	}

	internal static float 世与丘丌且丟丂与丝
	{
		internal get { } //Length: 438
	}

	internal static float 世且丑丌丘丟世丂丟
	{
		internal get { } //Length: 438
	}

	public float 丙丏业丆丙东东三丗
	{
		 get { } //Length: 83
	}

	private static int 丙且七业丕丁丟上丌
	{
		private get { } //Length: 102
	}

	internal static float 业上不世丗丑丆世三
	{
		internal get { } //Length: 524
	}

	public float 丝丆丙丕丏丆世丒三
	{
		 get { } //Length: 6
	}

	public 与丅丌丒东丆丂丏丂 丝丘丑丒且丗世世东
	{
		 get { } //Length: 396
	}

	internal static float 丟世丙丐世丏丑丙业
	{
		internal get { } //Length: 83
	}

	public 丌丄丑丌丙万丝与丑 丟丝丌丘丏专丕与下
	{
		 get { } //Length: 260
		 set { } //Length: 478
	}

	private static DungeonsController() { }

	internal DungeonsController() { }

	private void Awake() { }

	public bool CheckForEndRound() { }

	public void DestroyMyPlayer() { }

	public bool get_canPause() { }

	public 与丅丌丒东丆丂丏丂 get_dungeonDifficulty() { }

	public bool get_isMaster() { }

	public float get_mobModuleDPSMultiplier() { }

	public float get_mobPlayerResistMultiplier() { }

	public 丌丄丑丌丙万丝与丑 get_roomStatusGlobal() { }

	public float get_timeLeft() { }

	public 丂且丁丝世丐一丂丕 GetCharacterForConnectingPlayer(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅) { }

	public 丂且丁丝世丐一丂丕 GetCharacterForConnectingPlayerNotCreate(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅) { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	public override bool OnEventFired(byte 且丗丈丌丕丆与不丘, Object[] 丗丐一丕丏丌丕且丐) { }

	private void OnMasterClientSwitched(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅) { }

	private void OnPhotonCustomRoomPropertiesChanged(Hashtable 丂下与丞丏丟三且业) { }

	private void OnPhotonPlayerConnected(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅) { }

	private void OnPhotonPlayerDisconnected(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅) { }

	public void set_roomStatusGlobal(丌丄丑丌丙万丝与丑 丒丂丐丘丂三丅丐丕) { }

	private void Start() { }

	private void Update() { }

	private void 丁丏丄丄丅丒丅丆丈() { }

	internal static Texture 丁丞丕丘丆丅且丆丘(专丟丑丕与丏丐丘七 丑丟丟丐丞业丈丑丐) { }

	internal static bool 丂三三丅世万且一不() { }

	private void 七丄七丌丘三业丆丝() { }

	private void 七丄丕丙丝专丒丛上() { }

	internal void 丄丄上业丟丅丁丆丟(float 且丛下丈丕丐丙丞丆) { }

	[CompilerGenerated]
	internal static void 丄丒三丕与丘万上丌(Action<万不丝丐丝丘丈且丌> 丒丂丐丘丂三丅丐丕) { }

	private void 丆丗丝丟七与丌丐下() { }

	internal static float 万万万不不业丑丌丗() { }

	internal static void 丈七丈东丐世世丗万(int 东一丄丌丈丄丂丁丘, int 且专丆丑与丂丟不与) { }

	private void 丈丆下不丟丌且下万() { }

	internal static void 丈丑丆丏且丆与东丄(string 一且丂业丕万且丆与) { }

	[CompilerGenerated]
	internal static void 上一丂三东丅万丟与(Action<万不丝丐丝丘丈且丌> 丒丂丐丘丂三丅丐丕) { }

	private void 上不丝丄丟丆丕业世() { }

	[CompilerGenerated]
	internal static void 上丝丄专下丁且丌上(Action 丒丂丐丘丂三丅丐丕) { }

	internal void 下下世丗业东丈丁三() { }

	internal static float 下业丅丌丅且丕丘丅() { }

	private void 下丟不丆丗不一世丛() { }

	private void 丌丁一丈丂七七世且() { }

	internal static int 丌上丘一丁丟七三丕() { }

	internal static void 不东丑丞丈丞丒三七() { }

	private void 与丗丞丆丟丅东与与(int 丞业丄业丅丘丕丈丌) { }

	private void 与丘专丐丂世与丗七() { }

	private void 丏与不丐丕下丈上万(int 丈丌与东不丁丌丏东, int 丅丐丝与一丌丛丑丒) { }

	internal void 丏且丁丆业丐世不万(float 丆下且丝丝丒专丗不) { }

	private void 丏世丘丑丝上世专丝() { }

	internal static int 丐丗业丘与丁东丘且() { }

	internal static void 丐丛丙丛专一丙丑且() { }

	private void 丑万丑丟丆专上丕丏(bool 不专丒丞三东丈丌丒) { }

	private static int 丒丘世且东七丈丂丈() { }

	internal float 专三丗七丞丈世丘下() { }

	private void 专丗丙不三丆专丐与(float 且丛下丈丕丐丙丞丆) { }

	internal void 专世丕丆与丝丄与下(float 丁丑丒丕丕丕丗丗与) { }

	internal static float 且丂下一丁丙专三丏(与丅丌丒东丆丂丏丂 丙丕丏东七丈丙丆专) { }

	internal static float 且丕丙丘丞一丗丒业() { }

	internal static float 丕丑丟丝专业世丛丄(与丅丌丒东丆丂丏丂 丙丕丏东七丈丙丆专) { }

	internal static void 丕专丛世三不丂丛丌(int 东一丄丌丈丄丂丁丘, bool 三万丈丑丐万丈丗丘 = false) { }

	private void 世丐东丅三下世丛丂(int 丞业丄业丅丘丕丈丌) { }

	internal static float 丙丑东专一一且三丑() { }

	internal void 业上专东丞丒一丅一(float 丛丗丁丙丈一业一丈) { }

	[CompilerGenerated]
	internal static void 业丗丆业丛一丞丛不(Action<万不丝丐丝丘丈且丌> 丒丂丐丘丂三丅丐丕) { }

	private Color 业且世丕丒不丏不丈(int 丙专丐专且一丈丙不) { }

	[CompilerGenerated]
	internal static void 业丕七与丘且丆丞东(Action<万不丝丐丝丘丈且丌> 丒丂丐丘丂三丅丐丕) { }

	internal static float 业丞丏丂七丐丞丄下() { }

	private bool 业丟七丑且东丟专上() { }

	[CompilerGenerated]
	internal static void 丛上东丄专丂丒上丕(Action 丒丂丐丘丂三丅丐丕) { }

	private void 丛丝不丈丄丐丈丐丒(丌丄丑丌丙万丝与丑 丑下丘丂丒丗与丘上) { }

	private void 东丞业丄丛丄一丗丁() { }

	internal static int 丝七万上东世东丂丐() { }

	internal void 丞丐丒丅丗丂丞丑丐(丅丁丈丈丗与丈丌与 丝丗丙丁上下丌下不) { }

	[CompilerGenerated]
	internal static void 丞丕世丞与丛丏专丄(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 丞世丘丈三东丏丆万(Action 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 丞丞丛业丝丝丒丏世(Action<万不丝丐丝丘丈且丌> 丒丂丐丘丂三丅丐丕) { }

	private void 丟七业东世丟丈上丌() { }

	[CompilerGenerated]
	internal static void 丟不一丏丈丂世丂上(Action<万不丝丐丝丘丈且丌> 丒丂丐丘丂三丅丐丕) { }

}
