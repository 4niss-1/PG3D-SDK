//Type is in global namespace

internal sealed class SiegeController : MonoBehaviour, 丂丘东丈三丏专丈专
{
	internal enum 丌丄丑丌丙万丝与丑 : int
	{
		None = 0,
		WaitOtherClan = 1,
		WaitClanMembers = 2,
		StartDefend = 3,
		Defend = 4,
		StartAttack = 5,
		Attack = 6,
		Finished = 7,
	}

	internal class 与与丏丟丝上万丘丄
	{
		private float 七丌丟不丏丆业专丅; //Field offset: 0x10
		public int 丁丂丏丙且丘丘业丑; //Field offset: 0x14
		public bool 丌丐不专业丄丞丁与; //Field offset: 0x18
		public bool 下一与东丁丄丌丂丅; //Field offset: 0x19
		public float 丆东专丞丑专下丅丛; //Field offset: 0x1C
		public float 上东上七丘丅丌丘丞; //Field offset: 0x20
		public String[] 丝丗丕丌丄丁业一专; //Field offset: 0x28
		public string 丒一业丙丞丞东东世; //Field offset: 0x30
		public Texture 下与世东专与上丛丛; //Field offset: 0x38

		public 与与丏丟丝上万丘丄(String[] 丝丗丕丌丄丁业一专) { }

		internal bool 丈业丄专丗丟丈丐万(NetworkStartTable 丂下与丞丏丟三且业) { }

		public void 丏丁上丅丛丟且万一() { }

		internal void 丝丟业丘丏丛七东丘(NetworkStartTable 丂下与丞丏丟三且业) { }

	}

	internal static SiegeController 三丄丌丛丏丅与丗丏; //Field offset: 0x0
	private const float 丐世一三丂丞丟七专; //Field offset: 0x0
	private const float 一丏丌万不丈丕且且; //Field offset: 0x0
	internal static float 丌三七世丝丟世丆三; //Field offset: 0x8
	internal static float 七不丁东丕东丕丐丂; //Field offset: 0xC
	public float timerWaitOtherClan; //Field offset: 0x20
	public float timerWaitClanMembers; //Field offset: 0x24
	[东一七七丈不且丝丘]
	public 丌丄丑丌丙万丝与丑 roomStatus; //Field offset: 0x28
	[东一七七丈不且丝丘]
	public 丌丄丑丌丙万丝与丑 lastRoomStatus; //Field offset: 0x2C
	public float matchTime; //Field offset: 0x30
	private float 丛丛一丂丞世七与丄; //Field offset: 0x34
	private float 不丗丌丝业丑丄丟丈; //Field offset: 0x38
	private PhotonView 丙一丝丑下丑丞丈与; //Field offset: 0x40
	[SerializeField]
	internal List<NetworkStartTable> team1; //Field offset: 0x48
	[SerializeField]
	internal List<NetworkStartTable> team2; //Field offset: 0x50
	internal List<NetworkStartTable> 东上下丈丒下丐丁丄; //Field offset: 0x58
	public List<万不丝丐丝丘丈且丌> connectingTeam1; //Field offset: 0x60
	public List<万不丝丐丝丘丈且丌> connectingTeam2; //Field offset: 0x68
	private List<万不丝丐丝丘丈且丌> 丆三七不丄东丈与万; //Field offset: 0x70
	public bool playerStarted; //Field offset: 0x78
	public bool matchStarted; //Field offset: 0x79
	public bool goInterfaceShowed; //Field offset: 0x7A
	[HideInInspector]
	public bool fortInit; //Field offset: 0x7B
	private float 丙万丝丌七丄丈丘丞; //Field offset: 0x7C
	private float 且丌丌丂丑业丌世且; //Field offset: 0x80
	private float 丒丒万丏丒丄丐丗世; //Field offset: 0x84
	[HideInInspector]
	public int mySiegeTeam; //Field offset: 0x88
	public GameObject gatesPosition; //Field offset: 0x90
	private readonly int 丒七丂丏丛上丂丏东; //Field offset: 0x98
	private readonly int 丟专丕与丞丕三丝不; //Field offset: 0x9C
	private readonly int 丈三丑上上丆丈下上; //Field offset: 0xA0
	private readonly int 丏丁不丛世东丝万丙; //Field offset: 0xA4
	private WorldPosIndicationItem 不丒丟上丙丄丆丝丈; //Field offset: 0xA8
	private WorldPosIndicationItem 与丟万丐不丆丞丕丞; //Field offset: 0xB0
	public SiegeTeamsController teamsController; //Field offset: 0xB8
	private bool 且丌一东丅丗丈世丂; //Field offset: 0xC0
	[HideInInspector]
	public float team1Progress; //Field offset: 0xC4
	private float 丂丆三丑丗丝丈丘三; //Field offset: 0xC8
	private bool 下丒丁且万世万丁丈; //Field offset: 0xCC
	[HideInInspector]
	public float team2Progress; //Field offset: 0xD0
	private float 且丅丁万丟专三丁丟; //Field offset: 0xD4
	private bool 丙丗丌三东一且丛专; //Field offset: 0xD8
	private bool 专且且万丆丌不丗一; //Field offset: 0xD9
	private bool 丛一专丆丁丗丒丅丒; //Field offset: 0xDA
	public Dictionary<Int32, 丂且丁丝世丐一丂丕> connectingPlayerCharacters; //Field offset: 0xE0
	public Dictionary<Int32, 丂且丁丝世丐一丂丕> connectingPlayerCharactersBuffer; //Field offset: 0xE8
	public 与与丏丟丝上万丘丄 fort1Animation; //Field offset: 0xF0
	public 与与丏丟丝上万丘丄 fort2Animation; //Field offset: 0xF8
	[HideInInspector]
	public bool myFortReady; //Field offset: 0x100
	private List<SiegeCharacterPoint> 专且专丁丛丝丑丟丏; //Field offset: 0x108
	public string winnerText; //Field offset: 0x110
	private bool 与东七丑丝专万丂三; //Field offset: 0x118

	public int 丁丙丛丛不上丂东丙
	{
		 get { } //Length: 60
	}

	private static int 七丈下丄下丞不丞丟
	{
		private get { } //Length: 102
	}

	public bool 丄业丛一丁一丛丞丁
	{
		 get { } //Length: 67
	}

	internal bool 丅丅丐丂丅丟与专东
	{
		internal get { } //Length: 8
	}

	private WorldPosIndicationItem 丅丕专丟东下世丂丁
	{
		private get { } //Length: 149
	}

	private WorldPosIndicationItem 丏丒丞丁丛丂七东业
	{
		private get { } //Length: 174
	}

	public bool 丒丗丟丌丘丈丆丄世
	{
		 get { } //Length: 64
	}

	internal float 丗丁丄丙丝丄丆下三
	{
		internal get { } //Length: 9
	}

	internal bool 丕三丟丏不丐业丐万
	{
		internal get { } //Length: 8
	}

	public bool 世与世丒且丁丈专丁
	{
		 get { } //Length: 38
	}

	public SiegeContainerGUI 世丕且丂上下丏丕丝
	{
		 get { } //Length: 206
	}

	public bool 丙丆丅丌丗丏上丘世
	{
		 get { } //Length: 315
	}

	public bool 丙丙丗丘丞丐丘丏专
	{
		 get { } //Length: 8
	}

	internal float 东丝专下丁与丟世丙
	{
		internal get { } //Length: 9
	}

	public float 丝丆丙丕丏丆世丒三
	{
		 get { } //Length: 6
	}

	public 丌丄丑丌丙万丝与丑 丟丝丌丘丏专丕与下
	{
		 get { } //Length: 260
		 set { } //Length: 478
	}

	private static SiegeController() { }

	public SiegeController() { }

	public void AddRoundTime(float 丄且丙丐上丞丅且丅) { }

	private void Awake() { }

	public void CheackActualsForts() { }

	public bool CheckForEndRound() { }

	public void DestroyMyPlayer() { }

	public int get_attackTeam() { }

	public bool get_calculateRatingOnNullPlayer() { }

	public bool get_canPause() { }

	public SiegeContainerGUI get_containerUI() { }

	public bool get_inAttackTeam() { }

	public bool get_isMaster() { }

	public bool get_isRoundEnding() { }

	public 丌丄丑丌丙万丝与丑 get_roomStatusGlobal() { }

	public float get_timeLeft() { }

	public string GetAnalyticsEndReasonLabel() { }

	public 丂且丁丝世丐一丂丕 GetCharacterForConnectingPlayer(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅) { }

	public 丂且丁丝世丐一丂丕 GetCharacterForConnectingPlayerNotCreate(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅) { }

	public int GetTeam1Distance() { }

	public int GetTeam2Distance() { }

	public string GetWinningLabel(int 丟丒丝世丂丂不丕下) { }

	public int GetWinningTeam() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	public override bool OnEventFired(byte 且丗丈丌丕丆与不丘, Object[] 丗丐一丕丏丌丕且丐) { }

	private void OnPhotonPlayerConnected(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅) { }

	public void set_roomStatusGlobal(丌丄丑丌丙万丝与丑 丒丂丐丘丂三丅丐丕) { }

	public void ShowBrokenGateSiegeEvent(float 丄且丙丐上丞丅且丅) { }

	public void ShowFortHit() { }

	public void ShowSiegeEvent(string 丁业丞万丌丄丘丕上, bool 世丙丂丈上七三丐丄) { }

	public void ShowSiegeStartEvent() { }

	public void ShowTimeEndSiegeEvent(int 一丘丄一丆三丛丝丏) { }

	private void Update() { }

	private int 一丈上丅上七丑七丗(int 丟丕丈业专丗丛丙专) { }

	private static int 一专丌丟丒丒丑与丅() { }

	private void 丁丄丛丏万丆丘丞一() { }

	private void 丁丏丄丄丅丒丅丆丈() { }

	private void 丂丌丐上七丏丅丒丙() { }

	private void 七丄丕丙丝专丒丛上() { }

	internal void 丄丄上业丟丅丁丆丟(float 且丛下丈丕丐丙丞丆) { }

	private void 丆丗丝丟七与丌丐下() { }

	private void 丈丁丙丌丞业丝丝世(float 丑一丂丄丄丕丌万世, int 丐一丐丏万丞丞丄丄) { }

	private WorldPosIndicationItem 上丄丗世丅丅丄丌丘() { }

	private void 上不丝丄丟丆丕业世(bool 丟丆丕上丈丗三丝丁 = false) { }

	private void 丌丁一丈丂七七世且() { }

	private string 丌下丆丅丂丅丙上丑() { }

	private void 丌丑丙丂丒丘万且丌(int 丟丒丝世丂丂不丕下) { }

	private WorldPosIndicationItem 不一丂丟且不丟不丞() { }

	private void 不丁丒丐下丅七丝上(float 丙丘一丞丝丁与三东, float 世上东东世丑专丆丙, float 丂丆三丑丗丝丈丘三, float 且丅丁万丟专三丁丟, bool 下丒丁且万世万丁丈, bool 丙丗丌三东一且丛专) { }

	private void 丏丁丂且丄丞丏丂丄(out WorldPosIndicationItem 且丄丁丗三七丂丈丄, Transform 丗丛与丝丂丟业上丗) { }

	internal float 丏七不丝丌丏丘三七() { }

	private bool 丏丏业丑丄丗丗丏且() { }

	internal void 丏且丁丆业丐世不万(float 丆下且丝丝丒专丗不) { }

	private void 丏业上丒丏丘不丄业() { }

	private void 丐与丛上一丅丈一丝(int 丟丕丈业专丗丛丙专, String[] 丙下一且不丏丗业丒, String[] 且丞丟丌丈丒丙丅专) { }

	private void 丑万丑丟丆专上丕丏(float 丙丘一丞丝丁与三东, float 世上东东世丑专丆丙, float 丂丆三丑丗丝丈丘三, float 且丅丁万丟专三丁丟, bool 下丒丁且万世万丁丈, bool 丙丗丌三东一且丛专, int 丗丕丝丆丟专丅与万) { }

	private void 丒业丆上上上下丕丑(int 丟丕丈业专丗丛丙专) { }

	internal bool 丒丝丛丝与与下丁东() { }

	private void 专丗丙不三丆专丐与(float 且丛下丈丕丐丙丞丆) { }

	private void 且东丑丂三七世丙丞() { }

	private void 丕丌丝丂丒东丝丛丏(SiegeCharacterPoint[] 丄丐丅丙业三丘丒一, int 丟丕丈业专丗丛丙专) { }

	private void 丕业丒三世万丆万丙(与与丏丟丝上万丘丄 丆丂专丈丂丗丗丘丂, SiegeCharacterPoint[] 丄丐丅丙业三丘丒一, int 丟丕丈业专丗丛丙专) { }

	internal bool 世下世专七丘丘上万() { }

	internal float 业丙且七丂七上丁丕() { }

	private void 业丞丝丌丆丄丘丑丂() { }

	private bool 业丟七丑且东丟专上() { }

	private void 丛丝不丈丄丐丈丐丒(丌丄丑丌丙万丝与丑 丑下丘丂丒丗与丘上) { }

	private int 东丝丞丘业专丛丆一(string 丗万业丞丑丏丙丌丂, int 专七不七丄丂丛丄丞) { }

	private void 东丞业丄丛丄一丗丁() { }

	private void 丝丐丝东丘丁丟丌丁(int 丟丒丝世丂丂不丕下) { }

	private void 丞丐一丄丂万上丒丅() { }

	private void 丟七业东世丟丈上丌(int 丂与上三丆七丒三丈) { }

	private void 丟专丝丅丈丒丏丅万(bool 与丁丈上丐丈丂丘丆) { }

}
