//Type is in global namespace

internal class DuelController : VTableHolder, 业丐丌专七丞丙丘丌
{
	public enum 上一丐七与丛丐丑丏
	{
		None = 0,
		Closed = 1,
		MatchStarted = 2,
	}

	[CompilerGenerated]
	private sealed class 不世七丌不丟丟不丂 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public DuelController <>4__this; //Field offset: 0x20
		public float relativeX; //Field offset: 0x28
		private Vector3 <current>5__2; //Field offset: 0x2C
		private Vector3 <target>5__3; //Field offset: 0x38
		private float <maxDistanceDelta>5__4; //Field offset: 0x44

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 5
		}

		[DebuggerHidden]
		public 不世七丌不丟丟不丂(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	public enum 丑三一丁丏七丙万丗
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

	[CompilerGenerated]
	private static Action<int> 丑丛丒丘七业上七丁; //Field offset: 0x0
	private const float 丒东丐丒丘丕丙丆专; //Field offset: 0x0
	internal const string 丞业丙业丘丐丟专一; //Field offset: 0x0
	internal static DuelController 丆丐丗丘与丒丟丛万; //Field offset: 0x8
	internal static float 丁丆丛丕七丛上丐且; //Field offset: 0x10
	internal static float 且且丟不丝丞万且丟; //Field offset: 0x14
	internal static float 丞丟与且丕丒丑下丙; //Field offset: 0x18
	internal static string[] 丛丈专下丌与丄丗丘; //Field offset: 0x20
	[HideInInspector]
	public CharacterInterfaceV2 myCharacter; //Field offset: 0x30
	[HideInInspector]
	public CharacterInterfaceV2 enemyCharacter; //Field offset: 0x38
	public DuelPlayerInfo myPlayerInfo; //Field offset: 0x40
	public DuelPlayerInfo opponentPlayerInfo; //Field offset: 0x48
	public Transform myCharacterPoint; //Field offset: 0x50
	public Transform enemyCharacterPoint; //Field offset: 0x58
	private float 下丏世丕万丁丗丑不; //Field offset: 0x60
	private float 三丛三丙丒丟丝业丝; //Field offset: 0x64
	private float 万丗丑丗三丄丂丗与; //Field offset: 0x68
	private int 不七丑丄丅上丑东丗; //Field offset: 0x6C
	private float 丁丘丄不丑丞丐三万; //Field offset: 0x70
	private PhotonView 丘丐丑丕丈丞丙且丆; //Field offset: 0x78
	[三且丅丄专丈且丂丂]
	public 丑三一丁丏七丙万丗 gameStatus; //Field offset: 0x80
	[HideInInspector]
	public NetworkStartTable opponentNetworkTable; //Field offset: 0x88
	[HideInInspector]
	public int myRespawnPoints; //Field offset: 0x90
	private bool 丕且丌与丞一丟丘丂; //Field offset: 0x94
	private bool 专丐且东丐丝丄丟且; //Field offset: 0x95
	private bool 且丕丘三丆七丈业丈; //Field offset: 0x96
	[HideInInspector]
	public bool betsEnabled; //Field offset: 0x97
	[HideInInspector]
	public bool betsWrongVersion; //Field offset: 0x98
	private bool 三东世丒丘上与三下; //Field offset: 0x99
	private bool 丒下丒丄专丞三专且; //Field offset: 0x9A
	private bool 专上业丅丒专丒不万; //Field offset: 0x9B
	private bool 业三丌丑与丘下丈东; //Field offset: 0x9C
	private string 丞丞不丏丈丞丈三丏; //Field offset: 0xA0
	private bool 丄丛丗上丗丁丒丝七; //Field offset: 0xA8
	private bool 丂丄丟七上丈丝下丅; //Field offset: 0xA9
	private bool 丞不与丐一不三丆丟; //Field offset: 0xAA
	private bool 丝丈下万世上七丈丐; //Field offset: 0xAB
	private bool 丏丐万丂丐丞丁丙七; //Field offset: 0xAC
	private readonly 丗下业丒且丆三丏业[] 业丑丆业三丞丝且万; //Field offset: 0xB0
	private int 七丛丐丙一东丙丌一; //Field offset: 0xB8
	private int 丄专专丘不丒丂丝丛; //Field offset: 0xBC
	private int 丅丟三与丞丄丏且丄; //Field offset: 0xC0
	internal int 上丕一不与丌丙丝丘; //Field offset: 0xC4
	private 丝且世丝丐业丏丂丟 丁丘丘丏万丟业东丁; //Field offset: 0xC8
	private 丕万丑丗丏丟万东丟 丁与丗丛丅且丏丆丂; //Field offset: 0xD0
	private int 七丈丏丁丝丐丟下丏; //Field offset: 0xD8
	private int 丝丅业丈万万丂一业; //Field offset: 0xDC
	private float 丁且丑丛丏丝下万丂; //Field offset: 0xE0
	private bool 丌丅且与业上且世丕; //Field offset: 0xE4
	private bool 丘丑丙下业丞与丌丝; //Field offset: 0xE5
	private bool 丑丈业且丞七丞丗丄; //Field offset: 0xE6
	private bool 不丆专业且丆丟丕三; //Field offset: 0xE7
	private int 丂丟丄三丂与七丙丄; //Field offset: 0xE8

	internal static event Action<int> 丑丛丒丘七业上七丁
	{
		[CompilerGenerated]
		 add { } //Length: 257
		[CompilerGenerated]
		 remove { } //Length: 257
	}

	internal int 一专丂三与七丈上丙
	{
		 get { } //Length: 14
		private set { } //Length: 72
	}

	[HideInInspector]
	public string 一世丛上业丏丕丟业
	{
		 get { } //Length: 360
		 set { } //Length: 229
	}

	public DuelUIController 丂丁三世丏与东专丑
	{
		 get { } //Length: 151
	}

	public float 丅世丒丆丐丛丄丝东
	{
		 get { } //Length: 14
	}

	public bool 万三不丁丆丘丆丑专
	{
		 get { } //Length: 64
	}

	internal bool 丈丄万世丏世丂业丝
	{
		 get { } //Length: 8
	}

	public bool 不七丈一丛丄丌东丟
	{
		 get { } //Length: 141
	}

	public bool 专丄一世丁丑丏丄万
	{
		 get { } //Length: 235
	}

	[HideInInspector]
	public 上一丐七与丛丐丑丏 丙丟丆丒东丁东丟一
	{
		 get { } //Length: 218
		 set { } //Length: 259
	}

	public float 丝丄丑东专丆丂上丄
	{
		 get { } //Length: 6
	}

	public bool 丟一万三东丑丆丄丏
	{
		 get { } //Length: 98
	}

	private static DuelController() { }

	internal DuelController() { }

	public void AddOpponentToFriends() { }

	private void Awake() { }

	public void DuelPlayerDisconnected(东丌不丁万万万丒七 丘丂三丕与丛东一业, bool 万丁丄上专丛丆丅丌) { }

	public bool get_canPause() { }

	public DuelUIController get_duelUI() { }

	public bool get_isMaster() { }

	public float get_playingTime() { }

	public 上一丐七与丛丐丑丏 get_roomStatus() { }

	public bool get_showEnemyCharacter() { }

	public bool get_showMyCharacter() { }

	public float get_timeLeft() { }

	public string get_WinnerID() { }

	public 丑七丙不丈丑丈丂丑 GetBetConfigByIndex(int 丒丐丑万丝丗七丕丑) { }

	public 丗下业丒且丆三丏业 GetCurrentBet() { }

	public 丑七丙不丈丑丈丂丑 GetSelectedBetChest() { }

	public bool HaveBet() { }

	public void InitializePlayersInfo() { }

	public void MakeBet(int 丟上三丏东不丅丕丈) { }

	public void MoveBetScrollToStart() { }

	private void OnDestroy() { }

	public void OnDisconnectedFromPhoton() { }

	public bool OnEventFired(byte 丒丐丑万丝丗七丕丑, object[] 不丈丘丙丐丆丅一丆) { }

	public void OnPetEquipAction(string 七丝丁丒一七一丁丅, string 丗下不七七丝丅丐丑) { }

	public void OnPhotonPlayerDisconnected(东丌不丁万万万丒七 丘丂三丕与丛东一业) { }

	public void OpenBet(int 丟上三丏东不丅丕丈) { }

	public void OpponentConnected() { }

	public int PayBetReward(bool 丆丌万丁丝丟丟丛上) { }

	public void ResetBet() { }

	public void ReturnBet(bool 上丌丗东丗丅丞丁丟 = true) { }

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

	public void set_roomStatus(上一丐七与丛丐丑丏 丁丗世下七丒丑丏丒) { }

	public void set_WinnerID(string 丁丗世下七丒丑丏丒) { }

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

	private void 一一下不三丑丙丛丟(string 不丟丏丑丆丄丝丛丑) { }

	private void 一丐丞万丟东丅丕丈(string 不丟丏丑丆丄丝丛丑) { }

	internal bool 一专业丛丁上与丘东() { }

	internal void 一丕丛丙丈丁下丕丁(string 丞丄业丝丝丞丛丂丘) { }

	private void 一丕丟业一丐丈业丟(int 丁丗世下七丒丑丏丒) { }

	private void 一丙丅东七下世专丞(CategoryNames 万下专三丟丗与丒丗, string 丛丐丗丁丑上七三丝, string 丁三上不丑丂业丂丐) { }

	internal void 丁丞万丒东丅东一世(float 下丈一一且丕丕丆丗, int 丈丄业七丞丁丙丌一) { }

	private 丗下业丒且丆三丏业 丁丟上业七一丅且万(int 丒丐丑万丝丗七丕丑) { }

	internal void 丁丟丝下上专丄丞丘(string 且丁且丐与上一且七) { }

	internal void 丂丈丐丑世丒丕丁七(string 丅世丘丑业世东三丕) { }

	private void 七一丁且万丐东丞业(int 丒丐丑万丝丗七丕丑) { }

	private void 七丄世丏业丛下七业(string 不丟丏丑丆丄丝丛丑) { }

	private void 七丆下丗万丆业专丝(float 且三丘下世业专丞丕) { }

	private void 丅丅丛不丟且丆下丗(int 丛丈七丁世丌世世不, int 丌丐丕丐丅丗上丛世, int 与万丝丑业不丆不下, int 丁东且丅丙丑丈丌业, int 一世丈下上丐丅万丙, bool 不丗七丅世丌上丐丙) { }

	internal int 丅上丕世万丅七丕世() { }

	private void 丆丌丙丗且丛丙不丘(float 且三丘下世业专丞丕) { }

	private void 万丄丁丐丒且一与丟() { }

	internal void 丈下丟且丑丙丅丈不(string 丁三丞丂丞与丝丞丝, string 丞上丈三丛与丝丘丒) { }

	internal void 丈下丟且丑丙丅丈不(string 丁三丞丂丞与丝丞丝, string 丞上丈三丛与丝丘丒, int 东上丗业专东丛丟丏) { }

	private void 丈且丝丂丛下丝丗丟() { }

	private void 丈丕丌不丒丐一上丞(int 丒丐丑万丝丗七丕丑) { }

	private void 三丆丂丞丆丛丈丝丗() { }

	internal void 三丆丒丁丙丛七丁丄() { }

	internal int 上丐丙丘一丏上丐丌(bool 丆丌万丁丝丟丟丛上) { }

	internal bool 上丟下丕一丟且丒丒() { }

	private void 下万专东丗丞丄丛且() { }

	private void 下下一世世下不专丗() { }

	private void 下丌丝且业丂三丐丗(int 丟上三丏东不丅丕丈) { }

	private void 下丟丘世东七上专丏(string 丏不万丌万丄丁世万) { }

	private void 丌东丆三丑丗与丕丒(东丌不丁万万万丒七 丘丂三丕与丛东一业) { }

	private void 不丕丐丅丑丄丂丕丗() { }

	private void 与万万业丕丁丕且丒() { }

	[CompilerGenerated]
	internal static void 丏丆业不丂丌丒三丘(Action<int> 丁丗世下七丒丑丏丒) { }

	private void 丏丏丂丅丟丏下下丝() { }

	private void 丏丒丛万丆七丈专上() { }

	private void 丐七丅丝不专丈丌丄(丕万丑丗丏丟万东丟 丝丑丒丙丞丒七不业, int 丟七且丞丛东丗三丘, Action 一丄丈世丄丘丌丌丄) { }

	private void 丐丄丞七业专与且丒(bool 上丒下丅专且丏丛上) { }

	private void 丐下一业东丑丅三丞() { }

	internal void 丐丘丛丟丘丂丁丙世(string 丛丘专丈丒东丐丝丒) { }

	internal void 丐东万丞丟丅三丁万(string 下丒丘丝七丗丗丛七) { }

	internal void 丐东万丞丟丅三丁万(string 下丒丘丝七丗丗丛七, byte[] 且一丝且万三丒丘不) { }

	internal void 丑丁丟丅东东丁丛丝(byte[] 且一丝且万三丒丘不) { }

	private void 丑下丘丗丗与丄丄丙() { }

	internal void 丒世丐且丐下七与丈(string 不丟丏丑丆丄丝丛丑) { }

	private void 专下丙丅丟下一上世(CategoryNames 万下专三丟丗与丒丗, string 丛丐丗丁丑上七三丝) { }

	private void 专丐丛丐丐丝丟丌丑() { }

	private void 专丗丂丝丏丗世世与(int 下上丞丐专三丁三丕) { }

	private void 丗上万不业丅丏七丞(CategoryNames 万下专三丟丗与丒丗) { }

	private void 丗下丆一七丌丛丆丐(上一丐七与丛丐丑丏 世丅专业丈丒丛丂业) { }

	internal void 丗东丕丄丑世万丒世(string 丈丈丑丝丕丙丄丞丙, bool 丛丆三丗丌丟一丗丏) { }

	private void 且丕丐专世丗业丌丑() { }

	private void 丕丒三七丛丑与丄丙(string 丝一丗丂万丂下七丂) { }

	private void 世丕七丑丗且丌丝世() { }

	[CompilerGenerated]
	private void 世丛丁丑丕东丒丐七(string 不丟丏丑丆丄丝丛丑) { }

	internal void 丘万丐专东丞丘丑且() { }

	private void 丙不世丂丆东丁丐且(int 专丙丙丑业丝丂丙丁, int 万丏丒丞世丈三丕丝) { }

	private void 丙丒与东丌丟丑丙丌() { }

	private bool 丙专丝与丒且世丏丁(int 丟七且丞丛东丗三丘) { }

	private void 丙丗丛专且业下丅七() { }

	[CompilerGenerated]
	private void 丙丞丐一世专丐丝丙() { }

	[IteratorStateMachine(typeof(不世七丌不丟丟不丂))]
	private IEnumerator 丛丏与一下专世丟下(float 丏丞丈丄丘东丛丞丈) { }

	internal void 丛丟七上丏东下丗丈(float 下丈一一且丕丕丆丗) { }

	private void 东丈专东丘丑丏东丌() { }

	internal void 东丏丙上七三丑且丅(float 下丈一一且丕丕丆丗, int 丈丄业七丞丁丙丌一) { }

	internal 丄丗且丘丞东三上丝 东丞业与七一上上丏() { }

	private void 丝丂丙丘丆丌丐万不(bool 丗丁上丅丘不专丐丁 = false) { }

	private NetworkStartTable 丝三下丟万专一上丁() { }

	private void 丝丒专世万世三东世(bool 不丗七丅世丌上丐丙) { }

	[CompilerGenerated]
	internal static void 丝丒丞丏丂丁世上丗(Action<int> 丁丗世下七丒丑丏丒) { }

	internal void 丟万上三丛丕一万不(bool 且丝与三丁丄丅丟丏, bool 上丆上丛万丄下丂丛, bool 丗丄下丂一不丌丌丝, bool 丟丁且一丙与丐一丅) { }

	private CharacterInterfaceV2 丟丏世丒上业丏丗与(Transform 一丘丕丂与丐丘丅丂) { }

}
