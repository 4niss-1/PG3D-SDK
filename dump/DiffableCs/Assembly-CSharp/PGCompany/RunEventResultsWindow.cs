namespace PGCompany;

internal sealed class RunEventResultsWindow : BannerWindowWithBack, 丈专丄丘业丈丌世世
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<且业丁丅专丛七一丙> <>9__56_0; //Field offset: 0x8
		public static Predicate<且业丁丅专丛七一丙> <>9__57_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 且万丞丄七丂七与七(且业丁丅专丛七一丙 progress) { }

		internal bool 丟专丘丕东丌七丁一(且业丁丅专丛七一丙 progress) { }

	}

	[CompilerGenerated]
	private sealed class 丌东与丕丌丝丏丟丁
	{
		public int eventId; //Field offset: 0x10

		public 丌东与丕丌丝丏丟丁() { }

		internal bool 丛与东上丏丟上下丙(专世世丛丁丘丞丂丐 templateEvent) { }

	}

	[CompilerGenerated]
	private sealed class 与且丅丙丂丏丅丒业
	{
		public 丅万丟丂丆丙且一丂 reward; //Field offset: 0x10

		public 与且丅丙丂丏丅丒业() { }

		internal bool 业丗丒万且丅丟下丞(丅万丟丂丆丙且一丂 item) { }

	}

	[CompilerGenerated]
	private sealed class 东三丏与万专上丑七
	{
		public int eventId; //Field offset: 0x10
		public List<丅万丟丂丆丙且一丂> rewards; //Field offset: 0x18

		public 东三丏与万专上丑七() { }

		internal void 丁世丟一且丟丆丄业() { }

		internal void 三业丈丝丙丛丈丆丞(string refuseReason) { }

	}

	[CompilerGenerated]
	private sealed class 丟丙上专万丂丑万且
	{
		public int eventId; //Field offset: 0x10
		public Action onFinished; //Field offset: 0x18
		public List<丅万丟丂丆丙且一丂> rewards; //Field offset: 0x20
		public Action<string> onRefused; //Field offset: 0x28

		public 丟丙上专万丂丑万且() { }

		internal void 丙丌东丒丈丐丕丟丁(string refuseReason) { }

		internal void 丙丏丄丑丏东丒丗专() { }

	}

	private const string 丘上丄丙一丌下万丟; //Field offset: 0x0
	private const float 三与东下专丑丂万丛; //Field offset: 0x0
	private const string 丕且丕丑世丐东丑专; //Field offset: 0x0
	private const string 丒丄丄丟丘丐丅丘丂; //Field offset: 0x0
	private const string 丄丒丝上丛丅丛万上; //Field offset: 0x0
	private const string 丙七专不丑丄丅丁丟; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<int> 世丐丈丅丆万业丟丘; //Field offset: 0x0
	private const string 丕丁世丝丁丑丏上丐; //Field offset: 0x0
	private const string 丝丙与丒一业万三丞; //Field offset: 0x0
	private const string 丏丛丙丕且不丑万丛; //Field offset: 0x0
	private const string 丗丁丁丕丄丄丆丒万; //Field offset: 0x0
	private const string 丙丄丁丝丌上丌丄七; //Field offset: 0x0
	private const float 与丁七与丌丘丐丝丄; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<int, int> 不丐丛丄丄上丐丐丐; //Field offset: 0x8
	private static readonly Dictionary<int, float> 丂不丅丄业丂东丝丗; //Field offset: 0x10
	private static readonly Dictionary<int, float> 与丈专丏丞丏上丘丟; //Field offset: 0x18
	[SerializeField]
	private UILabel titleLabel; //Field offset: 0x1A8
	[SerializeField]
	private UILabel scoreLabel; //Field offset: 0x1B0
	[SerializeField]
	private GameObject perfectBonus; //Field offset: 0x1B8
	[SerializeField]
	private UILabel perfectBonusLabel; //Field offset: 0x1C0
	[SerializeField]
	private UILabel perfectBonusAmountLabel; //Field offset: 0x1C8
	[SerializeField]
	private UIGrid rewardsGrid; //Field offset: 0x1D0
	[SerializeField]
	private GameObject rewardTemplate; //Field offset: 0x1D8
	[SerializeField]
	private UILabel continueLabel; //Field offset: 0x1E0
	[SerializeField]
	private UITable contentTable; //Field offset: 0x1E8
	[SerializeField]
	private GameObject bestWeapon; //Field offset: 0x1F0
	[SerializeField]
	private UILabel bestWeaponLabel; //Field offset: 0x1F8
	[SerializeField]
	private UILabel bestWeaponKillsLabel; //Field offset: 0x200
	[SerializeField]
	private UITexture bestWeaponTexture; //Field offset: 0x208
	private readonly List<GameObject> 丗万业上丘不业业东; //Field offset: 0x210
	private List<丅万丟丂丆丙且一丂> 丞丒东丈业不世丈丈; //Field offset: 0x218
	private int 与且一丕丗丈丘丙丑; //Field offset: 0x220
	private Vector3 丛东七丈三一且万与; //Field offset: 0x224
	private bool 丑丂丅丟丙业丂万丐; //Field offset: 0x230
	private bool 丌一丕三上丆万丕万; //Field offset: 0x231

	internal static event Action<int, int> 不丐丛丄丄上丐丐丐
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	internal static event Action<int> 世丐丈丅丆万业丟丘
	{
		[CompilerGenerated]
		 add { } //Length: 257
		[CompilerGenerated]
		 remove { } //Length: 257
	}

	private static RunEventResultsWindow() { }

	public RunEventResultsWindow() { }

	public override void Back() { }

	public float GetDelayTurnOff() { }

	public bool IsEnabledLobbyCamera() { }

	public bool IsVisibleLobbyMenu() { }

	public override void Show() { }

	public void TurnOff() { }

	public void TurnOn() { }

	public void U_Continue() { }

	private void 七丈丑且丅且丅丌丝() { }

	internal static void 丅世丂丐丆丗且不丝(int 丏不万丌万丄丁世万) { }

	internal static List<丅万丟丂丆丙且一丂> 丆下丐丐丈丝三万万(List<丅万丟丂丆丙且一丂> 下丘世丝丝丄且丁丁) { }

	private static 丅万丟丂丆丙且一丂 万丏业万丘丈丅丟丏(丏丑丘且丄丒丞丏丑 世丘丂且丄丗一七世) { }

	internal static List<丅万丟丂丆丙且一丂> 丈丕丞丞下七业七下(专世世丛丁丘丞丂丐 丂丞丁万万世丅业丙) { }

	internal static void 三不且丝丅丝丐三丞(int 丏不万丌万丄丁世万) { }

	private static bool 不业丘丄丅丄丘万专(专世世丛丁丘丞丂丐 丂丞丁万万世丅业丙, int 丈上丏专下不且业下) { }

	private void 与丘丒丁丆丗三丒丈() { }

	internal static List<丅万丟丂丆丙且一丂> 丑且丟东丟东丝丁万(专世世丛丁丘丞丂丐 丂丞丁万万世丅业丙, int 不丐丟丐与丝业丁业) { }

	private static List<丅万丟丂丆丙且一丂> 丒丗丈丗不丕专专丘(int 丏不万丌万丄丁世万) { }

	internal static List<丅万丟丂丆丙且一丂> 丒丗丈丗不丕专专丘(专世世丛丁丘丞丂丐 丂丞丁万万世丅业丙, int 丈上丏专下不且业下) { }

	private static void 专丕专丟丈下东业丙(int 丏不万丌万丄丁世万) { }

	internal static bool 丗丐世丆丘下丗世专(int 丏不万丌万丄丁世万) { }

	private void 丗丒丐丕丗丁丈下业() { }

	[CompilerGenerated]
	internal static void 丗丝丘丏丛与丐丛一(Action<int> 丁丗世下七丒丑丏丒) { }

	private static bool 且下丗与且丟丆一万(int 丏不万丌万丄丁世万) { }

	private void 且丏丝丈丗丌丘丌丂(专世世丛丁丘丞丂丐 丂丞丁万万世丅业丙, 丕万丛三丆世业世与 丅不专丒万上东七与) { }

	internal static void 丕一专丈上世万东丒(int 丏不万丌万丄丁世万, 一丄七下东丟丁且丕 丌丕丘丁丅七丆业丈, 丏下丆丑且丐丙丟丌 丞丅丞丞且丛东七丝 = 616, Action 东三丟丈丝下不丑丆 = null, Action<string> 万丅丗丏丒丞丁丏丌 = null) { }

	[CompilerGenerated]
	internal static void 丕世丘丗丂世丈七丙(Action<int, int> 丁丗世下七丒丑丏丒) { }

	private void 丘丝丄不一丅丘专丂() { }

	[CompilerGenerated]
	internal static void 业丝丘丕丙丝丁丈东(Action<int, int> 丁丗世下七丒丑丏丒) { }

	private static 专世世丛丁丘丞丂丐 丛丄三不万七专丒丝(int 丏不万丌万丄丁世万) { }

	internal static void 丛丅丅下丆丐丆业丆(int 丏不万丌万丄丁世万, List<丅万丟丂丆丙且一丂> 下丘世丝丝丄且丁丁 = null) { }

	[CompilerGenerated]
	internal static void 丞丟丈万且专丗丟丐(Action<int> 丁丗世下七丒丑丏丒) { }

}
