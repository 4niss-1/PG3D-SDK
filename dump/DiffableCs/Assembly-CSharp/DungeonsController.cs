//Type is in global namespace

internal sealed class DungeonsController : VTableHolder, 业丐丌专七丞丙丘丌
{
	internal enum 万且丌丄一下丑丟与
	{
		KillBoss = 0,
		GetKey = 1,
		DestroyGenerator = 2,
		GetFlask = 3,
	}

	public enum 上一丐七与丛丐丑丏
	{
		None = 0,
		WaitPlayers = 1,
		PrepareTimer = 2,
		InGame = 3,
		Finished = 4,
	}

	internal enum 丌丝丆丑丄丁七丟不
	{
		SquadMember = 0,
		Boss = 1,
		Key = 2,
		Door = 3,
		Hive = 4,
		Stone = 5,
		Altar = 6,
	}

	internal static int 世七专三上丛业三丆; //Field offset: 0x0
	private const int 丗丁不丄丄丒丌东且; //Field offset: 0x0
	private const float 丐东丂丞丈且丈不东; //Field offset: 0x0
	private const float 下丈一一且丕丕丆丗; //Field offset: 0x0
	internal static int 丛东业丗丗上丟世且; //Field offset: 0x4
	internal static DungeonsController 丆丐丗丘与丒丟丛万; //Field offset: 0x8
	internal static bool 丛丛丟丄丌上丁丘丐; //Field offset: 0x10
	private static string 下上下东业三且与丗; //Field offset: 0x18
	private static readonly string 丑丏不万丟丛下与业; //Field offset: 0x20
	[CompilerGenerated]
	private static Action<东丌不丁万万万丒七> 专业业东丐丟业丙七; //Field offset: 0x28
	[CompilerGenerated]
	private static Action 七丝丁丏丅万丈且丁; //Field offset: 0x30
	[CompilerGenerated]
	private static Action<东丌不丁万万万丒七> 丛丙丅东东丐且下丛; //Field offset: 0x38
	[CompilerGenerated]
	private static Action<东丌不丁万万万丒七> 丐丙下丗不丌三专一; //Field offset: 0x40
	[CompilerGenerated]
	private static Action 万丕东业东业一业七; //Field offset: 0x48
	private Nullable<下丌下丟一丘丗业丐> 且丂丐七丒三丏东七; //Field offset: 0x30
	[不丒丛东三丑不丆丏]
	public 上一丐七与丛丐丑丏 roomStatus; //Field offset: 0x38
	[不丒丛东三丑不丆丏]
	public 上一丐七与丛丐丑丏 lastRoomStatus; //Field offset: 0x3C
	private bool 丁丞丅丈上一丈丅丗; //Field offset: 0x40
	private float 下丏世丕万丁丗丑不; //Field offset: 0x44
	private PhotonView 丘丐丑丕丈丞丙且丆; //Field offset: 0x48
	[SerializeField]
	internal List<NetworkStartTable> team; //Field offset: 0x50
	internal List<NetworkStartTable> 丞丐不丏丌丞丕丗一; //Field offset: 0x58
	public List<东丌不丁万万万丒七> connectingTeam; //Field offset: 0x60
	private List<东丌不丁万万万丒七> 丐丟丟丛丑丂丄丟东; //Field offset: 0x68
	public bool playerStarted; //Field offset: 0x70
	public bool matchStarted; //Field offset: 0x71
	public bool goInterfaceShowed; //Field offset: 0x72
	private float 不三丄丒丂丂丝上丒; //Field offset: 0x74
	private float 万丗丑丗三丄丂丗与; //Field offset: 0x78
	private float 丌丈上东丄三东万七; //Field offset: 0x7C
	internal List<DungeonSpawnPoint> 丅不业丕丄三丅且丝; //Field offset: 0x80
	public DungeonsPlayerPoints playerPoints; //Field offset: 0x88
	private bool 丄丂下丆三不丅下丅; //Field offset: 0x90
	internal bool 丐丒三丞丕丌丂丝七; //Field offset: 0x91
	public Dictionary<int, 下三且上上万丈丆丄> connectingPlayerCharacters; //Field offset: 0x98
	public Dictionary<int, 下三且上上万丈丆丄> connectingPlayerCharactersBuffer; //Field offset: 0xA0
	private 七丌丌丌丝东万丗丒 三上丌专丌丏丛丂丐; //Field offset: 0xA8
	[SerializeField]
	internal List<丒万丈丏丘上一丄专> squadInfo; //Field offset: 0xB0
	private WorldPosIndicationItem_Distanced[] 丘丆丒不业丑丙丁丐; //Field offset: 0xB8
	internal bool 与丂三丟七专丝丞东; //Field offset: 0xC0
	private int 下丈丞丙与与丑专丞; //Field offset: 0xC4
	private int 不上丝丆丏丂东丌东; //Field offset: 0xC8
	[SerializeField]
	private List<BonuseWithWeight> _listBonuseWithWeight; //Field offset: 0xD0
	internal Dictionary<三专与不丞东且丑丒, float> 丑三丈丑丌丒丆万东; //Field offset: 0xD8
	public float lifeTimeBonuse; //Field offset: 0xE0
	private bool 一且专丛丙丝不丌丙; //Field offset: 0xE4

	internal static event Action 七丝丁丏丅万丈且丁
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	internal static event Action 万丕东业东业一业七
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	internal static event Action<东丌不丁万万万丒七> 丐丙下丗不丌三专一
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	internal static event Action<东丌不丁万万万丒七> 专业业东丐丟业丙七
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	internal static event Action<东丌不丁万万万丒七> 丛丙丅东东丐且下丛
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	internal static float 一丘丆丆东丙丝丁三
	{
		 get { } //Length: 83
	}

	private static int 丂丐上丑不丌上丂丞
	{
		 get { } //Length: 102
	}

	internal static float 丆丁丟丆丌一业世不
	{
		 get { } //Length: 438
	}

	public bool 万三不丁丆丘丆丑专
	{
		 get { } //Length: 64
	}

	internal static int 丈世丆上丝丄丞一万
	{
		 get { } //Length: 398
	}

	internal static float 丌三与东东丕丑上丝
	{
		 get { } //Length: 524
	}

	internal static int 丌丕丐丑丘丈业丄丛
	{
		 get { } //Length: 386
	}

	internal static float 不三丛世丗一丏世丟
	{
		 get { } //Length: 524
	}

	public float 丒专万丌三丛世丁业
	{
		 get { } //Length: 83
	}

	public float 丒且上丕丞丏丏丏丛
	{
		 get { } //Length: 83
	}

	internal float 丗丄丝丌丘丑丌万不
	{
		 get { } //Length: 83
	}

	internal static bool 世丁丛丗丌与丄丈上
	{
		 get { } //Length: 388
	}

	internal static int 丘丅丅东丝丈丈丏丘
	{
		 get { } //Length: 398
	}

	public 上一丐七与丛丐丑丏 丙丑丗丝丁与专世丆
	{
		 get { } //Length: 260
		 set { } //Length: 478
	}

	internal static float 业丒丈东丞丐七七丌
	{
		 get { } //Length: 438
	}

	public float 丝丄丑东专丆丂上丄
	{
		 get { } //Length: 6
	}

	public bool 丟一万三东丑丆丄丏
	{
		 get { } //Length: 67
	}

	public 下丌下丟一丘丗业丐 丟丕丙丘丏丈丈丒业
	{
		 get { } //Length: 396
	}

	private static DungeonsController() { }

	internal DungeonsController() { }

	private void Awake() { }

	public bool CheckForEndRound() { }

	public void DestroyMyPlayer() { }

	public bool get_canPause() { }

	public 下丌下丟一丘丗业丐 get_dungeonDifficulty() { }

	public bool get_isMaster() { }

	public float get_mobModuleDPSMultiplier() { }

	public float get_mobPlayerResistMultiplier() { }

	public 上一丐七与丛丐丑丏 get_roomStatusGlobal() { }

	public float get_timeLeft() { }

	public 下三且上上万丈丆丄 GetCharacterForConnectingPlayer(东丌不丁万万万丒七 丘丂三丕与丛东一业) { }

	public 下三且上上万丈丆丄 GetCharacterForConnectingPlayerNotCreate(东丌不丁万万万丒七 丘丂三丕与丛东一业) { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	public bool OnEventFired(byte 丌丑丟丏丙丞专一万, object[] 不丈丘丙丐丆丅一丆) { }

	private void OnMasterClientSwitched(东丌不丁万万万丒七 丘丂三丕与丛东一业) { }

	private void OnPhotonCustomRoomPropertiesChanged(Hashtable 不丄与七丛一丙丕东) { }

	private void OnPhotonPlayerConnected(东丌不丁万万万丒七 丘丂三丕与丛东一业) { }

	private void OnPhotonPlayerDisconnected(东丌不丁万万万丒七 丘丂三丕与丛东一业) { }

	public void set_roomStatusGlobal(上一丐七与丛丐丑丏 丁丗世下七丒丑丏丒) { }

	private void Start() { }

	private void Update() { }

	[CompilerGenerated]
	internal static void 一下丆丁丏丁丄丂与(Action 丁丗世下七丒丑丏丒) { }

	private Color 一不丟与且丗丏丝丅(int 丆丑丗丝丁业丗丟且) { }

	internal void 丂一丘丐丈丏丘上七(float 下丈一一且丕丕丆丗) { }

	internal static bool 丂丅下丒丘丕丄专丂() { }

	[CompilerGenerated]
	internal static void 丂与丕七丝丝下丝丙(Action<东丌不丁万万万丒七> 丁丗世下七丒丑丏丒) { }

	internal static float 七专东一上丄丂七丂() { }

	[CompilerGenerated]
	internal static void 丄丒七丑丗且专万丙(Action<东丌不丁万万万丒七> 丁丗世下七丒丑丏丒) { }

	private void 丄且世业丏丁东丗丟() { }

	internal static void 丄丙丅丛世下丝三丏() { }

	internal static float 丅丕世丕丕丗丒三丝(下丌下丟一丘丗业丐 丗上专丕丒丁丒丄丅) { }

	internal static int 万丁上丂东丐丐丘丆() { }

	private void 丈且丝丂丛下丝丗丟() { }

	internal void 三且丛丗业丏业丐丘(float 丘万丒丘丗丆丏丘万) { }

	internal static float 下丘上且且且丗丂丛() { }

	private void 丌专丂丆丝世丘业丄() { }

	private void 不丝专丄丞丁丐丕丞() { }

	[CompilerGenerated]
	internal static void 与专东丙丘丟丆与丞(Action<东丌不丁万万万丒七> 丁丗世下七丒丑丏丒) { }

	private void 与业不丏世与丘一丘() { }

	private void 丏丂丁丙丘丐丅一丁(上一丐七与丛丐丑丏 世丅专业丈丒丛丂业) { }

	[CompilerGenerated]
	internal static void 丏万且丈一丕下丅丈(Action<东丌不丁万万万丒七> 丁丗世下七丒丑丏丒) { }

	private void 丏丏丂丅丟丏下下丝() { }

	private void 丏且丂上丛不不丗不() { }

	internal static float 丐丆三与丕丘上丄万() { }

	internal static float 丐丗丑世业一丅上万() { }

	private void 丐且丘且不丞下丙专() { }

	internal void 丐丞世丛万丐上丅丘() { }

	private void 丑七上下丟丁世丝丆(int 丄世下七丄丏丟下丗, int 不丟丏丑丆丄丝丛丑) { }

	internal void 丑丝丆丐不丗丞且与(float 丘下下丙丗丏世不丛) { }

	private void 丒丂丏丂下丏丒东丁(int 丘东丆丐丐与三业丗) { }

	[CompilerGenerated]
	internal static void 丒丌丈丈丏丘丐与丐(Action<东丌不丁万万万丒七> 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal static void 丒丏丌七丝丘丅世万(Action<东丌不丁万万万丒七> 丁丗世下七丒丑丏丒) { }

	internal static void 丒业丁丌丄丄三丈丘(int 丒丞丁丟丙丗丑三不, int 下上丞丐专三丁三丕) { }

	[CompilerGenerated]
	internal static void 专三业丕专世与世丒(Action 丁丗世下七丒丑丏丒) { }

	private void 丗丌丗不一丝世且丕(int 丘东丆丐丐与三业丗) { }

	[CompilerGenerated]
	internal static void 丗丏丛上丂丅丞丝东(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal static void 丗丝丙丅丌丄业丙丅(Action 丁丗世下七丒丑丏丒) { }

	internal static int 且丒丑丙不丛下三不() { }

	internal static float 且且丛业丝且与丝丅() { }

	private void 且丕丐专世丗业丌丑() { }

	private void 丕丞丅丈丅丏丏丏丆() { }

	private void 丕丞丌丞丒丌丟丅下(float 下丈一一且丕丕丆丗) { }

	internal static Texture 世丈丟世东丆丙丐丁(丌丝丆丑丄丁七丟不 丕一与丐一且丘丞丞) { }

	private void 世丝七一上万丅丏下() { }

	internal void 丘丝丄七东下丂丌三(float 丐世丑丈一东丗业七) { }

	private static int 丙三不丛世专丏上丟() { }

	private void 丙不世丂丆东丁丐且(bool 七世世七三丟丌七万) { }

	internal static float 业七万一丗东丞世丕(下丌下丟一丘丗业丐 丗上专丕丒丁丒丄丅) { }

	internal static void 业丒丄丐与丟七丒不(int 丒丞丁丟丙丗丑三不, bool 丛业丒丗丏业业丟丝 = false) { }

	internal void 业专丑丕东丝不东丅(丂丞不丕丝万万三下 且丌丄丕与丁东丌丂) { }

	private void 业丙丟丕与丝丙丄丆() { }

	internal static void 业丛丙丛丏七丗丈丈(string 丈丟丐与三丕丈万七) { }

	private bool 丛丞丒丒丕且且丟丆() { }

	internal static int 东七丅丂丐三丞丏丛() { }

	internal static void 东丅丙丗丕丒与三不() { }

	internal float 丞与丂万丆丘万丑丂() { }

}
