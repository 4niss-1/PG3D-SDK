namespace PGCompany;

internal sealed class RunEventResultsWindow : BannerWindowWithBack, 一丙丘七东丂世专丒
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<丕丆上专业丑丄丑下> <>9__55_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丆三丐丗上专三下丄(丕丆上专业丑丄丑下 progress) { }

	}

	[CompilerGenerated]
	private sealed class 丗不业万丏专三丟丞
	{
		public int eventId; //Field offset: 0x10
		public Action onFinished; //Field offset: 0x18
		public List<七丗丛丁丗与三不万> rewards; //Field offset: 0x20
		public Action<String> onRefused; //Field offset: 0x28

		public 丗不业万丏专三丟丞() { }

		internal void 丆丆丂丘丌丐丌丕丘() { }

		internal void 下丑丑且丈丐丝丐专(string refuseReason) { }

	}

	[CompilerGenerated]
	private sealed class 且专丏世丁万丂丝丏
	{
		public int eventId; //Field offset: 0x10

		public 且专丏世丁万丂丝丏() { }

		internal bool 丗丒丟万不三丒丈丗(一丄与丒丐丌丆万丅 templateEvent) { }

	}

	[CompilerGenerated]
	private sealed class 丘不丘丙丕东丑且东
	{
		public 七丗丛丁丗与三不万 reward; //Field offset: 0x10

		public 丘不丘丙丕东丑且东() { }

		internal bool 万丗丛丈丟丘且专丌(七丗丛丁丗与三不万 item) { }

	}

	[CompilerGenerated]
	private sealed class 丘东上丄丘丄丆丞丐
	{
		public int eventId; //Field offset: 0x10
		public List<七丗丛丁丗与三不万> rewards; //Field offset: 0x18

		public 丘东上丄丘丄丆丞丐() { }

		internal void 丑世丁丕丆丝丐丌丟() { }

		internal void 丙东丌丁丁丈丁丏丟(string refuseReason) { }

	}

	private const string 七丘丂业丑丆丘丏世; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<Int32> 东下七丑不一七一丞; //Field offset: 0x0
	private const float 一丑丈一丗一丗丐丞; //Field offset: 0x0
	private const string 丗丒世丛丟丗丞丐业; //Field offset: 0x0
	private const string 丄七三丛丌丌丞一丑; //Field offset: 0x0
	private const string 专丒丈丝东专丐丄丅; //Field offset: 0x0
	private const string 丄东丑丗丈万世丅丟; //Field offset: 0x0
	private const string 丛丘丟万丛专丐丏丒; //Field offset: 0x0
	private const string 专丞下丈万丞且丟丞; //Field offset: 0x0
	private const string 一丁专七世丆丁丒万; //Field offset: 0x0
	private const string 丈丆专三丅七丅丁丘; //Field offset: 0x0
	private const string 丒丌丒丙丂丄三不一; //Field offset: 0x0
	private const float 丛业丈丛业万三丒世; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<Int32, Int32> 东不丟丆丒丁丑丒丈; //Field offset: 0x8
	private static readonly Dictionary<Int32, Single> 丝三专一与丙丌上丟; //Field offset: 0x10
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
	private readonly List<GameObject> 丛丌世丞丐下世丞丗; //Field offset: 0x210
	private List<七丗丛丁丗与三不万> 丌与上东东丒丂世丁; //Field offset: 0x218
	private int 与下丘丑丘一一丐丑; //Field offset: 0x220
	private Vector3 丒东七世丑且丙丐三; //Field offset: 0x224
	private bool 丁丒丅丂且万丄丁丈; //Field offset: 0x230
	private bool 丐丁丞丑丘三丙丏丕; //Field offset: 0x231

	internal static event Action<Int32> 东下七丑不一七一丞
	{
		[CompilerGenerated]
		internal add { } //Length: 257
		[CompilerGenerated]
		internal remove { } //Length: 257
	}

	internal static event Action<Int32, Int32> 东不丟丆丒丁丑丒丈
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	private static RunEventResultsWindow() { }

	public RunEventResultsWindow() { }

	public virtual void Back() { }

	public override float GetDelayTurnOff() { }

	public override bool IsEnabledLobbyCamera() { }

	public override bool IsVisibleLobbyMenu() { }

	public virtual void Show() { }

	public override void TurnOff() { }

	public override void TurnOn() { }

	public void U_Continue() { }

	internal static void 丁丏丛丏上丛丒丗丅(int 丑上丝丗丘业丂丐丞) { }

	[CompilerGenerated]
	internal static void 丂三一与不丟丙世丆(Action<Int32, Int32> 丒丂丐丘丂三丅丐丕) { }

	private void 丂不上丕东三专丅东() { }

	[CompilerGenerated]
	internal static void 七丕下丂世丈专世丛(Action<Int32> 丒丂丐丘丂三丅丐丕) { }

	private void 丄一不丑丝东一丟业() { }

	[CompilerGenerated]
	internal static void 丄下丈七丌丑丟业且(Action<Int32> 丒丂丐丘丂三丅丐丕) { }

	internal static void 万且丞丂万丁不下丈(int 丑上丝丗丘业丂丐丞, 丛丌下上丘丗丛丘丟 丅丞下下下专下丏丕, 丏丁丗丕七丟专丌丛 世三专丘万下丕丝世 = 616, Action 丞丂不丗丛下丅万丐 = null, Action<String> 与三丝丝丘丕丏一丐 = null) { }

	internal static void 下丘丕万丕丒丁丏三(int 丑上丝丗丘业丂丐丞, List<七丗丛丁丗与三不万> 丂丅丞一与丆丏丏七 = null) { }

	private void 不下丕丏七丆丘丏下(一丄与丒丐丌丆万丅 丐丏丈上丑丌丟丐专, 丝丈丈丞丏丛丂专丌 业丑丂万丗不不下丑) { }

	private static bool 不丛丟丆丆且丌东丑(一丄与丒丐丌丆万丅 丐丏丈上丑丌丟丐专, int 丞不下丅丆七不丂丂) { }

	internal static List<七丗丛丁丗与三不万> 与三丗与丁万丞上上(一丄与丒丐丌丆万丅 丐丏丈上丑丌丟丐专, int 不丗丕丌不丟专丕丞) { }

	private void 丏丘且丈丄上且丑丄() { }

	[CompilerGenerated]
	internal static void 丐业万丂七一专丑丏(Action<Int32, Int32> 丒丂丐丘丂三丅丐丕) { }

	internal static List<七丗丛丁丗与三不万> 专丌丈东世三丞业业(List<七丗丛丁丗与三不万> 丂丅丞一与丆丏丏七) { }

	internal static void 专丑业丐业丐丑丐丌(int 丑上丝丗丘业丂丐丞) { }

	private static void 且三丗丘丂世丒丁丆(int 丑上丝丗丘业丂丐丞) { }

	private static bool 且下万与丒东上丏丑(int 丑上丝丗丘业丂丐丞) { }

	internal static bool 且下世丘世丑丙丏丈(int 丑上丝丗丘业丂丐丞) { }

	private static 一丄与丒丐丌丆万丅 丕丂不丘专专丛下七(int 丑上丝丗丘业丂丐丞) { }

	private static List<七丗丛丁丗与三不万> 丘丄丐丝东丈丈丂上(int 丑上丝丗丘业丂丐丞) { }

	internal static List<七丗丛丁丗与三不万> 丘丄丐丝东丈丈丂上(一丄与丒丐丌丆万丅 丐丏丈上丑丌丟丐专, int 丞不下丅丆七不丂丂) { }

	private void 丘丕丆丙三丁丈丑上() { }

	private static 七丗丛丁丗与三不万 业丛下丛丝上上东丟(丂七丁丝丞丁下专丙 世上丑丅丛七丏七丂) { }

}
