//Type is in global namespace

internal class DuelController : VTableHolder, 丂丘东丈三丏专丈专
{
	internal enum 下丞丟下丅丒三丗丆 : int
	{
		None = 0,
		WaitForOpponent = 1,
		OpponentConnected = 2,
		ReadyToStart = 3,
		Playing = 4,
		WaitForPlayerBack = 5,
		RoomClosed = 6,
		End = 7,
		DisconnectInMatch = 8,
		ChangeArea = 9,
	}

	internal enum 丌丄丑丌丙万丝与丑 : int
	{
		None = 0,
		Closed = 1,
		MatchStarted = 2,
	}

	[CompilerGenerated]
	private sealed class 丝丈丄丝丙丙不丕七 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public DuelController <>4__this; //Field offset: 0x20
		public float relativeX; //Field offset: 0x28
		private Vector3 <current>5__2; //Field offset: 0x2C
		private Vector3 <target>5__3; //Field offset: 0x38
		private float <maxDistanceDelta>5__4; //Field offset: 0x44

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 丝丈丄丝丙丙不丕七(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private static Action<Int32> 丒丌丗专丐上丐丅丘; //Field offset: 0x0
	private const float 不丙一丌专丐与专上; //Field offset: 0x0
	internal const string 丘丈丅丄专万且丆一; //Field offset: 0x0
	internal static DuelController 三丄丌丛丏丅与丗丏; //Field offset: 0x8
	internal static float 丄丕业丆丐与丝丙丌; //Field offset: 0x10
	internal static float 丂丈专丕万丝丅不丝; //Field offset: 0x14
	internal static float 丌丕且万下丅东上不; //Field offset: 0x18
	internal static String[] 且丗丈与丐七上丄丂; //Field offset: 0x20
	[HideInInspector]
	public CharacterInterfaceV2 myCharacter; //Field offset: 0x30
	[HideInInspector]
	public CharacterInterfaceV2 enemyCharacter; //Field offset: 0x38
	public DuelPlayerInfo myPlayerInfo; //Field offset: 0x40
	public DuelPlayerInfo opponentPlayerInfo; //Field offset: 0x48
	public Transform myCharacterPoint; //Field offset: 0x50
	public Transform enemyCharacterPoint; //Field offset: 0x58
	private float 丛丛一丂丞世七与丄; //Field offset: 0x60
	private float 丟丂七且七丗丕丙三; //Field offset: 0x64
	private float 且丌丌丂丑业丌世且; //Field offset: 0x68
	private int 丈丞一丌丌丁丒丒丐; //Field offset: 0x6C
	private float 丘业丌东丄丐三丒丂; //Field offset: 0x70
	private PhotonView 丙一丝丑下丑丞丈与; //Field offset: 0x78
	[丟世世三下一七丆丄]
	public 下丞丟下丅丒三丗丆 gameStatus; //Field offset: 0x80
	[HideInInspector]
	public NetworkStartTable opponentNetworkTable; //Field offset: 0x88
	[HideInInspector]
	public int myRespawnPoints; //Field offset: 0x90
	private bool 专丑丒世与丗丆丈丕; //Field offset: 0x94
	private bool 业丝一上丑丁东丆丂; //Field offset: 0x95
	private bool 丛丄世丁下丏下丘不; //Field offset: 0x96
	[HideInInspector]
	public bool betsEnabled; //Field offset: 0x97
	[HideInInspector]
	public bool betsWrongVersion; //Field offset: 0x98
	private bool 世丂且与东丆丕且丟; //Field offset: 0x99
	private bool 丄丆不丅七一丌七丈; //Field offset: 0x9A
	private bool 丅与丟不丒且世丑丄; //Field offset: 0x9B
	private bool 世一且丁丕丅专东万; //Field offset: 0x9C
	private string 万丄不丈丂专丌丗丁; //Field offset: 0xA0
	private bool 丟专丙丏丝万东下丗; //Field offset: 0xA8
	private bool 世业丘上丅上且专下; //Field offset: 0xA9
	private bool 且丛上一丑丄丐丆丄; //Field offset: 0xAA
	private bool 丗业丕世丘丕东且丅; //Field offset: 0xAB
	private bool 丌一一专丙丐丆丟且; //Field offset: 0xAC
	private readonly 丐丆专丈且三丏丞业[] 且且与丑不丆丁业丂; //Field offset: 0xB0
	private int 丄丆丑丈下世业世丄; //Field offset: 0xB8
	private int 一丕丌丘丛丈且丏一; //Field offset: 0xBC
	private int 丅世且专丕丙一业丘; //Field offset: 0xC0
	internal int 丈丏世东丒丙丆丛丌; //Field offset: 0xC4
	private 丅丂丈丄丆丟专丟万 上丗三业下丙七上丗; //Field offset: 0xC8
	private 丘东丏不丟七丌一一 东世丐丂丝下下丛上; //Field offset: 0xD0
	private int 丐万丕与万丑专上丕; //Field offset: 0xD8
	private int 丟业丄七丌丈东三丐; //Field offset: 0xDC
	private float 丄丈丝丐丛上丕丌丝; //Field offset: 0xE0
	private bool 与丄丄东三丐丂不且; //Field offset: 0xE4
	private bool 下丞下下丆下丆专三; //Field offset: 0xE5
	private bool 丛丟一丘业丑与丐且; //Field offset: 0xE6
	private bool 丝与丅丁丄丑上东丐; //Field offset: 0xE7
	private int 丆丐且三一丅丆且丄; //Field offset: 0xE8

	internal static event Action<Int32> 丒丌丗专丐上丐丅丘
	{
		[CompilerGenerated]
		internal add { } //Length: 257
		[CompilerGenerated]
		internal remove { } //Length: 257
	}

	public bool 丄业丛一丁一丛丞丁
	{
		 get { } //Length: 98
	}

	[HideInInspector]
	public 丌丄丑丌丙万丝与丑 丅专且丘丕丘三三丁
	{
		 get { } //Length: 218
		 set { } //Length: 259
	}

	public bool 万丒丕不一丆七丟专
	{
		 get { } //Length: 235
	}

	internal int 上丄丐丘丆七上丘丕
	{
		internal get { } //Length: 14
		private set { } //Length: 72
	}

	public float 丏丟丂万丏丈专一丏
	{
		 get { } //Length: 14
	}

	public bool 丒丗丟丌丘丈丆丄世
	{
		 get { } //Length: 64
	}

	[HideInInspector]
	public string 且丏丏且丗丗丅下与
	{
		 get { } //Length: 360
		 set { } //Length: 229
	}

	public DuelUIController 丕丙三丒三丛丁专东
	{
		 get { } //Length: 151
	}

	public bool 丙丒丅丄丟东丄丗业
	{
		 get { } //Length: 141
	}

	internal bool 东丄丘丐下业下业丈
	{
		internal get { } //Length: 8
	}

	public float 丝丆丙丕丏丆世丒三
	{
		 get { } //Length: 6
	}

	private static DuelController() { }

	internal DuelController() { }

	public void AddOpponentToFriends() { }

	private void Awake() { }

	public void DuelPlayerDisconnected(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅, bool 与上一丐丘丘丂丞丒) { }

	public bool get_canPause() { }

	public DuelUIController get_duelUI() { }

	public bool get_isMaster() { }

	public float get_playingTime() { }

	public 丌丄丑丌丙万丝与丑 get_roomStatus() { }

	public bool get_showEnemyCharacter() { }

	public bool get_showMyCharacter() { }

	public float get_timeLeft() { }

	public string get_WinnerID() { }

	public 丑一丞丏丁万丁一丟 GetBetConfigByIndex(int 丄三东丂丘丅丅丄一) { }

	public 丐丆专丈且三丏丞业 GetCurrentBet() { }

	public 丑一丞丏丁万丁一丟 GetSelectedBetChest() { }

	public bool HaveBet() { }

	public void InitializePlayersInfo() { }

	public void MakeBet(int 东丕下七丘专丂七丈) { }

	public void MoveBetScrollToStart() { }

	private void OnDestroy() { }

	public void OnDisconnectedFromPhoton() { }

	public override bool OnEventFired(byte 丄三东丂丘丅丅丄一, Object[] 丗丐一丕丏丌丕且丐) { }

	public void OnPetEquipAction(string 上丟万丐丕丐上丁万, string 万丏七丂一丟不世丐) { }

	public void OnPhotonPlayerDisconnected(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅) { }

	public void OpenBet(int 东丕下七丘专丂七丈) { }

	public void OpponentConnected() { }

	public int PayBetReward(bool 丕七三专丏丛丙东丟) { }

	public void ResetBet() { }

	public void ReturnBet(bool 丑丒丕业丝下丂世专 = true) { }

	public void RevengeRequest() { }

	public void SendGameLeft() { }

	public void SendMyArmor() { }

	public void SendMyAvatar() { }

	public void SendMyBoots() { }

	public void SendMyCape() { }

	public void SendMyHat() { }

	public void SendMyMask() { }

	public void SendMyPet() { }

	public void SendMySkin() { }

	public void SendMyWeapon() { }

	public void SendMyWearInvisible() { }

	public void set_roomStatus(丌丄丑丌丙万丝与丑 丒丂丐丘丂三丅丐丕) { }

	public void set_WinnerID(string 丒丂丐丘丂三丅丐丕) { }

	public void SetMyArmor() { }

	public void SetMyAvatar() { }

	public void SetMyBoots() { }

	public void SetMyCape() { }

	public void SetMyHat() { }

	public void SetMyMask() { }

	public void SetMyPet() { }

	public void SetMySkin() { }

	public void SetMyWeapon() { }

	public void SetMyWearInvisible() { }

	public void SetShopEvents() { }

	private void Start() { }

	public void StartDuelMode() { }

	public void StartRevengeMatch() { }

	public void TryMakeBet() { }

	private void Update() { }

	public void UpdateCharactersInfo() { }

	private void 一丄下丕丗下丑丛丂(string 丅丐丝与一丌丛丑丒) { }

	private void 一与上丐万丘丛万不(CategoryNames 丌丌下一丒不丒丌业) { }

	private void 丁七一不与丙丟世专(string 丑上丝丗丘业丂丐丞) { }

	internal bool 丁丅丛丄丆丐丘丗丐() { }

	[IteratorStateMachine(typeof(丝丈丄丝丙丙不丕七))]
	private IEnumerator 丁且丒不丕丅丟丏丁(float 丘丐丆丌丁一且丗丝) { }

	internal void 丁丛七丂丟业丙丛丞(string 且东丗且丏与丈丂丅) { }

	internal void 丂丒丆丕三丈丆丆一(float 且丛下丈丕丐丙丞丆, int 万丄七丆丐下不且丟) { }

	private void 七三不丗丛万丛专三(float 且丞丅业下下世丛丆) { }

	internal int 七不丌上七世丌丐丈() { }

	private void 丄丄丐丅丗丌三且一(bool 上业丅与世万一丗丗 = false) { }

	internal void 丄丕世丕丘丆丗丞上() { }

	private void 丅万丗上丞三七丁不(万不丝丐丝丘丈且丌 且丈丂下万专丆丅丅) { }

	internal void 丅下且丒丏丂下丅丝(float 且丛下丈丕丐丙丞丆) { }

	private void 丅丙丐业三丙丂东一() { }

	private void 丅丝丁丘三下世丒一(string 丅丐丝与一丌丛丑丒) { }

	internal int 丆不丆丙丑丘丑丙丄(bool 丕七三专丏丛丙东丟) { }

	private void 丆且下丙丙三丑专世() { }

	private NetworkStartTable 万一丞业一一世丆丒() { }

	internal 丞丟东丕丞下一丛丘 万三丞与且丅丂丛七() { }

	internal void 万丗业丒丟丅丞业下(Byte[] 丗丙与丟丑丙丈丏下) { }

	internal void 丈与丛丗丛丁不丅专(string 丅丐丝与一丌丛丑丒) { }

	private void 三丙七业上七丝专丅(丘东丏不丟七丌一一 专万丐丐丂丗万与下, int 丘万丗丙丆丟丒丂万, Action 丑丄专与丕丑一三丄) { }

	private void 三丞丑丌丘丂丏丄丙() { }

	private void 上万丞丞丙丘业丈丐(int 且专丆丑与丂丟不与) { }

	internal void 下丂与不且丟与丐丄(string 丁专世上与世丘丟丅) { }

	private void 下丄丝下丕丗丂下丕() { }

	private void 下丟不丆丗不一世丛() { }

	private void 丌丛下东丄七丝丝丒() { }

	internal void 不丛与丞丁丛丕丝业(string 三丞丂丆三业专丂丈, string 与丟三东不丂一丘丑, int 东专丝世世三丙丄丙) { }

	internal void 不丛与丞丁丛丕丝业(string 三丞丂丆三业专丂丈, string 与丟三东不丂一丘丑) { }

	private void 与丄丞七三丒丘上且() { }

	private CharacterInterfaceV2 与万专丟万三丏丑丆(Transform 丌丁丘丁与丞丅上三) { }

	private void 与不三东丄丝丝与丘(bool 不丟丙上丑丘丗上丟) { }

	private void 丏七下丅上丅世下万(string 丅丐丝与一丌丛丑丒) { }

	private void 丐丁东且丐丗丛丗下(string 三丝丈一东丒丄丆世) { }

	internal void 丐丂丆丌丌丒丆东业(float 且丛下丈丕丐丙丞丆, int 万丄七丆丐下不且丟) { }

	private void 丐丒丄不七丗丝东万(int 丑丌丕丂一丗丘丘专, int 专东上丕丒丘丛丞丕, int 丁丕丁丑丑与不丏丏, int 丘七丂且与丟丘丄业, int 东东丐丘丗下万丈丟, bool 丁与丟下丝一上业丛) { }

	private void 丐丙且丝七且丗丙专(CategoryNames 丌丌下一丒不丒丌业, string 丒丌丁东丄丝万一丝) { }

	internal void 丐东丒丒丄丄丙业丑(string 上世丏一丙上丄丒丅, bool 一与丘丌七不丁丌丗) { }

	[CompilerGenerated]
	internal static void 丑丂丄丞且专丁一丛(Action<Int32> 丒丂丐丘丂三丅丐丕) { }

	private void 丑万丑丟丆专上丕丏(int 七一丄业丘东丁丙丗, int 丌与丈丐丗业丗丑丝) { }

	[CompilerGenerated]
	private void 丑东丂不丗与业且丂(string 丅丐丝与一丌丛丑丒) { }

	private 丐丆专丈且三丏丞业 丒丐万不不丂世丄丅(int 丄三东丂丘丅丅丄一) { }

	private void 专丈丝丕业丑丏丟业(bool 丁与丟下丝一上业丛) { }

	private void 专丘上三下丆七丐丁() { }

	private void 专东下上丆不不且业() { }

	internal void 丗三丙丑丂丏专丙丞(bool 丒不丌丟丕丅丘专丆, bool 丞丘丅业一丙丑丌一, bool 丘不下丂三丄丈丞下, bool 下东丟下丕丙丞七丁) { }

	private void 且丟且万七丐丂丛丛(CategoryNames 丌丌下一丒不丒丌业, string 丒丌丁东丄丝万一丝, string 东丐丗丄丛七丅丅三) { }

	[CompilerGenerated]
	private void 世丈丑丌业业专七下() { }

	private void 丘丄丐上丂三七丛不() { }

	private void 丘三丈万丙与丑丈丕() { }

	private void 丘与丞下业与丕与万() { }

	private void 丘东丌丗万丏业丟丆(int 丒丂丐丘丂三丅丐丕) { }

	private void 丘东且丙丐丁丙丄丑(丌丄丑丌丙万丝与丑 丑下丘丂丒丗与丘上) { }

	private bool 丙万丐丙世丂丕丗丕(int 丘万丗丙丆丟丒丂万) { }

	private void 丙丒丏丐七丒东七丙() { }

	private void 丙丕丟专世一丙业丅(int 丄三东丂丘丅丅丄一) { }

	private void 丙世且丗丈不万三丆(int 东丕下七丘专丂七丈) { }

	internal void 业与丁下万丛业丙丗() { }

	internal void 业东丝与与世丙丘丑(string 丑丈东丌与世七丅丞, Byte[] 丗丙与丟丑丙丈丏下) { }

	internal void 业东丝与与世丙丘丑(string 丑丈东丌与世七丅丞) { }

	private void 丛且且丝丑且七丝上(float 且丞丅业下下世丛丆) { }

	private void 东专与一与丕与丑丛(int 丄三东丂丘丅丅丄一) { }

	private void 东丝七且丕丅世丘不() { }

	private void 东丞业丄丛丄一丗丁() { }

	internal bool 丝丕且丅丏丑世一世() { }

	[CompilerGenerated]
	internal static void 丟一东丁世且专业且(Action<Int32> 丒丂丐丘丂三丅丐丕) { }

	internal void 丟丂上丄丙业专丟丈(string 丗丘丐丆丛丟三丑丟) { }

	private void 丟七业东世丟丈上丌() { }

	internal void 丟丙丗丙世丝不丂丙(string 丄丅万丝三丆世下丑) { }

	private void 丟丙丞丌丌丈世丒丙() { }

}
