namespace Rilisoft;

internal abstract class GameEventOpenChestBase : BannerWindowWithBack
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丑七丙不丈丑丈丂丑, bool> <>9__40_0; //Field offset: 0x8
		public static Func<int, 丈丒丐丆丐丑丏丐丘, bool> <>9__44_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 一丄与丛丌东一丛丗(丑七丙不丈丑丈丂丑 c) { }

		internal bool 一丅专与一丝七丆世(int chestId, 丈丒丐丆丐丑丏丐丘 type) { }

	}

	[CompilerGenerated]
	private sealed class 丏丂东丈丂丟世丙丛 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventOpenChestBase <>4__this; //Field offset: 0x20
		private DroppedItemData <reward>5__2; //Field offset: 0x28
		private GameEventItemContainer <container>5__3; //Field offset: 0x30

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
		public 丏丂东丈丂丟世丙丛(int <>1__state) { }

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
	private sealed class 业丐丌丘下丝丟不丝
	{
		public GameEventOpenChestBase <>4__this; //Field offset: 0x10
		public 丁不一丒丂丗丆东丂 gameEvent; //Field offset: 0x18
		public 丑七丙不丈丑丈丂丑 chest; //Field offset: 0x20
		public Action endlessScrollEndAction; //Field offset: 0x28
		public 丕万丑丗丏丟万东丟 spinPrice; //Field offset: 0x30

		public 业丐丌丘下丝丟不丝() { }

		internal void 与世三丈且丂万丕丁(丞丆丞三丕七丁丁与 result) { }

	}

	[CompilerGenerated]
	private static Action 世业不万丂上与专丒; //Field offset: 0x0
	internal static BannerWindowType 与下丏三丘与一三丛; //Field offset: 0x8
	internal static int 丑丄丟丂丝丛下一三; //Field offset: 0xC
	[SerializeField]
	private ThreeChestsGameEventView _spinView; //Field offset: 0x1A8
	[SerializeField]
	private GEGuiObjectApplyer _chestApplyer; //Field offset: 0x1B0
	[SerializeField]
	private TextGroup _chestName; //Field offset: 0x1B8
	private GameEventRewardView 丙七丆丙专东业七丞; //Field offset: 0x1C0
	[CompilerGenerated]
	private 丁不一丒丂丗丆东丂 <世丐丗丁丛一下丝上>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	private 丑七丙不丈丑丈丂丑 <下丌七丅丟丂丆丛丈>k__BackingField; //Field offset: 0x1D0
	private bool 不丗丁丐七丘丏丕下; //Field offset: 0x1D8
	private bool 丞与丈专与丌丞丕世; //Field offset: 0x1D9
	private bool 丑七下丛丕七与且丕; //Field offset: 0x1DA
	private bool 丝丘与东丂世丑丒不; //Field offset: 0x1DB
	private bool 丕业丘业丘丌丁世专; //Field offset: 0x1DC
	private bool 丟丟不丒专丄丄丞丅; //Field offset: 0x1DD
	private bool 丙丑下七丕丄世七业; //Field offset: 0x1DE
	private bool 丅丘且七三丝丁丙七; //Field offset: 0x1DF
	private Color 丑丛下丂丄丐专丅丟; //Field offset: 0x1E0
	private bool 三东丄丌丈专丈一东; //Field offset: 0x1F0
	protected Nullable<float> 一且不丗一下丐丙东; //Field offset: 0x1F4
	private Coroutine 丐丁万世丏下三东丕; //Field offset: 0x200

	internal static event Action 世业不万丂上与专丒
	{
		[CompilerGenerated]
		 add { } //Length: 238
		[CompilerGenerated]
		 remove { } //Length: 238
	}

	internal static bool 丁丒丑丄业七丅丅丝
	{
		 get { } //Length: 82
	}

	internal 丑七丙不丈丑丈丂丑 丂丅下丏丞丁且丆丘
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal 丁不一丒丂丗丆东丂 丄一万三不东丒丂东
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal static bool 三丆丝丏上丆丐且不
	{
		 get { } //Length: 559
	}

	protected bool 世丆丑丈不丝三业丙
	{
		 get { } //Length: 12
	}

	private static GameEventOpenChestBase() { }

	protected GameEventOpenChestBase() { }

	public override void Back() { }

	public override void Hide() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public override void Show() { }

	internal static Nullable<丈丒丐丆丐丑丏丐丘> 丂丏丕丟业丄丈一丘(int 丕且丑丂丟丆丒丞七, Func<int, 丈丒丐丆丐丑丏丐丘, bool> 丒丌丄七丏丒丅丙丘) { }

	protected virtual void 七万丒丈与丗丅不上() { }

	private void 丄丐一丞且丆丝丌丛() { }

	[CompilerGenerated]
	private void 丅丁丈万三丛丞专丗(丑七丙不丈丑丈丂丑 丁丗世下七丒丑丏丒) { }

	private void 丅丟丆丈丛丒上丛三() { }

	protected virtual void 丆丕丏丟丁与一世丟(bool 丞丗丏专丕与专丂丞) { }

	[CompilerGenerated]
	internal 丁不一丒丂丗丆东丂 万丛丂七丟七一丏丂() { }

	[CompilerGenerated]
	internal static void 不与上一万丏丝下丞(Action 丁丗世下七丒丑丏丒) { }

	internal static bool 与与世丗丘与东丂业() { }

	[IteratorStateMachine(typeof(丏丂东丈丂丟世丙丛))]
	private IEnumerator 与且万上丂万丌丂与() { }

	private void 与丟丞不丝丅且丌丒() { }

	protected bool 丏丝丆丘丈丛丅丐世() { }

	private void 专七上丄一三一丑丒() { }

	protected abstract void 专与一丙丁丟与丏丑() { }

	private void 丗世与丅东丕丆丟丁() { }

	private void 丘东丟丆丘丌下丈丘() { }

	protected virtual void 丙丕丛丒丙丐下丆丝() { }

	[CompilerGenerated]
	internal static void 业丛丐丞丂丑一丘丘(Action 丁丗世下七丒丑丏丒) { }

	internal static void 丛丅丅下丆丐丆业丆(BankBannersHolder 丐业业丝丈不丛丘丏, int 丕且丑丂丟丆丒丞七, BannerWindowType 丆丈丛丈丛丌丘丄下, 七业丗且不三丒世上 七丗丒与万丛丞丟丝 = null, Action<BannerWindow> 丌东丑丑万且业七丘 = null, Action 丅与丄丛丆一三丟丟 = null) { }

	internal static void 丛丅丅下丆丐丆业丆(int 丕且丑丂丟丆丒丞七, BannerWindowType 丆丈丛丈丛丌丘丄下) { }

	internal static bool 丛与业下丁不世丂丆() { }

	[CompilerGenerated]
	internal 丑七丙不丈丑丈丂丑 东丅三丝下丒丞丂丟() { }

	private void 丝专丁业世丂丅丒世() { }

	[CompilerGenerated]
	private void 丞丕万下丅丘丐一东(丁不一丒丂丗丆东丂 丁丗世下七丒丑丏丒) { }

}
