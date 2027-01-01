//Type is in global namespace

internal sealed class SiegeController : MonoBehaviour, 业丐丌专七丞丙丘丌
{
	public class 丁丞丗上专丐丙丂万
	{
		private float 丕丐丐业丙丒丝七丗; //Field offset: 0x10
		public int 上不丁上万丁专丗丛; //Field offset: 0x14
		public bool 丏丛丏不下丗丒丂与; //Field offset: 0x18
		public bool 丐丘丗丆下专东东丟; //Field offset: 0x19
		public float 三丈丁且丁一丗丐下; //Field offset: 0x1C
		public float 三三专丁丕上业不丝; //Field offset: 0x20
		public string[] 丙丞下丑丟丘不专业; //Field offset: 0x28
		public string 丄且丘丞丂丄世丂丆; //Field offset: 0x30
		public Texture 七丌丗丞且世丈丈丏; //Field offset: 0x38

		public 丁丞丗上专丐丙丂万(string[] 丙丞下丑丟丘不专业) { }

		internal bool 与且丞丏丆且丗丗丁(NetworkStartTable 不丄与七丛一丙丕东) { }

		internal void 业且丐丆丙下丕丙七(NetworkStartTable 不丄与七丛一丙丕东) { }

		public void 丛丟下丈业业丁丞一() { }

	}

	public enum 上一丐七与丛丐丑丏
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

	internal static SiegeController 丆丐丗丘与丒丟丛万; //Field offset: 0x0
	private const float 丐东丂丞丈且丈不东; //Field offset: 0x0
	private const float 丘丄丆丗丟三丏万东; //Field offset: 0x0
	internal static float 丏一丑丒万丆世东下; //Field offset: 0x8
	internal static float 七丕与丕上丘与三业; //Field offset: 0xC
	public float timerWaitOtherClan; //Field offset: 0x20
	public float timerWaitClanMembers; //Field offset: 0x24
	[不丒丛东三丑不丆丏]
	public 上一丐七与丛丐丑丏 roomStatus; //Field offset: 0x28
	[不丒丛东三丑不丆丏]
	public 上一丐七与丛丐丑丏 lastRoomStatus; //Field offset: 0x2C
	public float matchTime; //Field offset: 0x30
	private float 下丏世丕万丁丗丑不; //Field offset: 0x34
	private float 丗三丝丈三且丙丄上; //Field offset: 0x38
	private PhotonView 丘丐丑丕丈丞丙且丆; //Field offset: 0x40
	[SerializeField]
	internal List<NetworkStartTable> team1; //Field offset: 0x48
	[SerializeField]
	internal List<NetworkStartTable> team2; //Field offset: 0x50
	internal List<NetworkStartTable> 丞丐不丏丌丞丕丗一; //Field offset: 0x58
	public List<东丌不丁万万万丒七> connectingTeam1; //Field offset: 0x60
	public List<东丌不丁万万万丒七> connectingTeam2; //Field offset: 0x68
	private List<东丌不丁万万万丒七> 丐丟丟丛丑丂丄丟东; //Field offset: 0x70
	public bool playerStarted; //Field offset: 0x78
	public bool matchStarted; //Field offset: 0x79
	public bool goInterfaceShowed; //Field offset: 0x7A
	[HideInInspector]
	public bool fortInit; //Field offset: 0x7B
	private float 不三丄丒丂丂丝上丒; //Field offset: 0x7C
	private float 万丗丑丗三丄丂丗与; //Field offset: 0x80
	private float 丌丈上东丄三东万七; //Field offset: 0x84
	[HideInInspector]
	public int mySiegeTeam; //Field offset: 0x88
	public GameObject gatesPosition; //Field offset: 0x90
	private readonly int 丝与专东丂丂丛丕丏; //Field offset: 0x98
	private readonly int 丛丁丂业丕东东丟世; //Field offset: 0x9C
	private readonly int 丗丁专一下上且丝丕; //Field offset: 0xA0
	private readonly int 丗丛丘丝丐丏丞丑丈; //Field offset: 0xA4
	private WorldPosIndicationItem 丂丌丕丘丘三丞丝丟; //Field offset: 0xA8
	private WorldPosIndicationItem 业丛丟丛上上丂丆与; //Field offset: 0xB0
	public SiegeTeamsController teamsController; //Field offset: 0xB8
	private bool 丈丁丞上专世东丝三; //Field offset: 0xC0
	[HideInInspector]
	public float team1Progress; //Field offset: 0xC4
	private float 三丐下业丏丕丅丟丅; //Field offset: 0xC8
	private bool 丅下东丂丂且丆丌不; //Field offset: 0xCC
	[HideInInspector]
	public float team2Progress; //Field offset: 0xD0
	private float 丙业丑丞丁丐丈专丈; //Field offset: 0xD4
	private bool 丅丙丛丘一专丄丘丐; //Field offset: 0xD8
	private bool 丄丂下丆三不丅下丅; //Field offset: 0xD9
	private bool 丅东丐三丑丏丟丙丞; //Field offset: 0xDA
	public Dictionary<int, 下三且上上万丈丆丄> connectingPlayerCharacters; //Field offset: 0xE0
	public Dictionary<int, 下三且上上万丈丆丄> connectingPlayerCharactersBuffer; //Field offset: 0xE8
	public 丁丞丗上专丐丙丂万 fort1Animation; //Field offset: 0xF0
	public 丁丞丗上专丐丙丂万 fort2Animation; //Field offset: 0xF8
	[HideInInspector]
	public bool myFortReady; //Field offset: 0x100
	private List<SiegeCharacterPoint> 专丅丞万下丞丗丐上; //Field offset: 0x108
	public string winnerText; //Field offset: 0x110
	private bool 一且专丛丙丝不丌丙; //Field offset: 0x118

	private static int 丁丑丝世丟丑三东且
	{
		 get { } //Length: 102
	}

	public int 丁丙丌丗丏业丐丗世
	{
		 get { } //Length: 60
	}

	internal float 七丈丈一丙丕丌丁丄
	{
		 get { } //Length: 9
	}

	public bool 万三不丁丆丘丆丑专
	{
		 get { } //Length: 64
	}

	internal bool 上丕丁丆丛丘丆丙世
	{
		 get { } //Length: 8
	}

	private WorldPosIndicationItem 上世丏丗上三丗丑丙
	{
		 get { } //Length: 149
	}

	internal float 下丆丘丞万丌丈且丘
	{
		 get { } //Length: 9
	}

	public bool 与万且丏丗丄丝丏丛
	{
		 get { } //Length: 38
	}

	public SiegeContainerGUI 丑丒丛不丈丑丝丝丆
	{
		 get { } //Length: 206
	}

	public bool 丒丕丗万下丁丟丈丏
	{
		 get { } //Length: 8
	}

	private WorldPosIndicationItem 专丞一丝丝丐三丅丙
	{
		 get { } //Length: 174
	}

	public bool 丗丌七丄丟丌丙丈丟
	{
		 get { } //Length: 315
	}

	public 上一丐七与丛丐丑丏 丙丑丗丝丁与专世丆
	{
		 get { } //Length: 260
		 set { } //Length: 478
	}

	internal bool 业丏丙丗丈丅三万丙
	{
		 get { } //Length: 8
	}

	public float 丝丄丑东专丆丂上丄
	{
		 get { } //Length: 6
	}

	public bool 丟一万三东丑丆丄丏
	{
		 get { } //Length: 67
	}

	private static SiegeController() { }

	public SiegeController() { }

	public void AddRoundTime(float 丐业丁丞不丕且与七) { }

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

	public 上一丐七与丛丐丑丏 get_roomStatusGlobal() { }

	public float get_timeLeft() { }

	public string GetAnalyticsEndReasonLabel() { }

	public 下三且上上万丈丆丄 GetCharacterForConnectingPlayer(东丌不丁万万万丒七 丘丂三丕与丛东一业) { }

	public 下三且上上万丈丆丄 GetCharacterForConnectingPlayerNotCreate(东丌不丁万万万丒七 丘丂三丕与丛东一业) { }

	public int GetTeam1Distance() { }

	public int GetTeam2Distance() { }

	public string GetWinningLabel(int 丞丐与丏丙丕丏三丞) { }

	public int GetWinningTeam() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	public bool OnEventFired(byte 丌丑丟丏丙丞专一万, object[] 不丈丘丙丐丆丅一丆) { }

	private void OnPhotonPlayerConnected(东丌不丁万万万丒七 丘丂三丕与丛东一业) { }

	public void set_roomStatusGlobal(上一丐七与丛丐丑丏 丁丗世下七丒丑丏丒) { }

	public void ShowBrokenGateSiegeEvent(float 丐业丁丞不丕且与七) { }

	public void ShowFortHit() { }

	public void ShowSiegeEvent(string 丄七丏丝万万丈三且, bool 丞丄三丆丌丒丘丛上) { }

	public void ShowSiegeStartEvent() { }

	public void ShowTimeEndSiegeEvent(int 七丁三丆世不东七丂) { }

	private void Update() { }

	private int 一丁不丞丑丒下丏与(string 世丒世业七丒丕业东, int 丛丅丕丝丞丑一丈丛) { }

	private void 一丘丄与丐下丝丟业(丁丞丗上专丐丙丂万 东与丁丈上下丑丄不, SiegeCharacterPoint[] 丌专不丟丐丞不业万, int 丅丆不丙丈丘七专丐) { }

	private void 一业丆丛丅下七一丏(float 丌丑且丒不丅专丐丝, float 丒专七且三丝万下丘, float 三丐下业丏丕丅丟丅, float 丙业丑丞丁丐丈专丈, bool 丅下东丂丂且丆丌不, bool 丅丙丛丘一专丄丘丐) { }

	private void 丁丄业丗丑丒丒三丁() { }

	internal void 丂一丘丐丈丏丘上七(float 下丈一一且丕丕丆丗) { }

	private string 七丂三专丌丙丑丞丗() { }

	private void 七三东丆丁丐七丗丄(out WorldPosIndicationItem 丝丄丘丕专不且丏丂, Transform 世丐不世不东万丘丈) { }

	internal float 七丗丘一丐上丛丟专() { }

	private void 丄且世业丏丁东丗丟() { }

	private void 丄丟三不世丝且世东(int 丅丆不丙丈丘七专丐, string[] 上丐丁丒丙世七丕丂, string[] 丁七业丘丈丅丈世丝) { }

	private void 丈且丝丂丛下丝丗丟() { }

	private void 三丄丐丒一丐丈丆丈(bool 业且丄丟三丞万丘万) { }

	private void 下丂丆三丈丌丌三丏(int 丞丐与丏丙丕丏三丞) { }

	private void 下丅世丛丏丂业丒不() { }

	internal float 丌丈世一丘丛三万万() { }

	private void 丌专丂丆丝世丘业丄() { }

	private void 丌丝一丙与三丁丐丈(int 丅丆不丙丈丘七专丐) { }

	private WorldPosIndicationItem 不丅丙万丅不东万丈() { }

	private void 不丝专丄丞丁丐丕丞() { }

	private bool 与业丟一与且丘丘丙() { }

	internal bool 与东丏一东丈且丈万() { }

	private void 与丟不与七丞上业丐() { }

	private void 丏丂丁丙丘丐丅一丁(上一丐七与丛丐丑丏 世丅专业丈丒丛丂业) { }

	internal void 丑丝丆丐不丗丞且与(float 丘下下丙丗丏世不丛) { }

	private void 丒丞丁丄业丑丂世丞() { }

	internal bool 专三丄丌丒世丙丙丏() { }

	private void 专业东丟与专丘专下(int 丞丐与丏丙丕丏三丞) { }

	private void 专丟丗丗丂世东不丐() { }

	private WorldPosIndicationItem 丗专丄丅丆丗丝丙下() { }

	private void 且丕丐专世丗业丌丑(int 下与上万丂下丆与东) { }

	private void 丕丞丅丈丅丏丏丏丆() { }

	private void 丕丞丌丞丒丌丟丅下(float 下丈一一且丕丕丆丗) { }

	private static int 世三七丂丕丁上上丏() { }

	private void 世丒东万丄不万丅丐() { }

	private int 丘丏下丐丗上丒东丂(int 丅丆不丙丈丘七专丐) { }

	private void 丙不世丂丆东丁丐且(float 丌丑且丒不丅专丐丝, float 丒专七且三丝万下丘, float 三丐下业丏丕丅丟丅, float 丙业丑丞丁丐丈专丈, bool 丅下东丂丂且丆丌不, bool 丅丙丛丘一专丄丘丐, int 且丅业业与丕丏丟三) { }

	private void 业丙丟丕与丝丙丄丆(bool 丆丆丕丄七东丁丐丞 = false) { }

	private void 丛丅丐丒丙丆丆丙丕(float 丝丐丐丟丗不丒丟不, int 丕丙丄丟丈且万丈丛) { }

	private bool 丛丞丒丒丕且且丟丆() { }

	private void 丞丈丈业丘丛一且丂(SiegeCharacterPoint[] 丌专不丟丐丞不业万, int 丅丆不丙丈丘七专丐) { }

}
