//Type is in global namespace

public class SquadPanelGUI : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__103_0; //Field offset: 0x8
		public static Func<String, Boolean> <>9__105_0; //Field offset: 0x10
		public static Comparison<Transform> <>9__188_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal int 丆丌丌世且三丅丗世(Transform x, Transform y) { }

		internal void 丈丟七丑丟一世东丝() { }

		internal bool 业丞丒且丏上与丗丆(string x) { }

	}

	[CompilerGenerated]
	private sealed class 丑上丟不七业下东业
	{
		public SquadPanelGUI <>4__this; //Field offset: 0x10
		public int i; //Field offset: 0x18
		public Func<三丙丐万丁丅且丌丄, Boolean> <>9__0; //Field offset: 0x20

		public 丑上丟不七业下东业() { }

		internal bool 与与丏业七下丂丌丕(三丙丐万丁丅且丌丄 x) { }

	}

	[CompilerGenerated]
	private sealed class 丕七丏且丕与丆不丝
	{
		public string mapName; //Field offset: 0x10

		public 丕七丏且丕与丆不丝() { }

		internal bool 东丗下丐上丟丄上丑(三丙丐万丁丅且丌丄 x) { }

	}

	[CompilerGenerated]
	private sealed class 丝万世丙下丞下世丈 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public SquadPanelGUI <>4__this; //Field offset: 0x20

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
		public 丝万世丙下丞下世丈(int <>1__state) { }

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

	internal static SquadPanelGUI 三丄丌丛丏丅与丗丏; //Field offset: 0x0
	public UIButton chatSendButton; //Field offset: 0x20
	public UITable chatTable; //Field offset: 0x28
	public UIScrollView chatScrollView; //Field offset: 0x30
	public PrivateMessageItem chatMessagePrefab; //Field offset: 0x38
	public GameObject stickersShopBanner; //Field offset: 0x40
	public MyUIInput chatInput; //Field offset: 0x48
	public ChatAnimator chatAnimator; //Field offset: 0x50
	public AudioClip playerJoinedSound; //Field offset: 0x58
	public AudioClip playerQuitSound; //Field offset: 0x60
	public ButtonHandler backBtn; //Field offset: 0x68
	public ButtonHandler invitePlayersBtn; //Field offset: 0x70
	public ButtonHandler goBtn; //Field offset: 0x78
	public ButtonHandler readyBtn; //Field offset: 0x80
	public ButtonHandler messageButtonOk; //Field offset: 0x88
	public ButtonHandler messageButtonCancel; //Field offset: 0x90
	public ButtonHandler buyTicketsBtn; //Field offset: 0x98
	public ButtonHandler blockButtonOk; //Field offset: 0xA0
	public ButtonHandler downloadBtn; //Field offset: 0xA8
	public GameObject selectStandart; //Field offset: 0xB0
	public GameObject selectMiniGames; //Field offset: 0xB8
	public GameObject viewMode; //Field offset: 0xC0
	public GameObject selectGameMode; //Field offset: 0xC8
	public GameObject selectFull; //Field offset: 0xD0
	public GameObject viewFull; //Field offset: 0xD8
	public GameObject selectClanWarTaskUnavailableView; //Field offset: 0xE0
	public GameObject selectClanWarTaskView; //Field offset: 0xE8
	public GameObject silverMineSiegeClanWarTaskView; //Field offset: 0xF0
	public GameObject silverMineRaidClanWarTaskView; //Field offset: 0xF8
	public GameObject selectClanWarEventSiegeView; //Field offset: 0x100
	public GameObject selectClanWarEventRaidView; //Field offset: 0x108
	public ModulesTableUI dungeonModulesPanel; //Field offset: 0x110
	public GameObject cwMineModules; //Field offset: 0x118
	public GameObject selectClanWarTestEventSiegeView; //Field offset: 0x120
	public GameObject selectClanWarTestEventRaidView; //Field offset: 0x128
	public UILabel[] headerLabels; //Field offset: 0x130
	public GameObject miniGamePrice; //Field offset: 0x138
	public GameObject doubleRewardObject; //Field offset: 0x140
	public UILabel miniGamePriceLabel; //Field offset: 0x148
	public UILabel viewGamemodeName; //Field offset: 0x150
	public UILabel viewGamemodeRules; //Field offset: 0x158
	public UILabel viewFullGamemodeName; //Field offset: 0x160
	public UILabel viewFullGamemodeRules; //Field offset: 0x168
	public UILabel viewMapName; //Field offset: 0x170
	public UILabel labelTimer; //Field offset: 0x178
	public UILabel selectGamemodeName; //Field offset: 0x180
	public UILabel selectMiniGamemodeName; //Field offset: 0x188
	public UILabel selectMiniGamemodeRules; //Field offset: 0x190
	public UITexture viewMapTexture; //Field offset: 0x198
	public AssetBundlesStateMonitorView viewMapBundlesStateMonitorView; //Field offset: 0x1A0
	[SerializeField]
	private ItemListSlides itemListSlides; //Field offset: 0x1A8
	public GameObject viewDescriptionContainer; //Field offset: 0x1B0
	public GameObject viewDungeonsContainer; //Field offset: 0x1B8
	public UILabel viewDungeonsModeName; //Field offset: 0x1C0
	public UILabel viewDungeonsDescription; //Field offset: 0x1C8
	public GameObject dungeonsEasyDif; //Field offset: 0x1D0
	public GameObject dungeonMediumDif; //Field offset: 0x1D8
	public GameObject dungeonsHardDif; //Field offset: 0x1E0
	public DungeonWindowUI dungeonsUI; //Field offset: 0x1E8
	public MapEventWindowUI viewMapEvent; //Field offset: 0x1F0
	public GameObject selectGameModeBlocker; //Field offset: 0x1F8
	public GameObject messagePanel; //Field offset: 0x200
	public GameObject clanWarBlockingPanel; //Field offset: 0x208
	public UILabel messageText; //Field offset: 0x210
	public UILabel labelNotEngougthTickets; //Field offset: 0x218
	public UILabel labelNotEngougthTicketsHost; //Field offset: 0x220
	public UILabel blockPanelText; //Field offset: 0x228
	public List<MapPreviewGUI> mapPreviewItems; //Field offset: 0x230
	public GameObject mapPreviewItem; //Field offset: 0x238
	public UIScrollView mapsScroll; //Field offset: 0x240
	public UIScrollView modesScroll; //Field offset: 0x248
	public GameObject mapsGrid; //Field offset: 0x250
	public GameObject modesWrap; //Field offset: 0x258
	public GameObject miniModesWrap; //Field offset: 0x260
	public UITable buttonsTable; //Field offset: 0x268
	public bool isActive; //Field offset: 0x270
	private bool 丆丈且七丒丟丑丂专; //Field offset: 0x271
	private bool 丐丒万丏丁丌万七七; //Field offset: 0x272
	private bool 与丈丞丟丒丁业丈丑; //Field offset: 0x273
	private bool 丞东丝专三上三丟丏; //Field offset: 0x274
	private bool 丗丅与业业丘业丁世; //Field offset: 0x275
	private bool 丆丄一丘东丝丗丆丗; //Field offset: 0x276
	public SquadPlayerPreview[] playerPreviews; //Field offset: 0x278
	private IDisposable 万丏丘业丝七与万丆; //Field offset: 0x280
	private IDisposable 丕万丅丞一业七丟不; //Field offset: 0x288
	private IDisposable 丏丘丄东丆不且丏丌; //Field offset: 0x290
	private Texture 丑丌丞丁业业丗丗丄; //Field offset: 0x298
	private AllScenesForMode 业丗且丕且丏丒丟上; //Field offset: 0x2A0
	[Header("Siege")]
	public SquadPlayerPreview siegeLeaderPreview; //Field offset: 0x2A8
	public SquadPlayerPreview playerPreviewItem; //Field offset: 0x2B0
	private List<SquadPlayerPreview> 丘丌下上丒一一丅且; //Field offset: 0x2B8
	public UIScrollView siegePreviewsScroll; //Field offset: 0x2C0
	public UIGrid siegePreviewsGrid; //Field offset: 0x2C8
	public GameObject startGameBlock; //Field offset: 0x2D0
	public UILabel startGameBlockLabel; //Field offset: 0x2D8
	public SquadDungeonPopup dungeonPopup; //Field offset: 0x2E0
	[SerializeField]
	private GameObject _buttonsContainer; //Field offset: 0x2E8
	[SerializeField]
	private GameObject _downloadContainer; //Field offset: 0x2F0
	private GameObject 下丈丁世丟丙丌丟丁; //Field offset: 0x2F8
	private Vector3 丕世丈丗丐丐上丟丛; //Field offset: 0x300
	private int 一丐丈丕三专丂丘上; //Field offset: 0x30C
	private 丗丑丆东丑世不丆丛 三专丝丟丂与业丑丂; //Field offset: 0x310
	private List<一且下丅丙丂一丒丕> 丆三上丛丄丞业丟丌; //Field offset: 0x318
	private List<SceneInfo> 世丌上丕丈业一丄丁; //Field offset: 0x320
	private Comparison<Transform> 丆丛丄不东丌丘丞上; //Field offset: 0x328
	private float 丙丏专丁且下丁业东; //Field offset: 0x330
	[HideInInspector]
	public bool updatePlayersGrid; //Field offset: 0x334

	public SquadPanelGUI() { }

	public void ActivatePanel(bool 丆丈且七丒丟丑丂专, bool 丐丒万丏丁丌万七七, 世业与且不丂丌丝丈 一丗丛丏丘三东丝丟) { }

	public void AddChatMessage(string 不专丆万丅丂丌三丏, string 丁业丞万丌丄丘丕上, string 世七丈下丗丄丂丗丄, bool 丑丘丏与丙丛丝丄丅) { }

	private void Awake() { }

	public void CenterOnMode(GameObject 丑丛丌丑丝丕上丛专) { }

	public void ClearChat() { }

	public void DeactivatePanel() { }

	public void HandleArmoryClicked() { }

	public void HandleChatInputChange() { }

	public void HandleDownloadBtn() { }

	public void HandleResumeFromArmory() { }

	public void HandleSendMesssage() { }

	public void HandleSmileButton() { }

	public void HandleStickersShopButton() { }

	public void HideMessagePanel() { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void ResetSelectedMapList() { }

	public void SendSmile(string 丅丘东丝丐且业丄丕) { }

	public void SetAvaliableSlots(int 万丏业丑业专丂丐丒) { }

	public void SetDungeonAvaliableByModules(bool 一业丐且三万东丈丌) { }

	public void SetDungeonAvaliableByProgress(bool 一业丐且三万东丈丌, int 丟丁丆丗丆丂丆与丐) { }

	public void SetEmptyGameMode() { }

	public void SetFullStatus(bool 东丒丌七丕丝世丛与) { }

	public void SetMiniGamesPriceActive(bool 丆丈且七丒丟丑丂专, int 业丕丙丟丄丛东专丞, bool 世丁丄丝下三丛丈丝) { }

	public void SetViewMiniGameGUI(bool 丆丈且七丒丟丑丂专) { }

	public void ShowMessagePanel(string 丁业丞万丌丄丘丕上, bool 丟丘专丘与丘专丈丏, bool 丘东丝上丝三与丄丌) { }

	private void Start() { }

	private void Update() { }

	public void UpdateSquadInfo(且且与丑万丄上丗丛 不东下丁丁七世世上, List<且且与丑万丄上丗丛> 业万丆与丒不丅丟丑) { }

	public void UpdateSquadTicketsInfo(List<且且与丑万丄上丗丛> 业万丆与丒不丅丟丑, int 丑下丗丑与万下丁丁) { }

	public void UpdateStartTimer(bool 丟丕丝丏丏丞一世七, float 丒丂丐丘丂三丅丐丕 = 0) { }

	internal void 丁丈丐万丆丝与丟丕(丅丐不丈丐下丒丝丈 东世丌东丈丟丝万东) { }

	internal void 丁丞世丗丗业丑世丏(丅丐不丈丐下丒丝丈 东世丌东丈丟丝万东) { }

	private static List<Int32> 丄丂七万丛丏三丘丟(string 丞丟丘丂丆上丂丏丏, 丅丐不丈丐下丒丝丈 七丌专且丌业与丒万) { }

	internal void 丄丞下业丗丑丕七丏(丟世不丆丐丐世丆且 丛下丌上丒丅丙丆丟) { }

	internal void 丅丒与且丐丒与丕丁(MapPreviewGUI 业上业一丝不丞万且) { }

	private void 丅丞丒丙丑丞且一万(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 丆丏丗丈三专丂上三() { }

	private Transform 丆丒一丆世专万丗三(丅丐不丈丐下丒丝丈 东世丌东丈丟丝万东) { }

	private void 丆丒丆万丅丂丁丄不() { }

	private void 丆丞三一丂丞与丁丒() { }

	internal void 万丗东三丞丅丝与丟(丅丐不丈丐下丒丝丈 东世丌东丈丟丝万东) { }

	private void 丈丞丈丝下丒丒丐丗(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	[IteratorStateMachine(typeof(丝万世丙下丞下世丈))]
	private IEnumerator 三丈丞丐专丙三丕三() { }

	private void 上丆不丌业业丑与丒() { }

	private void 上丛不丈丟丅丈东三(string 丞丟丘丂丆上丂丏丏) { }

	[CompilerGenerated]
	private List<Transform> 丌丅丐不且丙丞丕丝(Transform 东世丂丗丄丏丁不丝) { }

	private void 不与不丛丗与上丒丟(GameObject 丘丘下丝丟丒丑丒三) { }

	[CompilerGenerated]
	private void 不丛丟丗业丕不万三(Texture 丗丘丏丝丅丟与丐万) { }

	private void 不东丟丅丂上业与专(IEnumerable<Int32> 与丗丈丂丐丞业丁业) { }

	internal void 丏七与丈丙专丞下下(不专三下与丟专丗丌 丗三丞丑丐业与丄丐) { }

	private void 丏不丗业丐与丏丆丛(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 丏与丞丕上且七业业() { }

	private void 丐与丆丈丅丐七七丆() { }

	private void 丐世丈丏丛三丐丏丒(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 丐世丈丏丛三丐丏丒() { }

	internal void 丑三业业丏丄万世不(丅丐不丈丐下丒丝丈 东世丌东丈丟丝万东) { }

	private bool 丑丕丝丏不专丏世丈(丗丑丆东丑世不丆丛 三专丝丟丂与业丑丂) { }

	private void 丑业丅丕丒丘丆丌丛() { }

	internal void 丒丄丗且东丕丞丕与() { }

	private void 丒下丝丞丂丒丄丝不(丗丑丆东丑世不丆丛 丘丒东丅丟七下不丙) { }

	private void 专丝丐世丙丌下丛丁(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 丗七下丑丌丛丙一业() { }

	private void 丗与丟不丘丞丕专丒(MapPreviewGUI 丌丏下下丁一七专七) { }

	private void 丗丒与丘丕专与世下(MapPreviewGUI 丌丏下下丁一七专七, SceneInfo 丕丁丕丏丒丏下业丒, List<Int32> 丑丄丈丙丘丕丁世与, 一且下丅丙丂一丒丕 丅丁丒丐丌专丗与丞 = null, 与丅丌丒东丆丂丏丂 丝丘丑丒且丗世世东 = 0) { }

	internal void 丗丕丒丞上下丂三丝(丅丐不丈丐下丒丝丈 东世丌东丈丟丝万东) { }

	internal void 且丌丄三丆丏丁丘下() { }

	internal void 世丝丒丅业丏专丕丄(丒丅一丝丞一万三东 业上业一丝不丞万且) { }

	private void 丘丆七丒上东丞丒丒() { }

	private void 丙专丙丗丁世三丛一() { }

	private void 丙丕一不丞丕丆上丏(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 丙丕一不丞丕丆上丏() { }

	internal void 业下东业丄丝三不丅(string 丁业丞万丌丄丘丕上) { }

	internal void 丛丏丂丙丙丅丆三丞(丒丅一丝丞一万三东 业上业一丝不丞万且, 丅丐不丈丐下丒丝丈 一三丘世丒东与七丞) { }

	private void 东不丛丑丕专不丒丁(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 东丙丟且且三业丅业() { }

	private bool 丝下丂丘三丄世三丄(丗丑丆东丑世不丆丛 丘丒东丅丟七下不丙) { }

	internal void 丟丕世丒丗丌三七丅() { }

	private void 丟世丕丅不丗丑丕丗() { }

	private void 丟世丕丅不丗丑丕丗(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private void 丟丘丑丕一业世丂世() { }

}
