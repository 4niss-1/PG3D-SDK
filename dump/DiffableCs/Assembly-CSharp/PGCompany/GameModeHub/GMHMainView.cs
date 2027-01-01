namespace PGCompany.GameModeHub;

internal sealed class GMHMainView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丒丆丕丗丛七丂世丁, bool> <>9__87_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丙丟丙丈专丆上丑丈(丒丆丕丗丛七丂世丁 x) { }

	}

	internal struct 丆七七丗丏丏七东七
	{
		internal string 丘七不丙丐丕丒丙七; //Field offset: 0x0
		internal string 丌丒丐丄丌丙一丄丅; //Field offset: 0x8
		internal string 世丈丏三东丆丂世与; //Field offset: 0x10
		internal bool 丞三三三丈丈丗七丐; //Field offset: 0x18
		internal string 不丏丛丄业与丞七丟; //Field offset: 0x20

		internal bool 丁丑上与丘丘丗丂丄() { }

	}

	internal static GMHMainView 丆丐丗丘与丒丟丛万; //Field offset: 0x0
	[CompilerGenerated]
	private static bool <上且丗丂丄一丅丌丌>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<丒丆丕丗丛七丂世丁> 三丐丙丛三丁丗丗丞; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<丄丟丗上丐丞三丌丄> 专丁丙丑丌丒东七丄; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<丒丆丕丗丛七丂世丁, 丄丟丗上丐丞三丌丄, 且丆与七丂丑专丅万> 丐丁与万丑丏且丕丁; //Field offset: 0x20
	private static 丆七七丗丏丏七东七 丅世万丁丘丏七丁丛; //Field offset: 0x28
	[SerializeField]
	private GMHCustomViewLoader customViewLoader; //Field offset: 0x50
	[SerializeField]
	private GMHCategorySelector categorySelector; //Field offset: 0x58
	[SerializeField]
	private GMHModeMapSelector modeMapSelector; //Field offset: 0x60
	[SerializeField]
	private UILabel backButtonLabel; //Field offset: 0x68
	[SerializeField]
	private GameObject bottomButtonsHolder; //Field offset: 0x70
	[SerializeField]
	private GameObject buttonBattle; //Field offset: 0x78
	[SerializeField]
	private GameObject buttonSolo; //Field offset: 0x80
	[SerializeField]
	private GameObject buttonTeam; //Field offset: 0x88
	[SerializeField]
	private GameObject buttonDetails; //Field offset: 0x90
	[SerializeField]
	private GameObject buttonParty; //Field offset: 0x98
	[SerializeField]
	private GameObject buttonPrivate; //Field offset: 0xA0
	[SerializeField]
	private lockedOnProgressUI lockedOnProgressUIParty; //Field offset: 0xA8
	[SerializeField]
	private lockedOnProgressUI lockedOnProgressUIPrivate; //Field offset: 0xB0
	[SerializeField]
	private List<GameObject> lockedByBundle; //Field offset: 0xB8
	[SerializeField]
	private ConnectScenePanelEventHint connectScenePanelEventHint; //Field offset: 0xC0
	[SerializeField]
	private ConnectScenePanelModeInfo connectScenePanelModeInfo; //Field offset: 0xC8
	[SerializeField]
	private GameObject gameObjectHolder; //Field offset: 0xD0
	[SerializeField]
	private BoxCollider panelBoxCollider; //Field offset: 0xD8
	[SerializeField]
	private GMHModeRewardsView gmhModeRewardsView; //Field offset: 0xE0
	[SerializeField]
	private Transform startMiniGameScreenParent; //Field offset: 0xE8
	[SerializeField]
	private List<UIRect> rectsToUpdate; //Field offset: 0xF0
	[SerializeField]
	private GMHSetupOnXpChange setupOnXpChange; //Field offset: 0xF8
	[SerializeField]
	private float messageTime; //Field offset: 0x100
	private StartMiniGameGuiController 一丂丈与上丞丝丑丟; //Field offset: 0x108
	internal bool 丁丁万丈丄丂万业丆; //Field offset: 0x110
	internal bool 丙丈丑三世丕万丑丆; //Field offset: 0x111
	internal ConnectionControl 丘丏专丛丏丛丗下丆; //Field offset: 0x118
	private List<丒丆丕丗丛七丂世丁> 业丗丙丝不不丙丁万; //Field offset: 0x120
	private 丒丆丕丗丛七丂世丁 丛三丅丅三专上上丙; //Field offset: 0x128
	private 丄丟丗上丐丞三丌丄 丟丙丈下不丈万上专; //Field offset: 0x130
	private 且丆与七丂丑专丅万 与丅丐一丘丕丄丒丘; //Field offset: 0x138
	private IDisposable 丏上七万与丒丄丂丌; //Field offset: 0x140
	public Transform dungeonWindowParent; //Field offset: 0x148
	public Transform dungeonNoModulesWindowParent; //Field offset: 0x150
	internal DungeonWindowUI 上一丅丞不丞丕丝丁; //Field offset: 0x158
	internal DungeonNoModulesWindowUI 丑与丗七丏丌丟与一; //Field offset: 0x160
	private IDisposable 与与业与丞丑丂丈一; //Field offset: 0x168
	private Nullable<int> 丈丗丙下一丞丝丁丌; //Field offset: 0x170

	internal static event Action<丒丆丕丗丛七丂世丁> 三丐丙丛三丁丗丗丞
	{
		[CompilerGenerated]
		 add { } //Length: 223
		[CompilerGenerated]
		 remove { } //Length: 223
	}

	internal static event Action<丒丆丕丗丛七丂世丁, 丄丟丗上丐丞三丌丄, 且丆与七丂丑专丅万> 丐丁与万丑丏且丕丁
	{
		[CompilerGenerated]
		 add { } //Length: 223
		[CompilerGenerated]
		 remove { } //Length: 223
	}

	internal static event Action<丄丟丗上丐丞三丌丄> 专丁丙丑丌丒东七丄
	{
		[CompilerGenerated]
		 add { } //Length: 223
		[CompilerGenerated]
		 remove { } //Length: 223
	}

	internal GameObject 七世丕下丒上与丐丞
	{
		 get { } //Length: 8
	}

	internal MiniPoolGroup 丄三上业丁丂丁丞且
	{
		 get { } //Length: 27
	}

	internal GameObject 万丗丟一且丂丙丈丑
	{
		 get { } //Length: 5
	}

	internal 且丆与七丂丑专丅万 丈丐丂万丟丕丟上丛
	{
		 get { } //Length: 8
	}

	internal GMHCustomViewLoader 三业丁丈丁东丆丝丂
	{
		 get { } //Length: 5
	}

	private static bool 丌丗且三三丞与丏丐
	{
		 get { } //Length: 91
	}

	internal 丒丆丕丗丛七丂世丁 与业丑丑世丛且丑三
	{
		 get { } //Length: 8
	}

	internal StartMiniGameGuiController 丕丂丛丆丑专丕丟下
	{
		 get { } //Length: 8
	}

	internal GameObject 丕丐且万专丗丝三丛
	{
		 get { } //Length: 8
	}

	internal 丄丟丗上丐丞三丌丄 丛丆丞一东三与世万
	{
		 get { } //Length: 8
	}

	internal static bool 丞丐丐丁丈七下丞东
	{
		[CompilerGenerated]
		 get { } //Length: 55
		[CompilerGenerated]
		private set { } //Length: 60
	}

	public GMHMainView() { }

	private void Awake() { }

	public void GoCompetitionRequest() { }

	public void ModeChallengesRequest() { }

	public void ModeInfoRequest() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void ShowMessage(string 世业东丏三七丂丂丈) { }

	public void U_BackRequest() { }

	public void U_BattleRequest() { }

	public void U_DetailsRequest() { }

	public void U_GoToArmory() { }

	public void U_PartyRequest() { }

	public void U_PrivateRequest() { }

	public void U_SoloRequest() { }

	public void U_TeamRequest() { }

	private static bool 一上丛与下不且丞下() { }

	internal void 一不丄丄且万丌上一(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	internal void 一丒丏丈丝万三三下() { }

	[CompilerGenerated]
	internal static void 一业丄丘丛丐万丕丒(Action<丒丆丕丗丛七丂世丁> 丁丗世下七丒丑丏丒) { }

	internal void 丁不丁丞丒七丘东丟() { }

	[CompilerGenerated]
	internal static void 丁且东丟下专丂专且(Action<丄丟丗上丐丞三丌丄> 丁丗世下七丒丑丏丒) { }

	internal GMHCustomViewLoader 丂丄东世丝丆丘东丗() { }

	private void 丂丗丐丞丄万丑丟丞() { }

	internal void 丂世丄丁丗三三丁七(丏与丂丗丌丙不丕七 三且一丌丑一上丒世) { }

	private void 七丂丟世三丗丂丕且() { }

	internal 丒丆丕丗丛七丂世丁 丄丆七下万丌丟丂下() { }

	internal void 丅丞与业世七丂万丂(丆七七丗丏丏七东七 丝丐丈丗且丆世专丟, bool 丑丁丝丙丒且丘不丙 = false) { }

	private void 丆一专丝丒丗丄世一() { }

	internal GameObject 丆丐丙丞丈丒丆七丐() { }

	private void 丆业下上丛一丒东丅(丑与丁丅丌与丟七丑 丛且丈丕丅上下世不) { }

	internal void 万丂丞丟丘丞丒丂丒() { }

	internal GameObject 万上丕丗丙丞丕不专() { }

	internal bool 万丐且丑丐丒丘丑丑() { }

	internal void 丈丝世丗丁丈丝不丙() { }

	internal void 三三丞与一丈与丘丙(且丆与七丂丑专丅万 丟丅丞丅业万丞万一) { }

	private void 三不丘一丐丏丏上丂() { }

	internal void 三不丘一丐丏丏上丂(int 三丙丘不丁丑三丞丛) { }

	internal static void 上七丂丗三丂东丅专(丆七七丗丏丏七东七 世与三丘丏丟上专业) { }

	internal 丄丟丗上丐丞三丌丄 上下丐三世丟丟丙专() { }

	internal void 上丗丏丟世丐丒七丘() { }

	private void 下专上丄丘丐丕上丈() { }

	[CompilerGenerated]
	internal static void 下丛丏丙丒丂万丅丗(Action<丒丆丕丗丛七丂世丁, 丄丟丗上丐丞三丌丄, 且丆与七丂丑专丅万> 丁丗世下七丒丑丏丒) { }

	internal StartMiniGameGuiController 丌上丞丑丕且与丈专() { }

	internal MiniPoolGroup 不万下上丕三丘业丌() { }

	internal void 与丑丙丘万丘且丐丙(object 丄世下七丄丏丟下丗, EventArgs 上丙丈下丆丞丕世丒) { }

	[CompilerGenerated]
	internal static bool 丏一丗丙丕丘世丅与() { }

	private void 丏丞丅丒丘丂丒丞丄(丑与丁丅丌与丟七丑 业丐丂与丕丙丒丛不) { }

	private void 丑下万且丌丐不七丄(上丐东丑三上丞一丐 丅丅丏丐丐丞且丝丞) { }

	private void 丗丘丗丝丞与万且七() { }

	private bool 且三丆不丑东且三丐() { }

	[CompilerGenerated]
	internal static void 且下丆万丞丛且丞一(Action<丒丆丕丗丛七丂世丁> 丁丗世下七丒丑丏丒) { }

	private bool 丕丁丟且丛丞不丘丘() { }

	internal 且丆与七丂丑专丅万 丕丅不东七丏丗丕丏() { }

	private void 丕丆且丏丙专丅丌丟() { }

	internal void 丕三丙且丐万丒丁丁(三丌业丏专七丘三丕 万且东丛万七万丁丌) { }

	private void 世丁且丞丆丝丁七三(bool 下上丞丐专三丁三丕) { }

	[CompilerGenerated]
	private static void 世下丞丅上丗业丆不(bool 丁丗世下七丒丑丏丒) { }

	internal void 世丌万丗丅丐丛一丟(FilterMaps 上丐丝世丏与丐与丒, 世丈丄丅丅上丗下丂 丝万丙丘丆丝业且三, CategoryNames 丅丝丞不丄丘丗一万, bool 一下丂丑丅万与丘丆 = false) { }

	[CompilerGenerated]
	internal static void 丘不不丐专丞与丅丑(Action<丄丟丗上丐丞三丌丄> 丁丗世下七丒丑丏丒) { }

	private static Tuple<丒丆丕丗丛七丂世丁, 丄丟丗上丐丞三丌丄, 且丆与七丂丑专丅万> 业万三丛丈丅丂丙且(丆七七丗丏丏七东七 丝丐丈丗且丆世专丟) { }

	private void 业丒业丂丟丅东丐丏() { }

	[CompilerGenerated]
	internal static void 丛与丂丕丛丄东丛丂(Action<丒丆丕丗丛七丂世丁, 丄丟丗上丐丞三丌丄, 且丆与七丂丑专丅万> 丁丗世下七丒丑丏丒) { }

	private void 丛丐丕丂与下丂丁七(七丂丕下三丈业丑丌 上专丅丆丈专丆丂丈) { }

	private void 东丕丐丞专丆丌业世() { }

	internal GameObject 东丙专丌万丌丛丒丘() { }

	private void 丞丘丝丅丗丞丄丌丏() { }

	internal void 丞丛下丁丆丁三三丕(丌丌丛丌且下专丁且 丞世七丙世丏丑丁不) { }

	private void 丞丝丏七丆万丆丁丞() { }

	internal void 丟不丏丅丈与丗丐丐() { }

}
