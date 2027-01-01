//Type is in global namespace

internal sealed class BattleRoyaleController : MonoBehaviour, 业丐丌专七丞丙丘丌
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair<string, 专与丂不丞丘丅丅丒>, string> <>9__84_0; //Field offset: 0x8
		public static Func<KeyValuePair<string, 专与丂不丞丘丅丅丒>, bool> <>9__84_3; //Field offset: 0x10
		public static Func<KeyValuePair<string, 专与丂不丞丘丅丅丒>, string> <>9__86_0; //Field offset: 0x18
		public static Func<string, bool> <>9__86_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal string 七三业丞不下丕东丂(KeyValuePair<string, 专与丂不丞丘丅丅丒> x) { }

		internal bool 丆下丝丟业与丘下丒(string x) { }

		internal bool 与丆一专专丆丐东丏(KeyValuePair<string, 专与丂不丞丘丅丅丒> z) { }

		internal string 丝丏丐丘业丈丟丕专(KeyValuePair<string, 专与丂不丞丘丅丅丒> x) { }

	}

	[CompilerGenerated]
	private sealed class 丆上丞丂专万与丞丈
	{
		public string playerSquadId; //Field offset: 0x10
		public bool amIDead; //Field offset: 0x18

		public 丆上丞丂专万与丞丈() { }

		internal bool 丒业丘丗丞丕丄丟七(专与丂不丞丘丅丅丒 x) { }

		internal bool 丟丒丟下丑丟丈业丛(专与丂不丞丘丅丅丒 x) { }

	}

	public enum 上一丐七与丛丐丑丏
	{
		None = 0,
		Closed = 1,
	}

	[CompilerGenerated]
	private sealed class 丘丏万丞丘丌丒丝丛
	{
		public string x; //Field offset: 0x10

		public 丘丏万丞丘丌丒丝丛() { }

		internal bool 丂丅丞专业不丁丕丞(KeyValuePair<string, 专与丂不丞丘丅丅丒> y) { }

	}

	private const bool 丞丑丏东丙丁丘专万; //Field offset: 0x0
	internal const int 世不丈丛丙丌丌丗东; //Field offset: 0x0
	private static BattleRoyaleController 丙丞三东丐丈下丛丝; //Field offset: 0x0
	internal static float 丂丄一世丘丌丙上东; //Field offset: 0x8
	internal static float 七丙丂丒丕一丏丏丐; //Field offset: 0xC
	internal static float 丘三丟丙丗三丗与世; //Field offset: 0x10
	internal static float 一丝丏丟丅丂丐丘丏; //Field offset: 0x14
	internal static float 丈丂不业下世丂丛世; //Field offset: 0x18
	[SerializeField]
	private AudioClip killZoneStartMovesAudioClip; //Field offset: 0x20
	[SerializeField]
	private AudioClip safeZoneStartMovesAudioClip; //Field offset: 0x28
	public SafeZonesController safeZones; //Field offset: 0x30
	public Bounds mapBounds; //Field offset: 0x38
	public bool isStartGame; //Field offset: 0x50
	public bool isStartTimer; //Field offset: 0x51
	public bool isStartGameInitialized; //Field offset: 0x52
	public string roomConnectedName; //Field offset: 0x58
	public bool theEnd; //Field offset: 0x60
	public bool isRunPlayer; //Field offset: 0x61
	public float startTimer; //Field offset: 0x64
	private float 丙丙丄专且三专三下; //Field offset: 0x68
	private float 且东丗丄一丟丕东丂; //Field offset: 0x6C
	private bool 业且上丈丛一丝世丙; //Field offset: 0x70
	public float startZoneTimeShow; //Field offset: 0x74
	public float startZoneTimeStay; //Field offset: 0x78
	public bool playerDead; //Field offset: 0x7C
	private Vector3[] 一丒丞且丌东丒丌与; //Field offset: 0x80
	[HideInInspector]
	public float timeInGame; //Field offset: 0x88
	private float 丝一专丒丆七东七与; //Field offset: 0x8C
	private 丁世专世上业丅丈丙 丈世丟东丟七丗丛三; //Field offset: 0x90
	public int minCountPlayer; //Field offset: 0x98
	public bool isEnd; //Field offset: 0x9C
	public bool isDraw; //Field offset: 0x9D
	private int 丄丛一七丆东丁丂与; //Field offset: 0xA0
	public bool fadeMusic; //Field offset: 0xA4
	private bool 上丆下丐丐业丘丝丅; //Field offset: 0xA5
	[HideInInspector]
	public PhotonView photonView; //Field offset: 0xA8
	internal Dictionary<string, 专与丂不丞丘丅丅丒> 丝丝且与丙且三一丅; //Field offset: 0xB0
	public Transform shutle; //Field offset: 0xB8
	public Transform[] shutlePaths; //Field offset: 0xC0
	public Transform tutorialShuttlePath; //Field offset: 0xC8
	private int 丒丅万丙丝丗下且且; //Field offset: 0xD0
	public float timeFlyShutle; //Field offset: 0xD4
	public Vector3 startPathPoint; //Field offset: 0xD8
	public Vector3 endPathPoint; //Field offset: 0xE4
	private string 世业丕一七丌世丄丝; //Field offset: 0xF0
	private string 世丈丟丆丟丄丁一三; //Field offset: 0xF8
	private string 一丏丘七丅丝丂丙丑; //Field offset: 0x100
	private string 与丈丒丛丞世万与丘; //Field offset: 0x108
	private bool 丂丒丄丟丆丟丂丁丝; //Field offset: 0x110
	private bool 七万上丙下丆丐且丌; //Field offset: 0x111
	private float 丈七丕丘世不丐东丛; //Field offset: 0x114
	private bool 丛东丐丏万丆丙专丆; //Field offset: 0x118
	private bool 丈专丙丟丒丟丝东专; //Field offset: 0x119
	[SerializeField]
	private float backgroundMusicOffPlayerPositionY; //Field offset: 0x11C
	[Header("Партикл тучи над игроком")]
	[SerializeField]
	private GameObject _outOfZoneParticles; //Field offset: 0x120
	internal bool 一且专丛丙丝不丌丙; //Field offset: 0x128
	internal bool 下与丘世丙丒丞与丌; //Field offset: 0x129
	[Space(10)]
	public string mySquadID; //Field offset: 0x130
	[SerializeField]
	internal List<NetworkStartTable> mySquad; //Field offset: 0x138
	public HashSet<string> squadsIDs; //Field offset: 0x140
	public bool squadMode; //Field offset: 0x148
	public bool notAloneInMatch; //Field offset: 0x149
	public Transform road; //Field offset: 0x150
	public Vector3 initPosRoad; //Field offset: 0x158
	public float deltaPosRoadInFly; //Field offset: 0x164
	public float markersRaysDisableDistance; //Field offset: 0x168
	public float markersRaysStartDisableDistance; //Field offset: 0x16C
	public float markersRingsDisableDistance; //Field offset: 0x170
	public float markersRingsStartDisableDistance; //Field offset: 0x174
	public Dictionary<string, int> SquadPlaces; //Field offset: 0x178
	internal bool 丏丆丞专东万丛专丛; //Field offset: 0x180
	private HashSet<string> 丐丗丟七丆丅丛业丟; //Field offset: 0x188
	[SerializeField]
	internal List<丒万丈丏丘上一丄专> squadInfo; //Field offset: 0x190
	private Dictionary<string, List<int>> 下与丅一不上丁专丆; //Field offset: 0x198
	private WorldPosIndicationItem_RoyaleSquad[] 丘丆丒不业丑丙丁丐; //Field offset: 0x1A0

	internal static double 上丄丂丒丅且丞丌七
	{
		 get { } //Length: 387
		 set { } //Length: 379
	}

	public int 上与世不丛下丈业丛
	{
		 get { } //Length: 520
	}

	internal static int 丌丕丐丑丘丈业丄丛
	{
		 get { } //Length: 386
	}

	internal 丁世专世上业丅丈丙 不七丗丌世丕东业专
	{
		 get { } //Length: 8
	}

	internal bool 不东万丄丌丒丟丛丝
	{
		 get { } //Length: 12
	}

	public GameObject 丐丟丂丟丝丈丆丙丟
	{
		 get { } //Length: 8
	}

	public int 丑丛三丝万丅丙丕万
	{
		 get { } //Length: 406
	}

	public 上一丐七与丛丐丑丏 丙丟丆丒东丁东丟一
	{
		 get { } //Length: 260
		 set { } //Length: 259
	}

	internal static BattleRoyaleController 丞丙丞丈东丝丛丅专
	{
		 get { } //Length: 78
	}

	private static BattleRoyaleController() { }

	public BattleRoyaleController() { }

	private void Awake() { }

	public int get_DeadSquadsCount() { }

	public GameObject get_OutOfZoneParticles() { }

	public 上一丐七与丛丐丑丏 get_roomStatus() { }

	public int get_TotalSquadsCount() { }

	public int GetAlivePlayerCount() { }

	public int GetPlayerCountInMatch() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	public bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

	public void OnPlayerRespawn() { }

	public void set_roomStatus(上一丐七与丛丐丑丏 丁丗世下七丒丑丏丒) { }

	private void Update() { }

	public void UpdatePlayerScores() { }

	private Color 一不丟与且丗丏丝丅(int 丆丑丗丝丁业丗丟且) { }

	internal void 一与丒丂一丘丒七丁() { }

	private void 丁丁丝丐丗丑上丏七() { }

	internal void 丁丌丗丒丁丆且丁专(bool 下丞丈丅丒下丗丏三) { }

	internal void 七丅七丅丒丈上与丘(NetworkStartTable 不丄与七丛一丙丕东) { }

	internal static float 七不丑业丛万丛丕且(int 丝专丗上丁丟丅丏丅) { }

	internal 丁世专世上业丅丈丙 丄丆与专丛丐丗丙丕() { }

	internal bool 丅七丟丄丅专东丘丁() { }

	internal void 丅且一专丒丄丒丐丆() { }

	internal static double 万业下丆万丂丞丟丕() { }

	internal void 上丂丐七业下上丁丒(PlayerBotInstance 七丙丝万专丑丌三一) { }

	internal bool 下丄丗丝万丂丗不丂(string 丟丘不丗丞丂丗世丅) { }

	private void 下丒丘业丛一东丂丙() { }

	internal static void 下东七丏万东丝不丌(double 丁丗世下七丒丑丏丒) { }

	private void 丌丁丕三丌丗七丝业(bool 丈且万上东丈丂丝丕 = false) { }

	internal void 丌与不丗丂丅万丑与(PlayerBotInstance 丝业丟丒丌丁丆丏丏) { }

	private void 与专下丆丑丗丒丛东() { }

	internal static BattleRoyaleController 与丟丏丏丌丛丟专丝() { }

	internal void 丏下上丌丐丕丞丝丟(int 丛业不下一丁丕丐东) { }

	private void 专一一丄丏七丙丄丒(NetworkStartTable 丘丂三丕与丛东一业) { }

	private void 专丐丛丐丐丝丟丌丑() { }

	internal int 丗不东丏东东下且丌() { }

	private void 丗业丄丌世丝万丈世() { }

	private void 丗丛七丄丅丁丂丐丁() { }

	[CompilerGenerated]
	private bool 且丈下不业丅丞专丅(Transform 丈丘专丁丒万丄丒丝) { }

	private void 且丝丛一丕不七七与(东丌不丁万万万丒七 丝专丂丐丄丆万丕丅) { }

	internal void 世丏丝上丘丁万丑丐(float 业三丐上丌不丛万丙) { }

	private void 世丐三业丙丈丟丒丕() { }

	private void 世丝七一上万丅丏下() { }

	private void 丙丄丗业丏丞丒不丗(东丌不丁万万万丒七 丘丂三丕与丛东一业, string 且丙丌丛世丈丈业万) { }

	private void 丙丌专丝丗专三丅专() { }

	internal void 业丑丄丌三世丕丐丘() { }

	[CompilerGenerated]
	private bool 业丑丏丈丟丑世丌万(string 丈丘专丁丒万丄丒丝) { }

	internal static int 丛丗上丙世丄万丆丛(int 丝专丗上丁丟丅丏丅) { }

	internal static int 东七丅丂丐三丞丏丛() { }

	private int 丞上丄丛不丗业专上(NetworkStartTable 丘丂三丕与丛东一业) { }

}
