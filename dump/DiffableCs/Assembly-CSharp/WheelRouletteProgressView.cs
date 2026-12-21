//Type is in global namespace

internal class WheelRouletteProgressView : BaseProgressView
{
	public class ViewSettings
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
	private sealed class 与丝丕丙丛且丐丟三 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WheelRouletteProgressView <>4__this; //Field offset: 0x20
		public 东且世丕世东与丁丐 spinResultData; //Field offset: 0x28
		private Enumerator<万丒万丁丙七丅上丐> <>7__wrap1; //Field offset: 0x40
		private WheelProgressCellView <resultCellView>5__3; //Field offset: 0x58
		private Enumerator<WheelProgressCellView> <>7__wrap3; //Field offset: 0x60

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
		public 与丝丕丙丛且丐丟三(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 业丅七丒丏且丅丑上() { }

		private void 业丝一丆丅丟不东一() { }

	}

	[CompilerGenerated]
	private sealed class 丑一不丗丞丟且丐东 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public WheelRouletteProgressView <>4__this; //Field offset: 0x20
		public 东且世丕世东与丁丐 spinResultData; //Field offset: 0x28
		private 上上一不一丁丆丐七 <serverRoll>5__2; //Field offset: 0x40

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
		public 丑一不丗丞丟且丐东(int <>1__state) { }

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
	private sealed class 丘东上丄丘丄丆丞丐
	{
		public 万丒万丁丙七丅上丐 resultCell; //Field offset: 0x10

		public 丘东上丄丘丄丆丞丐() { }

		internal bool 丞丅专七丏世万业丙(WheelProgressCellView x) { }

	}

	private static readonly HashSet<Int32> 丗与丗丝丗丆丏丕专; //Field offset: 0x0
	[CompilerGenerated]
	private static Action<Int32> 丏丄丙丁丛与业专丑; //Field offset: 0x8
	[SerializeField]
	private List<GameObject> disableIfSpin; //Field offset: 0x130
	[SerializeField]
	private List<GameObject> enableIfSpin; //Field offset: 0x138
	[SerializeField]
	private MessageBannerView messageBannerView; //Field offset: 0x140
	[SerializeField]
	private List<InventoryItemView> spinPrice; //Field offset: 0x148
	[SerializeField]
	private List<WheelProgressCellView> allCellViews; //Field offset: 0x150
	[SerializeField]
	private GameObject blockPanel; //Field offset: 0x158
	[SerializeField]
	private List<ViewSettings> viewSettingsList; //Field offset: 0x160
	[SerializeField]
	private AdsUniversalView adsView; //Field offset: 0x168
	[SerializeField]
	protected float spinPassAnimationTime; //Field offset: 0x170
	[SerializeField]
	protected float spinResultAnimationTime; //Field offset: 0x174
	[SerializeField]
	protected AudioSource spinLoopSource; //Field offset: 0x178
	[SerializeField]
	protected AudioClip dropClip; //Field offset: 0x180
	[SerializeField]
	private TemplateEventExchangeWindow templateEventExchangeWindow; //Field offset: 0x188
	private ReusableRewardedVideo 世丆丘丐丏丐丄丂专; //Field offset: 0x190
	private 丛丝丌丟丆丕且丐一 下丅丁丗丌三丄丕丑; //Field offset: 0x198
	protected List<WheelProgressCellView> 丈世丙东上丆且丆不; //Field offset: 0x1A0
	private int 丐专万丛丟丒丄万一; //Field offset: 0x1A8
	private IDisposable 丗万丗丝与丁丗丄丗; //Field offset: 0x1B0
	private Coroutine 与一丝丝上丏丕一上; //Field offset: 0x1B8
	private 上上一不一丁丆丐七 一丞三三丕丑丌丐不; //Field offset: 0x1C0

	internal static event Action<Int32> 丏丄丙丁丛与业专丑
	{
		[CompilerGenerated]
		internal add { } //Length: 261
		[CompilerGenerated]
		internal remove { } //Length: 261
	}

	internal 丛丝丌丟丆丕且丐一 丁丙与丘丛三丈丄丌
	{
		internal get { } //Length: 8
	}

	internal ReusableRewardedVideo 东丁丞丅三且丆丝东
	{
		internal get { } //Length: 384
	}

	private static WheelRouletteProgressView() { }

	public WheelRouletteProgressView() { }

	protected virtual void OnDisable() { }

	public void U_SpinPaid() { }

	private void 一业七丆下不上丝丌() { }

	[IteratorStateMachine(typeof(丑一不丗丞丟且丐东))]
	private IEnumerator 丁不丆丛世下丞丕业(东且世丕世东与丁丐 丟丈且丅七丗七下七) { }

	internal 丛丝丌丟丆丕且丐一 丁丛丘世上丛丞丂丅() { }

	[CompilerGenerated]
	private void 万丁丅丅丆万丙七七(InventoryItemView 且三业与丅一丐丒丝) { }

	private void 丈丘丗丗且丗丑丁与() { }

	private void 丌丛丌丌七丒丒丏丄(东且世丕世东与丁丐 丟丈且丅七丗七下七) { }

	[CompilerGenerated]
	internal static void 丐一丘且上丄丆丄且(Action<Int32> 丒丂丐丘丂三丅丐丕) { }

	internal ReusableRewardedVideo 丐丅且丅丆丈丏丛且() { }

	protected virtual void 丐三丆丅上世丆丑丛() { }

	[IteratorStateMachine(typeof(与丝丕丙丛且丐丟三))]
	protected override IEnumerator 丑丘丐下丝东专丒不(东且世丕世东与丁丐 丟丈且丅七丗七下七) { }

	internal virtual void 丒丝专下专丐丛丛专() { }

	internal static void 专丅上专丕丝丘丕丑(int 丑上丝丗丘业丂丐丞, bool 七丐丗丆丁不丆且丁) { }

	private void 专丅丒丝丅丐丟丞丗() { }

	[CompilerGenerated]
	private void 专丏世专丂与丙丒丗(InventoryItemView 且三业与丅一丐丒丝) { }

	internal static bool 丗一丈丟与丅丗丆专(int 丑上丝丗丘业丂丐丞) { }

	protected void 丕丈丏与丏丐丂丏上() { }

	[CompilerGenerated]
	internal static void 世丝丂丂丌一丆丂丐(Action<Int32> 丒丂丐丘丂三丅丐丕) { }

	internal virtual void 丘丅业丅不丑丟丗丟(丌丞丂丕丘丌万不丆 丟丁丆丗丆丂丆与丐) { }

	private void 业业与专丆丙与不世() { }

	private void 东丂不丅丝丛丞丌丌() { }

	private void 丝一世七丆与丝丂东(int 世丟下丝万丆丂且与) { }

	[CompilerGenerated]
	private bool 丟丏丏丈丕三不丟专(ViewSettings 且三业与丅一丐丒丝) { }

}
