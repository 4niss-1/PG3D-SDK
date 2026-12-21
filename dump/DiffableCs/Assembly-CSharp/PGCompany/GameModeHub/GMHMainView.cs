namespace PGCompany.GameModeHub;

internal sealed class GMHMainView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<三丒丄专不东丞与丏, Boolean> <>9__87_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丄丕丌一丛丄丙与不(三丒丄专不东丞与丏 x) { }

	}

	public struct 丐且丛丏万丄丘下万
	{
		internal string 业上丄丝丝丕业万丝; //Field offset: 0x0
		internal string 业丄三世丑丘丞丟丏; //Field offset: 0x8
		internal string 万万丏东一三丂世丒; //Field offset: 0x10
		internal bool 丑业丐丞丘丟上东丛; //Field offset: 0x18
		internal string 丒丝丑七丛丂丌丙丝; //Field offset: 0x20

		internal bool 丂丑丐丛丕丝丒万三() { }

	}

	internal static GMHMainView 三丄丌丛丏丅与丗丏; //Field offset: 0x0
	[CompilerGenerated]
	private static bool <丄丁专丒丛东丂丄丐>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<三丒丄专不东丞与丏> 丌丅丙与丆丘业丗丅; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<下丝丙丒丕与丈三丘> 丏世且丒不七丑丙世; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<三丒丄专不东丞与丏, 下丝丙丒丕与丈三丘, 三丙丐万丁丅且丌丄> 丕不东丁丝丌丞丌世; //Field offset: 0x20
	private static 丐且丛丏万丄丘下万 一丌丟丂万丑七丐万; //Field offset: 0x28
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
	private StartMiniGameGuiController 丏丅丐丘下东丕丘丈; //Field offset: 0x108
	internal bool 且丂丅丟东业丌丟与; //Field offset: 0x110
	internal bool 丏三且三与丙丏丟上; //Field offset: 0x111
	internal ConnectionControl 三丞丙丏万丛丕丐万; //Field offset: 0x118
	private List<三丒丄专不东丞与丏> 丗专下且丏丅世丐丐; //Field offset: 0x120
	private 三丒丄专不东丞与丏 丘丝世丅东丂丂丛丞; //Field offset: 0x128
	private 下丝丙丒丕与丈三丘 丌丐丘丝东丏丂丒丒; //Field offset: 0x130
	private 三丙丐万丁丅且丌丄 七丗丙丐业丒不丏丐; //Field offset: 0x138
	private IDisposable 丗万丗丝与丁丗丄丗; //Field offset: 0x140
	public Transform dungeonWindowParent; //Field offset: 0x148
	public Transform dungeonNoModulesWindowParent; //Field offset: 0x150
	internal DungeonWindowUI 七东一丈上丕上丛世; //Field offset: 0x158
	internal DungeonNoModulesWindowUI 业业上丏一丞丒丕丐; //Field offset: 0x160
	private IDisposable 三丏丅丛丝丗丘丗万; //Field offset: 0x168
	private Nullable<Int32> 万丂世丈下丂丂世丘; //Field offset: 0x170

	internal static event Action<三丒丄专不东丞与丏> 丌丅丙与丆丘业丗丅
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal static event Action<下丝丙丒丕与丈三丘> 丏世且丒不七丑丙世
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal static event Action<三丒丄专不东丞与丏, 下丝丙丒丕与丈三丘, 三丙丐万丁丅且丌丄> 丕不东丁丝丌丞丌世
	{
		[CompilerGenerated]
		internal add { } //Length: 223
		[CompilerGenerated]
		internal remove { } //Length: 223
	}

	internal static bool 一万七且与丅丅丅且
	{
		[CompilerGenerated]
		internal get { } //Length: 55
		[CompilerGenerated]
		private set { } //Length: 60
	}

	internal StartMiniGameGuiController 丁一专与上丞三丏三
	{
		internal get { } //Length: 8
	}

	internal GMHCustomViewLoader 丅丝上一丅东丆下七
	{
		internal get { } //Length: 5
	}

	internal 三丙丐万丁丅且丌丄 下业丙上丌下丆专丘
	{
		internal get { } //Length: 8
	}

	internal GameObject 专与丙丌东丏七丈丑
	{
		internal get { } //Length: 8
	}

	internal 下丝丙丒丕与丈三丘 丕丞丕丑丌丘丈万丛
	{
		internal get { } //Length: 8
	}

	internal MiniPoolGroup 世丌三丒丐丞东丂丟
	{
		internal get { } //Length: 27
	}

	internal GameObject 丙丝下丒丐丗丝七丌
	{
		internal get { } //Length: 5
	}

	internal 三丒丄专不东丞与丏 业一丄丑丄丘上世与
	{
		internal get { } //Length: 8
	}

	internal GameObject 丝丗一三丁东世万世
	{
		internal get { } //Length: 8
	}

	private static bool 丟不丁业三丄下丒世
	{
		private get { } //Length: 91
	}

	public GMHMainView() { }

	private void Awake() { }

	public void GoCompetitionRequest() { }

	public void ModeChallengesRequest() { }

	public void ModeInfoRequest() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void ShowMessage(string 与丏丂万一丌不万丂) { }

	public void U_BackRequest() { }

	public void U_BattleRequest() { }

	public void U_DetailsRequest() { }

	public void U_GoToArmory() { }

	public void U_PartyRequest() { }

	public void U_PrivateRequest() { }

	public void U_SoloRequest() { }

	public void U_TeamRequest() { }

	private void 丁万丞东丗不与专丑() { }

	internal void 丂上丅下丘丞丁业丙() { }

	internal void 七丏丌与丑丒丆丘丙() { }

	private void 丄与世东丂丙东七东() { }

	internal void 丄业丗东一且东丗丕(FilterMaps 丟丄不下丙专丌丆丅, 丅丅下不下世丅丁专 丐丈丄丘丈丏上丆丂, CategoryNames 东丙业七丂上丙丘丐, bool 丌不业丁东丄丟丝丐 = false) { }

	private void 丆丛上丁与世专丌与() { }

	[CompilerGenerated]
	internal static void 万七一上业丟一丁丏(Action<三丒丄专不东丞与丏, 下丝丙丒丕与丈三丘, 三丙丐万丁丅且丌丄> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static bool 万丏丝丌世丕丆业丑() { }

	[CompilerGenerated]
	internal static void 万丒上丟丏丒丙丈丄(Action<下丝丙丒丕与丈三丘> 丒丂丐丘丂三丅丐丕) { }

	private void 万丝丟一七丆丏丆丘() { }

	private void 万丞丆丛丟丙丈七东() { }

	internal bool 丈丈丅丌丁与丕下丟() { }

	internal void 三丆一三下丟丄丏丌(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	private static Tuple<三丒丄专不东丞与丏, 下丝丙丒丕与丈三丘, 三丙丐万丁丅且丌丄> 三东世下丅三丐丒丝(丐且丛丏万丄丘下万 丈丐一丞业丙丕与丞) { }

	[CompilerGenerated]
	internal static void 上世丕与丒上上丗丑(Action<三丒丄专不东丞与丏> 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal static void 下丅丘丈上万世上丌(Action<三丒丄专不东丞与丏> 丒丂丐丘丂三丅丐丕) { }

	internal void 下丙丛丁且丗丅丙东() { }

	internal 三丒丄专不东丞与丏 丌下丞丅丛丌丝丅且() { }

	internal GameObject 丌丕丆世丝丌七丘与() { }

	internal void 丏业丆丆丁丙丅一丛() { }

	internal 下丝丙丒丕与丈三丘 丏丛丅丕丟丘东下丈() { }

	private bool 丐丅丁丕丝一丝丌丙() { }

	private bool 丑丄上丕丑业丛丐丐() { }

	internal GameObject 丒且下业丒上丌丄七() { }

	internal GMHCustomViewLoader 丒业丄丌万上丈丐专() { }

	private void 丒东且七丁上丙不三() { }

	private void 丒丝专下专丐丛丛专() { }

	internal GameObject 专不专一一一东丒丞() { }

	internal 三丙丐万丁丅且丌丄 专丗丑丙不丟丘丑丄() { }

	private void 专丕专丛丞世东丙丈() { }

	internal void 丗不世丒与丞七业一() { }

	private void 且丙丙丂丄丞丁丛万(不世业丑不丂与不丈 丅丆丏丄七丂丑世七) { }

	private void 且东上上丝丑丙万丒() { }

	internal static void 丕丐世丆丗一丈丘丁(丐且丛丏万丄丘下万 七丅专丝丞丐丂东丌) { }

	internal void 丕丗丗丑丅专丐丙不(丅丐不丈丐下丒丝丈 丑丐业上三丐丈下丞) { }

	private void 世丄七丅丛上丌丅丌(不世业丑不丂与不丈 三丁丛丁丂不下上丝) { }

	internal void 世万丌丟世丈丌丏下() { }

	private void 世丒丑丒东且世专与() { }

	internal void 世丒丑丒东且世专与(int 丏丟丅丝丙东三不丌) { }

	internal void 世世丂七丁丕丙丛一(丈与一丁丟万万丒一 东万世丟万东丑一丒) { }

	internal void 丘丅业丅不丑丟丗丟(丐且丛丏万丄丘下万 丈丐一丞业丙丕与丞, bool 丈丆丌丞丛丆丘丒专 = false) { }

	[CompilerGenerated]
	internal static void 丙下下丅丒下专丁丆(Action<三丒丄专不东丞与丏, 下丝丙丒丕与丈三丘, 三丙丐万丁丅且丌丄> 丒丂丐丘丂三丅丐丕) { }

	private void 丙且不丅丐下丛上丞(丗丑丆东丑世不丆丛 丛下一丗一丆丕七丗) { }

	private void 丙东东丁与丞丝下丛(一且下丅丙丂一丒丕 丅丁丒丐丌专丗与丞) { }

	internal void 业丌上与丆东丒丅丌(世丙上丈丞丁上丂丅 且丈丗与丏丑不丈下) { }

	[CompilerGenerated]
	private static void 业丞世丗丏丗下丒万(bool 丒丂丐丘丂三丅丐丕) { }

	internal StartMiniGameGuiController 丛一丁丁万七丅丂丗() { }

	internal void 丛丐丆丆下专不丁丗(object 丈丌与东不丁丌丏东, EventArgs 世与丄不丕上世丄丆) { }

	internal MiniPoolGroup 东七丑丗专丗不丘丏() { }

	[CompilerGenerated]
	internal static void 丝丅丒下一且且丈丘(Action<下丝丙丒丕与丈三丘> 丒丂丐丘丂三丅丐丕) { }

	private void 丞上丌丞丙业丈世专() { }

	private static bool 丟丅下丆东丄业不丑() { }

	internal void 丟丒与东世上专丕丆(三丙丐万丁丅且丌丄 业上业一丝不丞万且) { }

	private void 丟业丙丕丏丗丞且三(bool 且专丆丑与丂丟不与) { }

}
