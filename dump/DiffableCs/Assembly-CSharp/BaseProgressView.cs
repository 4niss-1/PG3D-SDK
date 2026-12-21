//Type is in global namespace

internal class BaseProgressView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<BaseProgressCellView, Boolean> <>9__60_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丕万丁不丗专东且与(BaseProgressCellView x) { }

	}

	[CompilerGenerated]
	private sealed class 业万丐丄东丝丈丗且 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BaseProgressView <>4__this; //Field offset: 0x20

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
		public 业万丐丄东丝丈丗且(int <>1__state) { }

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
	private static Action<丌丞丂丕丘丌万不丆> 丐丌丌丘丂上万业丏; //Field offset: 0x0
	[SerializeField]
	protected bool randomizeCells; //Field offset: 0x50
	[SerializeField]
	protected MiniPoolMonoBehaviour cellsPool; //Field offset: 0x58
	[SerializeField]
	protected Transform cellsHolder; //Field offset: 0x60
	[SerializeField]
	protected WidgetLayout cellsLayout; //Field offset: 0x68
	[SerializeField]
	protected UIGrid cellsGrid; //Field offset: 0x70
	[SerializeField]
	protected ProgressAllCollectedBanner progressAllCollectedBanner; //Field offset: 0x78
	[SerializeField]
	protected ProgressLastCollectedBanner progressLastCollectedBanner; //Field offset: 0x80
	[SerializeField]
	protected ProgressCompletedBanner progressCompletedBanner; //Field offset: 0x88
	[SerializeField]
	protected ItemListFromInventoryUI progressCurrencyListUI; //Field offset: 0x90
	[SerializeField]
	protected List<GameObject> enableIfAllCollected; //Field offset: 0x98
	[SerializeField]
	protected List<GameObject> disableIfAllCollected; //Field offset: 0xA0
	[SerializeField]
	protected List<GameObject> enableIfCompleted; //Field offset: 0xA8
	[SerializeField]
	protected List<GameObject> disableIfCompleted; //Field offset: 0xB0
	[SerializeField]
	protected List<GameObject> enableIfAllOpened; //Field offset: 0xB8
	[SerializeField]
	protected List<GameObject> disableIfAllOpened; //Field offset: 0xC0
	[FormerlySerializedAs("enableIfAnyCellAvailable")]
	[SerializeField]
	protected List<GameObject> enableIfAnyCellAvailableReward; //Field offset: 0xC8
	[SerializeField]
	protected List<GameObject> enableIfProgressLocked; //Field offset: 0xD0
	[SerializeField]
	protected List<GameObject> disableIfProgressLocked; //Field offset: 0xD8
	[SerializeField]
	private SimpleBunner buyOffersView; //Field offset: 0xE0
	[SerializeField]
	private SimpleBunner buyPremiumView; //Field offset: 0xE8
	[SerializeField]
	private SimpleBunner getBanner; //Field offset: 0xF0
	protected bool 丆丆丕七丅丞丙与下; //Field offset: 0xF8
	protected BaseProgressCellView 丛丏丅丏丆丞丌丗东; //Field offset: 0x100
	protected 丌丞丂丕丘丌万不丆 丝丝七丅东丆下丛丗; //Field offset: 0x108
	private List<TemplateEventProgressViewComonentBase> 东三与不丒下丁下丒; //Field offset: 0x110
	protected List<BaseProgressCellView> 世不丏丝丟且丗下下; //Field offset: 0x118
	private bool 丁丈丑且东丕丝专丐; //Field offset: 0x120
	private Coroutine 丙丐丁专丙丘丑下专; //Field offset: 0x128

	internal static event Action<丌丞丂丕丘丌万不丆> 丐丌丌丘丂上万业丏
	{
		[CompilerGenerated]
		internal add { } //Length: 215
		[CompilerGenerated]
		internal remove { } //Length: 215
	}

	internal 丌丞丂丕丘丌万不丆 丌丑与丆不丄丂丕万
	{
		internal get { } //Length: 8
	}

	internal List<TemplateEventProgressViewComonentBase> 丐与丄丆世七丄丝丂
	{
		internal get { } //Length: 8
	}

	internal bool 丑专丒丝东丈下丞业
	{
		internal get { } //Length: 8
	}

	internal IReadOnlyList<BaseProgressCellView> 丗丅丗丌丙七丒丒与
	{
		internal get { } //Length: 8
	}

	internal SimpleBunner 丗世不丑丕万与丑一
	{
		internal get { } //Length: 8
	}

	internal BaseProgressCellView 且丈丆一下丑丁与丕
	{
		internal get { } //Length: 8
	}

	protected bool 世下上东一丞丟三丌
	{
		 get { } //Length: 185
	}

	internal string 业丙丐丛东丅不丌且
	{
		internal get { } //Length: 83
	}

	public BaseProgressView() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public void U_GetTransitionAndMove() { }

	protected void 一丏丄丝丒丛丂丂丂() { }

	private void 一丏丄丝丒丛丂丂丂(BaseProgressCellView 丁专丂下丁丆七与上) { }

	private void 一丟丄不丁丞丏且丑(BaseProgressCellView 丁专丂下丁丆七与上) { }

	[CompilerGenerated]
	internal static void 七丝丈丌丕丕丙丗丕(Action<丌丞丂丕丘丌万不丆> 丒丂丐丘丂三丅丐丕) { }

	private void 丄七丂丝万上万丈业(一丄与丒丐丌丆万丅 丐丏丈上丑丌丟丐专) { }

	internal 丌丞丂丕丘丌万不丆 丄丈专不且丗与一一() { }

	internal BaseProgressCellView 丅丙万丅丐丗丟世丄() { }

	private void 丆业丝与世世与丙七(七丗丛丁丗与三不万 丂丐与丑下丒丁世丆) { }

	private void 丆业丝与世世与丙七(且丒丘丈上下一上丙 丌丈丗丏丕三专丄专 = null) { }

	protected override void 万丈丘丛丕丞与专丘() { }

	[CompilerGenerated]
	internal static void 万丕东丌不且丙不东(Action<丌丞丂丕丘丌万不丆> 丒丂丐丘丂三丅丐丕) { }

	private void 上丆丂丂丐丞三不丏() { }

	internal IReadOnlyList<BaseProgressCellView> 上三东丕丒一丑三丛() { }

	internal string 上丗不丛丘不丕丁丐() { }

	protected override void 丌不丁丏丂丟不丌下() { }

	private void 与丗不一丗丗三丂业(丌丞丂丕丘丌万不丆 丟丁丆丗丆丂丆与丐) { }

	private void 丏丛丆丂不丈七丌丄(丌丞丂丕丘丌万不丆 丟丁丆丗丆丂丆与丐) { }

	private void 丏丞丙丝丘与业下丟(丌丞丂丕丘丌万不丆 丟丁丆丗丆丂丆与丐) { }

	protected override void 丐三丆丅上世丆丑丛() { }

	private void 丐丞业丅世世与丏丏() { }

	[IteratorStateMachine(typeof(业万丐丄东丝丈丗且))]
	private IEnumerator 丑不丅丏丏丝上三丙() { }

	internal override void 丒丝专下专丐丛丛专() { }

	protected override void 丗一丂丈业下专不下() { }

	internal bool 且丌且丏东上一上丗() { }

	internal override void 丘丅业丅不丑丟丗丟(丌丞丂丕丘丌万不丆 丟丁丆丗丆丂丆与丐) { }

	private void 业丈与丕丘丂丟丆丂(丌丞丂丕丘丌万不丆 丟丁丆丗丆丂丆与丐) { }

	protected override List<万丒万丁丙七丅上丐> 东丕丕丕丄丞丞一丈() { }

	internal List<TemplateEventProgressViewComonentBase> 东丘专东丅三丙一一() { }

	internal SimpleBunner 丞专丝丝下且专东七() { }

	protected override void 丟一丈丙丑万上丗丙() { }

	protected bool 丟专丗丐丒丂丅丗丛() { }

}
