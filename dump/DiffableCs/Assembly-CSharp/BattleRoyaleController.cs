//Type is in global namespace

internal sealed class BattleRoyaleController : MonoBehaviour, 丂丘东丈三丏专丈专
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, 丅一三丝丅丗丅不三>, String> <>9__84_0; //Field offset: 0x8
		public static Func<KeyValuePair`2<String, 丅一三丝丅丗丅不三>, Boolean> <>9__84_3; //Field offset: 0x10
		public static Func<KeyValuePair`2<String, 丅一三丝丅丗丅不三>, String> <>9__86_0; //Field offset: 0x18
		public static Func<String, Boolean> <>9__86_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool 万与三丄丆丏七丟且(KeyValuePair<String, 丅一三丝丅丗丅不三> z) { }

		internal string 专业丟万丌丝业丄丞(KeyValuePair<String, 丅一三丝丅丗丅不三> x) { }

		internal bool 丗三与丅东上上万丅(string x) { }

		internal string 丞丕上丌丐万丂丌丕(KeyValuePair<String, 丅一三丝丅丗丅不三> x) { }

	}

	[CompilerGenerated]
	private sealed class 丆专丑丑丛世七不上
	{
		public string playerSquadId; //Field offset: 0x10
		public bool amIDead; //Field offset: 0x18

		public 丆专丑丑丛世七不上() { }

		internal bool 三丄与丆丅丕丏丆丈(丅一三丝丅丗丅不三 x) { }

		internal bool 丑一东专东东且丁丝(丅一三丝丅丗丅不三 x) { }

	}

	[CompilerGenerated]
	private sealed class 三丈丄丞专丌上三专
	{
		public string x; //Field offset: 0x10

		public 三丈丄丞专丌上三专() { }

		internal bool 万丆且丟世丞丁一丝(KeyValuePair<String, 丅一三丝丅丗丅不三> y) { }

	}

	internal enum 丌丄丑丌丙万丝与丑 : int
	{
		None = 0,
		Closed = 1,
	}

	private const bool 上七且丄丘丗世万丌; //Field offset: 0x0
	internal const int 丁丅三丝丘与丛丅三; //Field offset: 0x0
	private static BattleRoyaleController 丏世丑丌且丂业丒世; //Field offset: 0x0
	internal static float 丒七不下丏丄上丑业; //Field offset: 0x8
	internal static float 丕丛丁丕东丌丏丞万; //Field offset: 0xC
	internal static float 与丐丆丌丈丟丒丒丒; //Field offset: 0x10
	internal static float 七丟丂丄丐丂丑丒世; //Field offset: 0x14
	internal static float 丁丐专专丌丕一丗业; //Field offset: 0x18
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
	private float 不丟丏业丁丆丞丌三; //Field offset: 0x68
	private float 三且三下丈丁丐丑丛; //Field offset: 0x6C
	private bool 业丑丆万丝世万丂业; //Field offset: 0x70
	public float startZoneTimeShow; //Field offset: 0x74
	public float startZoneTimeStay; //Field offset: 0x78
	public bool playerDead; //Field offset: 0x7C
	private Vector3[] 东丈丌七丈丌东丞丅; //Field offset: 0x80
	[HideInInspector]
	public float timeInGame; //Field offset: 0x88
	private float 丟丕丁东专丆东丄丑; //Field offset: 0x8C
	private 丟业与丅丈上丐丄丄 丏丞丟丌丆丂且丆丌; //Field offset: 0x90
	public int minCountPlayer; //Field offset: 0x98
	public bool isEnd; //Field offset: 0x9C
	public bool isDraw; //Field offset: 0x9D
	private int 丙丂丗丏与上丐丏丈; //Field offset: 0xA0
	public bool fadeMusic; //Field offset: 0xA4
	private bool 丅三丘丗七东丑丟一; //Field offset: 0xA5
	[HideInInspector]
	public PhotonView photonView; //Field offset: 0xA8
	internal Dictionary<String, 丅一三丝丅丗丅不三> 丞世丁丐专丅丄丐丏; //Field offset: 0xB0
	public Transform shutle; //Field offset: 0xB8
	public Transform[] shutlePaths; //Field offset: 0xC0
	public Transform tutorialShuttlePath; //Field offset: 0xC8
	private int 下且七丑万丁与三丅; //Field offset: 0xD0
	public float timeFlyShutle; //Field offset: 0xD4
	public Vector3 startPathPoint; //Field offset: 0xD8
	public Vector3 endPathPoint; //Field offset: 0xE4
	private string 丛丛丌丈丟三丛丗不; //Field offset: 0xF0
	private string 丑与丈丅丏一上丘三; //Field offset: 0xF8
	private string 丐上丘丁丑丐专与丗; //Field offset: 0x100
	private string 丗丕七丛丈丒三三不; //Field offset: 0x108
	private bool 业七丏丘丟丘丒丈丑; //Field offset: 0x110
	private bool 丅丈丏东丕丙七丌丒; //Field offset: 0x111
	private float 业丌专专不丒丐丐丑; //Field offset: 0x114
	private bool 丑丐丒丗丑上丕丗且; //Field offset: 0x118
	private bool 上世一丙万七丞三上; //Field offset: 0x119
	[SerializeField]
	private float backgroundMusicOffPlayerPositionY; //Field offset: 0x11C
	[Header("Партикл тучи над игроком")]
	[SerializeField]
	private GameObject _outOfZoneParticles; //Field offset: 0x120
	internal bool 与东七丑丝专万丂三; //Field offset: 0x128
	internal bool 三下万丏且丛世东丈; //Field offset: 0x129
	[Space(10)]
	public string mySquadID; //Field offset: 0x130
	[SerializeField]
	internal List<NetworkStartTable> mySquad; //Field offset: 0x138
	public HashSet<String> squadsIDs; //Field offset: 0x140
	public bool squadMode; //Field offset: 0x148
	public bool notAloneInMatch; //Field offset: 0x149
	public Transform road; //Field offset: 0x150
	public Vector3 initPosRoad; //Field offset: 0x158
	public float deltaPosRoadInFly; //Field offset: 0x164
	public float markersRaysDisableDistance; //Field offset: 0x168
	public float markersRaysStartDisableDistance; //Field offset: 0x16C
	public float markersRingsDisableDistance; //Field offset: 0x170
	public float markersRingsStartDisableDistance; //Field offset: 0x174
	public Dictionary<String, Int32> SquadPlaces; //Field offset: 0x178
	internal bool 丝丒万丏与丘丕下一; //Field offset: 0x180
	private HashSet<String> 三一丐世丅专不丗丗; //Field offset: 0x188
	[SerializeField]
	internal List<且且与丑万丄上丗丛> squadInfo; //Field offset: 0x190
	private Dictionary<String, List`1<Int32>> 丄且万丘丄与万丌丛; //Field offset: 0x198
	private WorldPosIndicationItem_RoyaleSquad[] 丙上丆业上丒与丝业; //Field offset: 0x1A0

	public 丌丄丑丌丙万丝与丑 丅专且丘丕丘三三丁
	{
		 get { } //Length: 260
		 set { } //Length: 259
	}

	public int 三三世且丗丛丐丛丄
	{
		 get { } //Length: 520
	}

	public GameObject 下丅三丏丞专三丐丕
	{
		 get { } //Length: 8
	}

	internal static BattleRoyaleController 下专专丆丞下东丂万
	{
		internal get { } //Length: 78
	}

	internal bool 丌东丕丈丑丒丑丞丈
	{
		internal get { } //Length: 12
	}

	internal static double 与丛三专七丘丕七丛
	{
		internal get { } //Length: 387
		internal set { } //Length: 379
	}

	internal 丟业与丅丈上丐丄丄 丏丌丛世丌丘丕丛且
	{
		internal get { } //Length: 8
	}

	internal static int 丗丐一专七丗丑丛且
	{
		internal get { } //Length: 386
	}

	public int 丝丆丗丐上不不专丈
	{
		 get { } //Length: 406
	}

	private static BattleRoyaleController() { }

	public BattleRoyaleController() { }

	private void Awake() { }

	public int get_DeadSquadsCount() { }

	public GameObject get_OutOfZoneParticles() { }

	public 丌丄丑丌丙万丝与丑 get_roomStatus() { }

	public int get_TotalSquadsCount() { }

	public int GetAlivePlayerCount() { }

	public int GetPlayerCountInMatch() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	public override bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	public void OnPlayerRespawn() { }

	public void set_roomStatus(丌丄丑丌丙万丝与丑 丒丂丐丘丂三丅丐丕) { }

	private void Update() { }

	public void UpdatePlayerScores() { }

	private void 一丅丅丆丈丗三丐世(NetworkStartTable 且丈丂下万专丆丅丅) { }

	[CompilerGenerated]
	private bool 一丞七丗丗丄且丆丏(Transform 且三业与丅一丐丒丝) { }

	private void 丂上丄丄丈丘丞丙丗(bool 丏丁丟丅丙丏与与丅 = false) { }

	private void 丂下下丛丘七上世丝(万不丝丐丝丘丈且丌 丑专七丟丒三专东且) { }

	internal static double 丂专丌七丈丞丟丅丟() { }

	[CompilerGenerated]
	private bool 丂丝丈丘七丝下丏丘(string 且三业与丅一丐丒丝) { }

	private void 七丄七丌丘三业丆丝() { }

	private void 丆丂丄业一丞丑丁丘() { }

	private void 丆世丅专业丗丟七丒() { }

	internal static int 丆东丄业丆专不一丟(int 三丈东丈一丙万东丅) { }

	internal bool 万不上世丂业三丂丈() { }

	private void 万丞丝丟业丗业丝丆(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅, string 上丗丗丒东丑丈丄丏) { }

	private void 丈东丞世丌业丄与丌() { }

	internal bool 三丂丘东一丝丆上丌(string 丒丂丄丂世丐丅业丘) { }

	internal void 丌七丏丗专世下与丒(int 下下丏丅丒世丌丞丛) { }

	internal void 不丗丛丑丝与三丈丂(PlayerBotInstance 丘丗丝丞丄丐且世丘) { }

	internal void 与不丈世一下丗丅丙(NetworkStartTable 丂下与丞丏丟三且业) { }

	private void 丏丈下世专专丁丗丟() { }

	private void 丐丌丆世丏丘世丏丁() { }

	internal void 专丅丄世丒东下与丞() { }

	internal static BattleRoyaleController 专丅丈丅丗七一丕丛() { }

	internal static void 专丆下丘丕丙丌丁丌(double 丒丂丐丘丂三丅丐丕) { }

	internal static float 专丐丒丑世丒下一丕(int 三丈东丈一丙万东丅) { }

	private void 丗丑万丁丅丌丝丞丆() { }

	internal void 丗丞万业丂丈丌专丛() { }

	private int 且丄丈下丛一丈一丑(NetworkStartTable 且丈丂下万专丆丅丅) { }

	private void 丕一丑丏丗专丛丞七() { }

	internal void 丕丏丄丙丙丗世丒专(float 丐上丅丏丑丐丐业丙) { }

	internal int 丘丐与丑东丞丆万丐() { }

	internal 丟业与丅丈上丐丄丄 丘且丒世丟万丂丑丂() { }

	private Color 业且世丕丒不丏不丈(int 丙专丐专且一丈丙不) { }

	internal void 业丙丙丟不东三丙业() { }

	internal void 丛东与丗丒丆丌一东(PlayerBotInstance 丈丛丞丌一东丅不丙) { }

	private void 东丝七且丕丅世丘不() { }

	internal static int 丝七万上东世东丂丐() { }

	internal void 丟丐万下丞三下丘与(bool 且丁丈丁与丁丄丞丐) { }

}
