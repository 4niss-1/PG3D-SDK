//Type is in global namespace

internal class WheelRouletteProgressView : BaseProgressView
{
	internal class ViewSettings
	{
		[SerializeField]
		internal int cellsCount; //Field offset: 0x10
		[SerializeField]
		internal GameObject background; //Field offset: 0x18
		[SerializeField]
		internal List<BaseProgressCellView> cellViews; //Field offset: 0x20

		public ViewSettings() { }

	}

	[CompilerGenerated]
	private sealed class 七丗上丕丐不丝丘丕 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WheelRouletteProgressView <>4__this; //Field offset: 0x20
		public 丟万丐下上下丙丐一 spinResultData; //Field offset: 0x28
		private Enumerator<丘丟丏业丝丁且丂万> <>7__wrap1; //Field offset: 0x40
		private WheelProgressCellView <resultCellView>5__3; //Field offset: 0x58
		private Enumerator<WheelProgressCellView> <>7__wrap3; //Field offset: 0x60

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
		public 七丗上丕丐不丝丘丕(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

		private void 丝丁下丗东丅丆业丘() { }

		private void 丟丁丆丌丈丌丟丞丙() { }

	}

	[CompilerGenerated]
	private sealed class 三丄上丄丈世丟丟丝
	{
		public 丘丟丏业丝丁且丂万 resultCell; //Field offset: 0x10

		public 三丄上丄丈世丟丟丝() { }

		internal bool 丅丝下丗丁下东丛丒(WheelProgressCellView x) { }

	}

	[CompilerGenerated]
	private sealed class 丛世三世丘丁丄三丞 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WheelRouletteProgressView <>4__this; //Field offset: 0x20
		public 丟万丐下上下丙丐一 spinResultData; //Field offset: 0x28
		private 丙与万丁下丏丕专七 <serverRoll>5__2; //Field offset: 0x40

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
		public 丛世三世丘丁丄三丞(int <>1__state) { }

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

	private static readonly HashSet<int> 业丒专与丒且丅一丗; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<int> 东东丕丝与丆世业业; //Field offset: 0x8
	[SerializeField]
	private List<GameObject> disableIfSpin; //Field offset: 0x138
	[SerializeField]
	private List<GameObject> enableIfSpin; //Field offset: 0x140
	[SerializeField]
	private MessageBannerView messageBannerView; //Field offset: 0x148
	[SerializeField]
	private List<InventoryItemView> spinPrice; //Field offset: 0x150
	[SerializeField]
	private List<WheelProgressCellView> allCellViews; //Field offset: 0x158
	[SerializeField]
	private GameObject blockPanel; //Field offset: 0x160
	[SerializeField]
	private List<ViewSettings> viewSettingsList; //Field offset: 0x168
	[SerializeField]
	private AdsUniversalView adsView; //Field offset: 0x170
	[SerializeField]
	protected float spinPassAnimationTime; //Field offset: 0x178
	[SerializeField]
	protected float spinResultAnimationTime; //Field offset: 0x17C
	[SerializeField]
	protected AudioSource spinLoopSource; //Field offset: 0x180
	[SerializeField]
	protected AudioClip dropClip; //Field offset: 0x188
	[SerializeField]
	private TemplateEventExchangeWindow templateEventExchangeWindow; //Field offset: 0x190
	private ReusableRewardedVideo 三丌丌丗丕一丐丟专; //Field offset: 0x198
	private 世丕丐世丙专丁世丘 七业丄丒与七丕丗丗; //Field offset: 0x1A0
	protected List<WheelProgressCellView> 丛丐丐丆且丂丏丐业; //Field offset: 0x1A8
	private int 丞专七与七七丞丗丂; //Field offset: 0x1B0
	private IDisposable 丏上七万与丒丄丂丌; //Field offset: 0x1B8
	private Coroutine 下丘世丞丄丂丄丞丈; //Field offset: 0x1C0
	private 丙与万丁下丏丕专七 丞万万世上不丆七东; //Field offset: 0x1C8

	internal static event Action<int> 东东丕丝与丆世业业
	{
		[CompilerGenerated]
		 add { } //Length: 261
		[CompilerGenerated]
		 remove { } //Length: 261
	}

	internal 世丕丐世丙专丁世丘 丌丒丐丘与三上万上
	{
		 get { } //Length: 8
	}

	internal ReusableRewardedVideo 东万丘下万丆专丙丛
	{
		 get { } //Length: 384
	}

	private static WheelRouletteProgressView() { }

	public WheelRouletteProgressView() { }

	protected override void OnDisable() { }

	public void U_SpinPaid() { }

	private void 一三丞下丘丄世丙丂(int 丘丙丝与专丆东丞丘) { }

	[CompilerGenerated]
	internal static void 一丐一丈与丏丟丟丅(Action<int> 丁丗世下七丒丑丏丒) { }

	protected void 丅万丝世与丂丆业且() { }

	internal override void 丅丞与业世七丂万丂(与专丙七东且丞丐东 丝业丙丁丗丄丕丄丏) { }

	internal override void 丆一专丝丒丗丄世一() { }

	protected override void 三丙丁丟七丘不世丆() { }

	private void 丌丈三丝世丅七丙下() { }

	internal 世丕丐世丙专丁世丘 丌丏万万下丞七丗丁() { }

	[IteratorStateMachine(typeof(七丗上丕丐不丝丘丕))]
	protected virtual IEnumerator 不七上丞业丛三丕丈(丟万丐下上下丙丐一 丟丕三丅丄丒丅东一) { }

	private void 不且丝丙万丈与上七() { }

	private void 与不丙上丄丄丛上上(丟万丐下上下丙丐一 丟丕三丅丄丒丅东一) { }

	private void 与丛且丌三七丈丅丐() { }

	internal ReusableRewardedVideo 与东丛下丞丆三且七() { }

	internal static void 丗丛丅丙且东与丅业(int 丏不万丌万丄丁世万, bool 丛丅丞丛丈丄丐丂丗) { }

	private void 丗东专丈丘丝丑万三() { }

	[CompilerGenerated]
	private bool 丘丘且下丙丗丞三丟(ViewSettings 丈丘专丁丒万丄丒丝) { }

	private void 丘丟丐东丛丄丝与丛() { }

	[CompilerGenerated]
	private void 丙业丝丏丞丒丙丆丒(InventoryItemView 丈丘专丁丒万丄丒丝) { }

	internal static bool 丛与三三下丛且丈业(int 丏不万丌万丄丁世万) { }

	[CompilerGenerated]
	private void 东且丏丞东丐丐丄丏(InventoryItemView 丈丘专丁丒万丄丒丝) { }

	[CompilerGenerated]
	internal static void 丝业丄下丒不下与不(Action<int> 丁丗世下七丒丑丏丒) { }

	[IteratorStateMachine(typeof(丛世三世丘丁丄三丞))]
	private IEnumerator 丟且丄丅丌丐丄丟丅(丟万丐下上下丙丐一 丟丕三丅丄丒丅东一) { }

}
