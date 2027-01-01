namespace PGCompany;

internal sealed class RunEventMainWindow : BannerWindowWithBack, 丈专丄丘业丈丌世世
{
	[CompilerGenerated]
	private sealed class 上丕丄丌丁丗且不丘 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public long seconds; //Field offset: 0x20
		public RunEventMainWindow <>4__this; //Field offset: 0x28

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
		public 上丕丄丌丁丗且不丘(int <>1__state) { }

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

	[CompilerGenerated]
	private sealed class 丌东与丕丌丝丏丟丁
	{
		public int eventId; //Field offset: 0x10
		public 丟丁丐下东万东丏丗 payment; //Field offset: 0x14
		public int expectedPrice; //Field offset: 0x18
		public 专世世丛丁丘丞丂丐 templateEvent; //Field offset: 0x20

		public 丌东与丕丌丝丏丟丁() { }

		internal void 丑丏丙下丑下丙丈丑() { }

		internal void 丛专三丝三下专三丆(string reason) { }

	}

	[CompilerGenerated]
	private sealed class 丐丝东世世专丈丟万 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public RunEventMainWindow <>4__this; //Field offset: 0x20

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
		public 丐丝东世世专丈丟万(int <>1__state) { }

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

	internal const string 丕不业专下业丏东丒; //Field offset: 0x0
	internal const string 下丘丐上丑三丄三业; //Field offset: 0x0
	internal const string 丙不东世丒丄丆丂七; //Field offset: 0x0
	internal const string 丙专东丝丕世丛丌与; //Field offset: 0x0
	internal const string 且丙丄丛丈丛万业丟; //Field offset: 0x0
	private const string 业丄丕不三且丟丗下; //Field offset: 0x0
	private const string 丐丂丌丂丞丛与丙丑; //Field offset: 0x0
	private const string 丄丟东世丟三专东一; //Field offset: 0x0
	private const string 万不一三专丄三上丌; //Field offset: 0x0
	private const string 丌东不丐丁万专丟与; //Field offset: 0x0
	private static readonly Dictionary<string, string> 丟丞且与丌丂丘丛下; //Field offset: 0x0
	private const string 丂丒业丒丘与专丈万; //Field offset: 0x0
	private const string 业丘丛丁专丗东丞世; //Field offset: 0x0
	private const int 东丁丑丞丂丏东万下; //Field offset: 0x0
	private const string 七丁丅丗丕万丝丒业; //Field offset: 0x0
	private const float 东丄丁丆丏丏丈业且; //Field offset: 0x0
	private static readonly Dictionary<int, float> 七丘且丅丂一丘丒世; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<专世世丛丁丘丞丂丐, 丕万丛三丆世业世与> 丁业丁丏丙丗世丗丄; //Field offset: 0x10
	[CompilerGenerated]
	private static Action 世丐丈丅丆万业丟丘; //Field offset: 0x18
	[SerializeField]
	private ItemCurrencyUI ticketCounter; //Field offset: 0x1A8
	[SerializeField]
	private UILabel playButtonLabel; //Field offset: 0x1B0
	[SerializeField]
	private GameObject freeAttemptBadge; //Field offset: 0x1B8
	[SerializeField]
	private UILabel freeAttemptLabel; //Field offset: 0x1C0
	[SerializeField]
	private TimerUI eventTimer; //Field offset: 0x1C8
	[SerializeField]
	private UIScrollView rewardTrackScroll; //Field offset: 0x1D0
	[SerializeField]
	private UITable rewardTrackTable; //Field offset: 0x1D8
	[SerializeField]
	private UIButton infoButton; //Field offset: 0x1E0
	private readonly List<GameObject> 丆丘丆且丝下东世丑; //Field offset: 0x1E8
	private 专世世丛丁丘丞丂丐 丁丈下一一丝丈丙下; //Field offset: 0x1F0
	private TemplateEventViewLoader 七丝丁与丞下与七丗; //Field offset: 0x1F8
	private Coroutine 业且丌专丐丏下专东; //Field offset: 0x200
	private Texture 丛丌丗专丂世丞专丒; //Field offset: 0x208
	private int 丛丏世丛丁七丅丗丈; //Field offset: 0x210

	internal static event Action<专世世丛丁丘丞丂丐, 丕万丛三丆世业世与> 丁业丁丏丙丗世丗丄
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	internal static event Action 世丐丈丅丆万业丟丘
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	private static RunEventMainWindow() { }

	public RunEventMainWindow() { }

	protected override void Awake() { }

	public override void Back() { }

	public float GetDelayTurnOff() { }

	public bool IsEnabledLobbyCamera() { }

	public bool IsVisibleLobbyMenu() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public override void Show() { }

	public void TurnOff() { }

	public void TurnOn() { }

	public void U_GetMore() { }

	public void U_Play() { }

	private void UpdateFreeAttempt() { }

	internal static void 一专下丁丗丒与丏一(TemplateEventViewLoader 丒丁丘丏丌丑丛下丈) { }

	internal static 丅万丟丂丆丙且一丂 一丗丌丞世丂丝且丞(专世世丛丁丘丞丂丐 且专丟丆七不一且丞, long 下丛丟三不上丘丑丒) { }

	internal static void 一丙丛丒丐且上七丑(专世世丛丁丘丞丂丐 且专丟丆七不一且丞, 丟丁丐下东万东丏丗 上不丄三丅万丏下丆, int 上东一丑七丂丌东丑) { }

	private void 丁丄丗丗专专且丑万() { }

	[CompilerGenerated]
	internal static void 丁丈丌丏丅且丏下万(Action<专世世丛丁丘丞丂丐, 丕万丛三丆世业世与> 丁丗世下七丒丑丏丒) { }

	internal static void 丁世下丐丆业丒且三(Transform 丄丝丑东丞丆丈不丞, string 丝丕不丒丗业丝丂丌, string 丄七丏丝万万丈三且) { }

	private static long 丁丘东丆与业丟且下(string 丂丂丄下丄一丆与丄) { }

	internal static 丟与丄丑一丁丈丐且 丂且丂丁丘三丁东丝(专世世丛丁丘丞丂丐 且专丟丆七不一且丞) { }

	internal static void 丂且丒不丆丘丝丕且(TemplateEventViewLoader 丒丁丘丏丌丑丛下丈, 专世世丛丁丘丞丂丐 且专丟丆七不一且丞, bool 丐丐上七丕七丌丏世 = true) { }

	private static bool 丄一万一丕丒丙万且(专世世丛丁丘丞丂丐 且专丟丆七不一且丞, long 下丛丟三不上丘丑丒) { }

	internal static int 丅不丒丙丁不丄丒丈(专世世丛丁丘丞丂丐 且专丟丆七不一且丞, long 下丛丟三不上丘丑丒) { }

	[IteratorStateMachine(typeof(上丕丄丌丁丗且不丘))]
	private IEnumerator 丅丒丆东三丗丐上三(long 上业与丏业下七丅万) { }

	private void 丆一专丝丒丗丄世一() { }

	private void 丆上丐丘丑丘丝三丕() { }

	private static void 丆东上与丁丅丟丗丕(GameObject 上丂丐丅下丏且丁丈, 专世世丛丁丘丞丂丐 且专丟丆七不一且丞, 丅万丟丂丆丙且一丂 丂上丟三东七世丕与, int 丘丟业不东丅万一业, 丕万丛三丆世业世与 丅不专丒万上东七与, Transform 丟丙丅与丑丄东丙下) { }

	internal static 丅万东专且专丅丛丗 万丆世专丟丆丈三丑(专世世丛丁丘丞丂丐 且专丟丆七不一且丞) { }

	internal static string 丈丗下丝丞丕丌丛丑(专世世丛丁丘丞丂丐 且专丟丆七不一且丞, string 丈丟丐与三丕丈万七) { }

	internal static bool 丈东丅丞丄丒丄丑丙(专世世丛丁丘丞丂丐 且专丟丆七不一且丞, long 下丛丟三不上丘丑丒) { }

	private static bool 三一万业丑万丙不世(专世世丛丁丘丞丂丐 且专丟丆七不一且丞, long 下丛丟三不上丘丑丒, out 丅万丟丂丆丙且一丂 丛丏丟一丕丂丈丙丅) { }

	internal static long 上与不七丐丄丒丙丞(专世世丛丁丘丞丂丐 且专丟丆七不一且丞, long 下丛丟三不上丘丑丒) { }

	internal static long 上与不七丐丄丒丙丞(丅万东专且专丅丛丗 丙丈三丘丄与丙丁东, long 下丛丟三不上丘丑丒) { }

	internal static int 上丏七万七专丈丐丁(丅万东专且专丅丛丗 丙丈三丘丄与丙丁东, long 下丛丟三不上丘丑丒) { }

	[CompilerGenerated]
	private void 上丙丛业且一不且丅() { }

	internal static bool 丌丁丅专丙丙丄上丞(专世世丛丁丘丞丂丐 且专丟丆七不一且丞, long 下丛丟三不上丘丑丒) { }

	internal static int 丌万上丂丌丈丐丗七(专世世丛丁丘丞丂丐 且专丟丆七不一且丞) { }

	internal static 丅万丟丂丆丙且一丂 丌三世三丛丒丕丄世(专世世丛丁丘丞丂丐 且专丟丆七不一且丞) { }

	private void 丌丘丐丆专丕丆丆丅() { }

	private void 丌丛丑丁丄七丌丆与(bool 丒丆且丛不丄丏丄三, long 下丛丟三不上丘丑丒) { }

	internal static void 不丁与万丐丟三丗专(ItemCurrencyUI 万丘丘七丅丛丞三丂, 专世世丛丁丘丞丂丐 且专丟丆七不一且丞) { }

	internal static void 不丂丝业丂业丐万丈(UIButton 丟丝丛上丑不丛丒业, bool 丗丅业丒丒丟万丙一) { }

	private void 与丆专丌专丗专上丒() { }

	internal static string 丏丏丕丅丌一丒且一(int 丘丙丝与专丆东丞丘) { }

	[IteratorStateMachine(typeof(丐丝东世世专丈丟万))]
	private IEnumerator 丏丟上丌丈丛丈丑丈() { }

	internal static int 专东丏丅东丝丏丗东(专世世丛丁丘丞丂丐 且专丟丆七不一且丞, long 下丛丟三不上丘丑丒) { }

	internal static void 丗东丙丝丕丝东丘不(东东专丌丌专丞东万 丛丅丕丝丞丑一丈丛, int 丏不万丌万丄丁世万, string 丌丕丘丁丅七丆业丈) { }

	[CompilerGenerated]
	internal static void 丗丝丘丏丛与丐丛一(Action 丁丗世下七丒丑丏丒) { }

	private void 丗丞丙世丛丟丂东丁() { }

	private void 丕丅上七丑丄丗业丙(long 下丛丟三不上丘丑丒) { }

	internal static void 世且丌七东丛且下上(专世世丛丁丘丞丂丐 且专丟丆七不一且丞) { }

	private void 丘三不不丆东万业丐(专丟七世丞丙丈不丐 丛东不丘丆丘丛丒丑) { }

	private void 丘丙丑丙世业与东丅(UIWidget 丟丝丛上丑不丛丒业) { }

	private static void 丙丅丏丅丑丑上丗丄(UITexture 世业丅一七丝上丗丂, Texture 丁丘丛丘万东丝丙丏) { }

	internal static void 丙丑东东丅与三上丙(专世世丛丁丘丞丂丐 且专丟丆七不一且丞, Transform 丈丁丄丞下丌专丁且, List<GameObject> 丌丐丁丏丛世且丑与, 丕万丛三丆世业世与 丅不专丒万上东七与, Transform 丟丙丅与丑丄东丙下) { }

	internal static TemplateEventViewLoader 业丅与三丆丗三一丘(Transform 丛丆丙丅丅丈丅三不) { }

	private void 业三丞丝丕三万世七(丅万丟丂丆丙且一丂 丂一丈七丈丂且丂丑) { }

	internal static void 丛七下世一下且世丘(专世世丛丁丘丞丂丐 且专丟丆七不一且丞, 丟丁丐下东万东丏丗 上不丄三丅万丏下丆, string 丌丕丘丁丅七丆业丈) { }

	internal static void 东世丙下丙丑上万丘(UITexture 丁丘丛丘万东丝丙丏, int 丞一丙丐业不丝丐丟) { }

	internal static string 丝七丐丙丂上丈丏东(string 丆上业丝丐丆七专丗) { }

	[CompilerGenerated]
	internal static void 丝业丌世丛下丛丝东(Action<专世世丛丁丘丞丂丐, 丕万丛三丆世业世与> 丁丗世下七丒丑丏丒) { }

	internal static bool 丞丕丌三丛丄丁丗七(专世世丛丁丘丞丂丐 且专丟丆七不一且丞, long 下丛丟三不上丘丑丒) { }

	internal static bool 丞丕丌三丛丄丁丗七(丅万东专且专丅丛丗 丙丈三丘丄与丙丁东, long 下丛丟三不上丘丑丒, long 专东丁丛丝丘世丟丅) { }

	[CompilerGenerated]
	internal static void 丞丟丈万且专丗丟丐(Action 丁丗世下七丒丑丏丒) { }

	internal static 丕万丛三丆世业世与 丟丙丒丆丑丒丅丛丐(专世世丛丁丘丞丂丐 且专丟丆七不一且丞) { }

}
