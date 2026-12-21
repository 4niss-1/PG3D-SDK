namespace Rilisoft;

public class ClansLobbyGui : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GameObject, Boolean> <>9__115_0; //Field offset: 0x8
		public static Action <>9__117_0; //Field offset: 0x10
		public static Func<万且丆一丆专上且丆, Int32> <>9__148_1; //Field offset: 0x18
		public static Func<万且丆一丆专上且丆, Int32> <>9__148_2; //Field offset: 0x20
		public static Func<万且丆一丆专上且丆, Int32> <>9__148_3; //Field offset: 0x28
		public static Func<万且丆一丆专上且丆, Int32> <>9__148_4; //Field offset: 0x30
		public static Func<万且丆一丆专上且丆, Boolean> <>9__148_0; //Field offset: 0x38
		public static Func<String, Boolean> <>9__157_0; //Field offset: 0x40

		private static <>c() { }

		public <>c() { }

		internal bool 丐一丑丏业上丝不丞(GameObject desc) { }

		internal int 丐丛丗丛三丂上业与(万且丆一丆专上且丆 x) { }

		internal int 丐丞不丗与丝丒丐丂(万且丆一丆专上且丆 x) { }

		internal int 丑丑丞丐丘丞上丛丙(万且丆一丆专上且丆 x) { }

		internal bool 丒丑与丞与七丈丒世(万且丆一丆专上且丆 x) { }

		internal bool 业与上丛丘丂三且丁(string x) { }

		internal int 东下丝丂下丙丝丆下(万且丆一丆专上且丆 x) { }

		internal void 丞下丟丒业且东丁丞() { }

	}

	[CompilerGenerated]
	private sealed class 下丞丁三一与丁丟专
	{
		public Action backHandler; //Field offset: 0x10
		public ClansLobbyGui <>4__this; //Field offset: 0x18

		public 下丞丁三一与丁丟专() { }

		internal void 下与与专丈丏上丄丛() { }

	}

	[CompilerGenerated]
	private sealed class 丑丗丟万七丛一丕丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ClansLobbyGui <>4__this; //Field offset: 0x20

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
		public 丑丗丟万七丛一丕丏(int <>1__state) { }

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

	public enum 丒专丈东丝世丐三丌 : int
	{
		None = -1,
		WarScores = 0,
		Details = 1,
		Gems = 2,
		RankExperience = 3,
	}

	[CompilerGenerated]
	private sealed class 丒业丈且东丄丙丘业
	{
		public 丟丅下世丗丏丛丅与 clan; //Field offset: 0x10

		public 丒业丈且东丄丙丘业() { }

		internal void 丗万丒专专且丂世上(UITexture x) { }

	}

	[CompilerGenerated]
	private sealed class 丕丕上丙丗下丐丆丑 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18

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
		public 丕丕上丙丗下丐丆丑(int <>1__state) { }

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

	internal const 丒专丈东丝世丐三丌 世专丙与专丏且丄丘; //Field offset: 0x0
	internal static DateTime 丞丈东不丞一一不丗; //Field offset: 0x0
	internal static bool 丒丈万丕不与且丛丛; //Field offset: 0x8
	[CompilerGenerated]
	private static ClansLobbyGui <不丘世丆丞与世上七>k__BackingField; //Field offset: 0x10
	private IDisposable 业丆丘上丛专一丛丅; //Field offset: 0x50
	[SerializeField]
	private GameObject _smilesBanner; //Field offset: 0x58
	[SerializeField]
	private GameObject _bankHolder; //Field offset: 0x60
	[SerializeField]
	private Transform[] _bottomButtons; //Field offset: 0x68
	private 丈一七七丂三丐东丆<MonoBehaviour> 与丛下一丛七世丙一; //Field offset: 0x70
	private bool 一东世丑下丈丑丐丁; //Field offset: 0x78
	private bool 丑下七丅上丝丙丁东; //Field offset: 0x79
	private bool 万一丏上丟丒丑三丑; //Field offset: 0x7A
	private 丒专丈东丝世丐三丌 丅丅丏丐专丕世丗丗; //Field offset: 0x7C
	[SerializeField]
	private GameObject _mainView; //Field offset: 0x80
	[SerializeField]
	private GameObject _newItemsNotifier; //Field offset: 0x88
	[SerializeField]
	private GameObject _serverAwaiter; //Field offset: 0x90
	[SerializeField]
	private Transform[] _separatorsButtons; //Field offset: 0x98
	[SerializeField]
	private GameObject siegeParty; //Field offset: 0xA0
	[SerializeField]
	private UITexture divisionTexture; //Field offset: 0xA8
	[SerializeField]
	private GameObject fewWarScoresContainer; //Field offset: 0xB0
	[SerializeField]
	private GameObject promotingContainer; //Field offset: 0xB8
	[SerializeField]
	private UITexture[] clanLogos; //Field offset: 0xC0
	[Header("Buttons")]
	[SerializeField]
	private UIButton btnEdit; //Field offset: 0xC8
	[SerializeField]
	private UIButton btnFort; //Field offset: 0xD0
	[SerializeField]
	private UIButton btnMyClan; //Field offset: 0xD8
	[SerializeField]
	private UIButton btnChat; //Field offset: 0xE0
	[SerializeField]
	private GameObject btnRequetsGO; //Field offset: 0xE8
	[Space(10)]
	private ConnectionControl 三丞丙丏万丛丕丐万; //Field offset: 0xF0
	private GameObject 丟丑丈世七丒丙丆与; //Field offset: 0xF8
	private DialogWindowController 丈万东七丈三丙丄万; //Field offset: 0x100
	private DialogWindowController 且丌不一一丝三丐业; //Field offset: 0x108
	[SerializeField]
	private UILabel labelOnline; //Field offset: 0x110
	[SerializeField]
	private UILabel timeLeftLabel; //Field offset: 0x118
	[SerializeField]
	private UILabel clanCapacityLabel; //Field offset: 0x120
	[SerializeField]
	private UILabel leaderMessageLabel; //Field offset: 0x128
	[SerializeField]
	private UILabel[] clanNameLabel; //Field offset: 0x130
	public AudioClip craftButtonSound; //Field offset: 0x138
	public AudioClip findButtonSound; //Field offset: 0x140
	public AudioClip leadersButtonSound; //Field offset: 0x148
	public AudioClip siegeButtonSound; //Field offset: 0x150
	public AudioClip storageButtonSound; //Field offset: 0x158
	[SerializeField]
	private UIButton medalButton; //Field offset: 0x160
	[SerializeField]
	private UIButton[] logoButtons; //Field offset: 0x168
	[SerializeField]
	private TimerUI timerUntilWarEnd; //Field offset: 0x170
	[SerializeField]
	private UIInput leaderMessageInput; //Field offset: 0x178
	[Header("Members scroll block")]
	[SerializeField]
	private ClansLobbyMemberView lobbyMemberViewPrefab; //Field offset: 0x180
	[SerializeField]
	private GameObject _membersGrid; //Field offset: 0x188
	[SerializeField]
	private GameObject _membersScroll; //Field offset: 0x190
	[SerializeField]
	private ClanMembersHeaderView _headerView; //Field offset: 0x198
	[Header("ClanWar")]
	[SerializeField]
	private GameObject _clanWarPendingContainer; //Field offset: 0x1A0
	[SerializeField]
	private GameObject _clanWarOffContainer; //Field offset: 0x1A8
	[SerializeField]
	private GameObject _clanWarContainer; //Field offset: 0x1B0
	[SerializeField]
	private GameObject _clanWarRegCloseButton; //Field offset: 0x1B8
	[SerializeField]
	private GameObject _clanWarNewVersionWorkInProgressButton; //Field offset: 0x1C0
	[SerializeField]
	private GameObject _clanWarNewVersionAvailablePleaseUpdateButton; //Field offset: 0x1C8
	[SerializeField]
	private TimerUI _clanWarRegCloseButtonTimer; //Field offset: 0x1D0
	[SerializeField]
	private GameObject _clanWarRegButton; //Field offset: 0x1D8
	[SerializeField]
	private TimerUI _clanWarRegButtonTimer; //Field offset: 0x1E0
	[SerializeField]
	private GameObject _clanWarRegisteredButton; //Field offset: 0x1E8
	[SerializeField]
	private TimerUI _clanWarRegisteredButtonTimer; //Field offset: 0x1F0
	[SerializeField]
	private GameObject _clanWarWaitingOpponents; //Field offset: 0x1F8
	[SerializeField]
	private GameObject _clanWarEndedByTime; //Field offset: 0x200
	[SerializeField]
	private GameObject _clanWarOpenButton; //Field offset: 0x208
	[SerializeField]
	private GameObject _noClanWar; //Field offset: 0x210
	[SerializeField]
	private GameObject _clanWarDevToggleRegSettings; //Field offset: 0x218
	[SerializeField]
	private GameObject _clanWarDevMarkRegSettings; //Field offset: 0x220
	[SerializeField]
	private GameObject _devPanelSettings; //Field offset: 0x228
	[SerializeField]
	private UILabel _clanWarRegLabel; //Field offset: 0x230
	[SerializeField]
	private ClanWarWindowRegDone _clanWarWindowRegDone; //Field offset: 0x238
	[SerializeField]
	private ClanWarRegistration _buyClanWarReg; //Field offset: 0x240
	[SerializeField]
	private ClanWarWindowRegError _smallClanForClanWarReg; //Field offset: 0x248
	[SerializeField]
	private ClanWarWindowRegError _clanWarWindowRegError; //Field offset: 0x250
	[SerializeField]
	private ClanWarV2StartView _clanWarV2StartView; //Field offset: 0x258
	[SerializeField]
	private GameObject craftBtnNotifContainer; //Field offset: 0x260
	[SerializeField]
	private UILabel craftBtnNotifLabel; //Field offset: 0x268
	[SerializeField]
	private GameObject craftFortBtnNotifContainer; //Field offset: 0x270
	[SerializeField]
	private UILabel craftFortBtnNotifLabel; //Field offset: 0x278
	[SerializeField]
	private GameObject craftTankBtnNotifContainer; //Field offset: 0x280
	[SerializeField]
	private UILabel craftTankBtnNotifLabel; //Field offset: 0x288
	[SerializeField]
	private GameObject _newClanСraftWeaponAndGadgetContainer; //Field offset: 0x290
	[SerializeField]
	private UILabel _newClanСraftWeaponAndGadgetCountLabel; //Field offset: 0x298
	[SerializeField]
	private ClanAnnouncementBanner _clanAnnouncementBanner; //Field offset: 0x2A0
	[SerializeField]
	internal GoblinAutoCollectorUi GoblinAutoCollectorUi; //Field offset: 0x2A8
	private GameObject 不与丕东丂丝不下三; //Field offset: 0x2B0
	private GameObject 丟丅不上丘丈三丝业; //Field offset: 0x2B8
	private GameObject 丑业不丛七丟东与丈; //Field offset: 0x2C0
	private GameObject 三丛丆丙丕东业丆丆; //Field offset: 0x2C8
	private GameObject 世丛万丞丒丄上丟丕; //Field offset: 0x2D0
	private GameObject 丒且丂上世丆一下丌; //Field offset: 0x2D8
	private Coroutine 丘丅丆丙丐七丞上世; //Field offset: 0x2E0
	private Coroutine 万丐世万丏丞下丑丐; //Field offset: 0x2E8
	public GameObject selectBuilderUI; //Field offset: 0x2F0
	public Transform clanWarInfoHolder; //Field offset: 0x2F8

	public static bool 丆丆不且三丟且丌丐
	{
		 get { } //Length: 3
	}

	public bool 下三丘丟丑业丗上丕
	{
		 get { } //Length: 30
	}

	internal static bool 下丏丝丑七一丑丈东
	{
		internal get { } //Length: 248
	}

	internal static ClansLobbyGui 下专专丆丞下东丂万
	{
		[CompilerGenerated]
		internal get { } //Length: 55
		[CompilerGenerated]
		private set { } //Length: 86
	}

	internal static bool 丏七且丒业丁丄三丈
	{
		internal get { } //Length: 204
	}

	internal static bool 丐丞丌丁丛丞丕东丙
	{
		internal get { } //Length: 207
	}

	private ClansLobbyGui() { }

	private void Awake() { }

	public void BackFromSquad() { }

	public void CreateClanSquad(世业与且不丂丌丝丈 一丗丛丏丘三东丝丟) { }

	public void CreateClanSquadReturn() { }

	public static bool get_OpenChestProcessing() { }

	public bool get_showConnectLoading() { }

	public void HandleOnChestClicked() { }

	public void HandleOnClanWarClicked(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	public void HandleOnClanWarTestModeClicked(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	public void HandleOnEditClicked(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	public void HandleOnFortClicked(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	public void HandleOnMyClanClicked(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	public void HandleOnSiegeClicked(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public bool OpenClanWar() { }

	public void ShowLeaders() { }

	private void Start() { }

	public void U_AddClanRank() { }

	public void U_AddClick() { }

	public void U_BackRequest() { }

	public void U_ClanWarRegisteredButton() { }

	public void U_CloseBuilders() { }

	public void U_FindClick() { }

	public void U_HandleArmory() { }

	public void U_HandleClanStore() { }

	public void U_HandleRewardInfo() { }

	public void U_HideDevPanel() { }

	public void U_OpenBuilders() { }

	public void U_OpenClanWars() { }

	public void U_OpenFortBuilder() { }

	public void U_OpenTankBuilder() { }

	public void U_RegistrationInClanWar() { }

	public void U_ResetClanRank() { }

	public void U_SelectNextMembersHeader() { }

	public void U_SelectPreviousMembersHeader() { }

	public void U_SendLeaderMessageToServer(UIInput 丕丑专丄丑丈不一丗) { }

	public void U_ShowClanWarInfo() { }

	public void U_ShowDevPanel() { }

	public void U_ToggleClanWarRegSettings() { }

	public void U_WarNewVersionAvailable() { }

	public void U_WarregClose() { }

	public void U_WarWorkInProgress() { }

	private void Update() { }

	public void UpdateMembersScroll() { }

	private void 一丆丐丌东三七东丞() { }

	[IteratorStateMachine(typeof(丕丕上丙丗下丐丆丑))]
	private IEnumerator 一丈上丆不丘世丙专() { }

	internal static void 一丕丞丒丄丘丗上下() { }

	internal static bool 丁且丆丆丄一丕丐东() { }

	[CompilerGenerated]
	private MonoBehaviour 丂万丝丄丒丛业丆不() { }

	private void 丂丘不且丄丌丌且丟(ClansLobbyMemberView 丂丛且丒且丈上不东) { }

	private void 丂东丙七丘丗丅一丞() { }

	private void 丂丞且丘丏丙七丕丆(丟丅下世丗丏丛丅与 丄丂上丛丈万丁专不) { }

	private void 丂丞且丘丏丙七丕丆() { }

	[CompilerGenerated]
	private void 丄一东丌专丅丑丗丆() { }

	private void 丄丁一丒一丅业丝丒() { }

	private void 丄丗丙七丏丙三丟下() { }

	private void 丅丄丈丆业上上不上(string 丅丆丏丄七丂丑世七) { }

	private void 丅万丐丌丈业丒且与(GameObject 东丂东下丂与下丂与, int 与丄丂丐丐丁丞万丆, int 丘丏丙万东丆万下与) { }

	private void 丅丕丛丂丟丁一丞丞() { }

	internal void 丅丘丈丘世丕丗丂丌(丟丅下世丗丏丛丅与 上业丟丑不不丅丑丒) { }

	[CompilerGenerated]
	private void 丆世下丟与丗丅丐丄() { }

	private void 万万丛丂下丞专丑丗() { }

	private void 万不业七丁丆不东丒(丄业上丁不专不丗丐 丅丅丂丈丏一下丆下) { }

	private void 丈上丗业丁与丕丄万(丟丅下世丗丏丛丅与 丄丂上丛丈万丁专不) { }

	internal void 三丂三专东丏丕丝东() { }

	[CompilerGenerated]
	private void 上丂东丅一丆丝世不() { }

	private void 上丑丕丗七七丑丆业() { }

	[CompilerGenerated]
	private void 丌下丕与上不丄不丄() { }

	[IteratorStateMachine(typeof(丑丗丟万七丛一丕丏))]
	private IEnumerator 丌丛业七丁东丐丒丐() { }

	internal static bool 不丐丕丑丗丆丛丈丙() { }

	internal static void 与丄丝丘一丐专丂丟() { }

	[CompilerGenerated]
	private void 与丏丙丁世丏丑与与(UIButton 且三业与丅一丐丒丝) { }

	[CompilerGenerated]
	private static void 丏丂丟丑丈专七丟下(ClansLobbyGui 丒丂丐丘丂三丅丐丕) { }

	private void 丏丟业丗东下东丛上() { }

	private void 丐丛丑且丗丟丏丑丆(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 丐丛且丆丘丒上丏且() { }

	private void 丑丗不丂丁丐丗世丆() { }

	private void 丒且上丑丁一丑业丅() { }

	internal void 专丁一上丆三丟业一() { }

	[CompilerGenerated]
	internal static ClansLobbyGui 专丅丈丅丗七一丕丛() { }

	internal static bool 丗丌丅一下丛丑一世() { }

	private void 且丈丑丟丛丛三丞丈(丄丑七丁业丕丘专丙 丗丐一丕丏丌丕且丐) { }

	private void 丕下七下丛上万下丙() { }

	private void 世丙丌丅上丕业三丈(Dictionary<String, Object> 专丂业七三万东三且, Dictionary<Object, Object> 丝不丟丘丌丌业丏丆, List<Byte[]> 下丟业丕丞万丒三丂) { }

	[CompilerGenerated]
	private void 丘丈丂丈七下一丟与() { }

	internal void 丙专丅丟丟丑世丗世() { }

	private void 丙丝丞世东专丈丁丗() { }

	internal void 业与丙万丝上东世丌() { }

	internal static void 业丕东万业丌丟上万() { }

	private void 丛丄丏不丘丘业丛丁() { }

	internal void 丝三一丙丕丌丛丞丟(丒专丈东丝世丐三丌 丟丆丆丐丝丙万丑且) { }

	private void 丝丝丕专丄丅丑丞专(int 丙丗丑丄专下下丑东) { }

	private void 丞不七丄丒丄下丄丅() { }

	private void 丞世丞丏丂三丌下丝() { }

	[CompilerGenerated]
	private void 丟丘丟下丗三不东一() { }

}
