namespace Rilisoft;

internal abstract class GameEventOpenChestBase : BannerWindowWithBack
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丑一丞丏丁万丁一丟, Boolean> <>9__40_0; //Field offset: 0x8
		public static Func<Int32, 丗七丘丈丞业丕世丏, Boolean> <>9__44_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 七丛丅丅丛丅丏丗且(int chestId, 丗七丘丈丞业丕世丏 type) { }

		internal bool 丏丑三三一丑丈丘丁(丑一丞丏丁万丁一丟 c) { }

	}

	[CompilerGenerated]
	private sealed class 七丝东且不上丌不丏
	{
		public GameEventOpenChestBase <>4__this; //Field offset: 0x10
		public 业丕丆三丁丏丒且丒 gameEvent; //Field offset: 0x18
		public 丑一丞丏丁万丁一丟 chest; //Field offset: 0x20
		public Action endlessScrollEndAction; //Field offset: 0x28
		public 丘东丏不丟七丌一一 spinPrice; //Field offset: 0x30

		public 七丝东且不上丌不丏() { }

		internal void 丘丘专丄下与专丝丛(丑丗丘专丏丕世丛丝 result) { }

	}

	[CompilerGenerated]
	private sealed class 丌丐丕丁丐丛丙丐丄 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventOpenChestBase <>4__this; //Field offset: 0x20
		private DroppedItemData <reward>5__2; //Field offset: 0x28
		private GameEventItemContainer <container>5__3; //Field offset: 0x30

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
		public 丌丐丕丁丐丛丙丐丄(int <>1__state) { }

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
	private static Action 丙丝七丁不丏丞东业; //Field offset: 0x0
	internal static BannerWindowType 丝东专丑丗世专丐东; //Field offset: 0x8
	internal static int 三丅丏东丆丏上与不; //Field offset: 0xC
	[SerializeField]
	private ThreeChestsGameEventView _spinView; //Field offset: 0x1A8
	[SerializeField]
	private GEGuiObjectApplyer _chestApplyer; //Field offset: 0x1B0
	[SerializeField]
	private TextGroup _chestName; //Field offset: 0x1B8
	private GameEventRewardView 丂与且丈丞一丘业丏; //Field offset: 0x1C0
	[CompilerGenerated]
	private 业丕丆三丁丏丒且丒 <丏丐丙专丘丂上丒万>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	private 丑一丞丏丁万丁一丟 <丗丝万丑丟丁丝丂世>k__BackingField; //Field offset: 0x1D0
	private bool 丒且丆七与丑丈丂丏; //Field offset: 0x1D8
	private bool 丆下丟丟丑世与下丆; //Field offset: 0x1D9
	private bool 三三三东一丙丕丗丆; //Field offset: 0x1DA
	private bool 丑与丟丝业丈与丁万; //Field offset: 0x1DB
	private bool 丆丏丕丆丂丌下丒丑; //Field offset: 0x1DC
	private bool 与丆丈丒丂丄上七专; //Field offset: 0x1DD
	private bool 丟丐丞丑丕东丙丆丁; //Field offset: 0x1DE
	private bool 下丁下丁七丁七丐上; //Field offset: 0x1DF
	private Color 丘不丞且与丝一一三; //Field offset: 0x1E0
	private bool 专丂七丏丄丌丝丄丅; //Field offset: 0x1F0
	protected Nullable<Single> 一丗丏丌丌世下一丕; //Field offset: 0x1F4
	private Coroutine 丂丏丄丐丒上丂丏一; //Field offset: 0x200

	internal static event Action 丙丝七丁不丏丞东业
	{
		[CompilerGenerated]
		internal add { } //Length: 238
		[CompilerGenerated]
		internal remove { } //Length: 238
	}

	internal static bool 丁丏七世丑丝一丕七
	{
		internal get { } //Length: 82
	}

	internal 丑一丞丏丁万丁一丟 丐专丐丟下丞丈世丘
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	protected bool 专一万三万上一不丕
	{
		 get { } //Length: 12
	}

	internal static bool 且丅世东下丅东丙业
	{
		internal get { } //Length: 559
	}

	internal 业丕丆三丁丏丒且丒 业三下丁不丌丏且东
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	private static GameEventOpenChestBase() { }

	protected GameEventOpenChestBase() { }

	public virtual void Back() { }

	public virtual void Hide() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual void Show() { }

	private void 丁丐下专丄上东丅丕() { }

	[IteratorStateMachine(typeof(丌丐丕丁丐丛丙丐丄))]
	private IEnumerator 七下丘七三丞世丄东() { }

	protected override void 丄丁一丒一丅业丝丒() { }

	private void 丆丌且不三一丌丗丅() { }

	internal static void 下丘丕万丕丒丁丏三(int 万上业丂丘下业丝专, BannerWindowType 丁丝丟丑丆丆丟七七) { }

	internal static void 下丘丕万丕丒丁丏三(BankBannersHolder 丘与与丌丕一丙丂且, int 万上业丂丘下业丝专, BannerWindowType 丁丝丟丑丆丆丟七七, 丒且丅丗与东丏且丁 东丟上与上丝丛丒丟 = null, Action<BannerWindow> 丐丕丏万下丒专丘与 = null, Action 七与一一业丒丄丕一 = null) { }

	private void 下东万丗丟丑丄丒专() { }

	internal static bool 丏丂丐世且东上丅丈() { }

	protected override void 丏与丞三丗丄丗东丐() { }

	internal static bool 丏丝丂万专七丌丂三() { }

	protected abstract void 丐下与丑丛丘万丄与() { }

	[CompilerGenerated]
	internal static void 丑丄万丑东世丟丄与(Action 丒丂丐丘丂三丅丐丕) { }

	internal static Nullable<丗七丘丈丞业丕世丏> 丒丌丝丏丞丕丐丟丒(int 万上业丂丘下业丝专, Func<Int32, 丗七丘丈丞业丕世丏, Boolean> 丙业丏七一丘丄专丅) { }

	private void 且万丐丝丁万下不丙() { }

	protected bool 丕丟丐丂专万丏专三() { }

	[CompilerGenerated]
	internal 丑一丞丏丁万丁一丟 世与丒丐丘丛不东丂() { }

	private void 世丞丌丑丂丁丁丄三() { }

	[CompilerGenerated]
	internal static void 丘丂东丏七专丈上东(Action 丒丂丐丘丂三丅丐丕) { }

	private void 丘丑丙丈丅世丂专丞() { }

	protected override void 业世丐丝三丐与丙世(bool 上丗丕丗丞丛丒且世) { }

	[CompilerGenerated]
	internal 业丕丆三丁丏丒且丒 丝丏丏丟丟丂丆丂丂() { }

	[CompilerGenerated]
	private void 丝丛万一一专丛丐一(业丕丆三丁丏丒且丒 丒丂丐丘丂三丅丐丕) { }

	private void 丞丛一业丌且丕业丏() { }

	[CompilerGenerated]
	private void 丟丈丏不下丟丗业丒(丑一丞丏丁万丁一丟 丒丂丐丘丂三丅丐丕) { }

}
