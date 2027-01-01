//Type is in global namespace

internal class BaseProgressView : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<BaseProgressCellView, bool> <>9__68_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool 丂三丟一丅不丂丛丑(BaseProgressCellView x) { }

	}

	[CompilerGenerated]
	private sealed class 丅丒丞丐东丅专且万 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BaseProgressView <>4__this; //Field offset: 0x20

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
		public 丅丒丞丐东丅专且万(int <>1__state) { }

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
	private sealed class 丏世不七丁业丝丝丁 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 与专丙七东且丞丐东 progress; //Field offset: 0x20
		public BaseProgressView <>4__this; //Field offset: 0x28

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
		public 丏世不七丁业丝丝丁(int <>1__state) { }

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
	private static Action<与专丙七东且丞丐东> 丐丛丈万丁丁丐世东; //Field offset: 0x0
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
	protected List<GameObject> enableIfLockedByPreviousProgress; //Field offset: 0xE0
	[SerializeField]
	private SimpleBunner buyOffersView; //Field offset: 0xE8
	[SerializeField]
	private SimpleBunner buyPremiumView; //Field offset: 0xF0
	[SerializeField]
	private SimpleBunner getBanner; //Field offset: 0xF8
	protected bool 专丁丗丒与一丙丞三; //Field offset: 0x100
	protected BaseProgressCellView 丄丐丞上丈丌丏丛专; //Field offset: 0x108
	protected 与专丙七东且丞丐东 且与东丝不丅与七丝; //Field offset: 0x110
	private List<TemplateEventProgressViewComonentBase> 丘丁丘且且丛三丂上; //Field offset: 0x118
	protected List<BaseProgressCellView> 丕丝丒与丒三万三且; //Field offset: 0x120
	private bool 上丟丟丈丆丐丌丐丐; //Field offset: 0x128
	private bool 丛丂丛下丕丗丌东七; //Field offset: 0x129
	private Coroutine 丏丟与丝丅丐丅丌世; //Field offset: 0x130

	internal static event Action<与专丙七东且丞丐东> 丐丛丈万丁丁丐世东
	{
		[CompilerGenerated]
		 add { } //Length: 215
		[CompilerGenerated]
		 remove { } //Length: 215
	}

	internal List<TemplateEventProgressViewComonentBase> 一丕丄东上丛丁丁下
	{
		 get { } //Length: 8
	}

	internal IReadOnlyList<BaseProgressCellView> 丁丘丅丕丒丙东丛下
	{
		 get { } //Length: 8
	}

	internal 与专丙七东且丞丐东 七丝丑丟与丂上丘世
	{
		 get { } //Length: 8
	}

	internal bool 丆下丁丌七丏丒上丌
	{
		 get { } //Length: 8
	}

	internal string 万丁下世与丌丛丐丅
	{
		 get { } //Length: 83
	}

	internal SimpleBunner 万丏万不丝专丛丞丕
	{
		 get { } //Length: 8
	}

	protected TemplateEventNotEnoughCurrencyView 丐丙丈丂东丆一丘丘
	{
		 get { } //Length: 150
	}

	protected bool 专且丄一丛丐上且丞
	{
		 get { } //Length: 185
	}

	internal BaseProgressCellView 世丞丐一万业丕世一
	{
		 get { } //Length: 8
	}

	public BaseProgressView() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public void U_GetTransitionAndMove() { }

	internal static bool 一丁丂一与丄业业丐(丒丒下东上业丄丌不 丌专一丞专世业且万) { }

	protected TemplateEventNotEnoughCurrencyView 一万专丝世下丏且丝() { }

	private void 丁与不丌丞东丆丅丏(专世世丛丁丘丞丂丐 丂丞丁万万世丅业丙) { }

	protected virtual void 丄丅丑丒丝世下丏丌() { }

	protected virtual void 丅丙丘丙丆三上丏丐() { }

	internal virtual void 丅丞与业世七丂万丂(与专丙七东且丞丐东 丝业丙丁丗丄丕丄丏) { }

	internal virtual void 丆一专丝丒丗丄世一() { }

	internal string 丆丆丄丝丟丗丝丏丅() { }

	internal IReadOnlyList<BaseProgressCellView> 丆万上丙丅七业与丗() { }

	private void 丆上丆丘丅专丈丌丂(与专丙七东且丞丐东 丝业丙丁丗丄丕丄丏) { }

	protected virtual void 丆业丆丛且丄东丛丑() { }

	internal bool 三丂丐丄一七丝丂丆() { }

	[IteratorStateMachine(typeof(丏世不七丁业丝丝丁))]
	private IEnumerator 三万丅七丙丄丝丐万(与专丙七东且丞丐东 丝业丙丁丗丄丕丄丏) { }

	protected virtual void 三丙丁丟七丘不世丆() { }

	internal virtual bool 三东丈丙丘丘世丝丘() { }

	private void 上丌丐专专专业丗丟() { }

	private void 上丙丝下丘丁丞丄与() { }

	private void 丌丒东丘丞丘丘万丞(BaseProgressCellView 且与专上丈万一丛丅) { }

	protected void 与丝下丑丒东丌世丕() { }

	[CompilerGenerated]
	internal static void 丑上丙上业业丘万丑(Action<与专丙七东且丞丐东> 丁丗世下七丒丑丏丒) { }

	internal bool 丑世丁丒丗上丞丝丂(BaseProgressCellView 且与专上丈万一丛丅) { }

	[CompilerGenerated]
	internal static void 丗一丒东丘且七丅丌(Action<与专丙七东且丞丐东> 丁丗世下七丒丑丏丒) { }

	internal List<TemplateEventProgressViewComonentBase> 丗丈与丁世专丟丈丑() { }

	protected virtual void 丗丕不丘丌丗丙丈不() { }

	private void 丕七丘丏丁丅七丟丏(BaseProgressCellView 且与专上丈万一丛丅) { }

	protected void 丕七丘丏丁丅七丟丏() { }

	internal 与专丙七东且丞丐东 世东丑丗东丐下丂丘() { }

	internal SimpleBunner 丘丆丞丗丒下七不下() { }

	private void 丙与世七业丁专不丙(与专丙七东且丞丐东 丝业丙丁丗丄丕丄丏) { }

	[IteratorStateMachine(typeof(丅丒丞丐东丅专且万))]
	private IEnumerator 丙丐世专且丑业丁丅() { }

	private void 业丁丅七业丘丕上丁(与专丙七东且丞丐东 丝业丙丁丗丄丕丄丏) { }

	internal BaseProgressCellView 业专丏丁丝且丕丐丙() { }

	private void 东丏与丘丛丝丌七东(与专丙七东且丞丐东 丝业丙丁丗丄丕丄丏) { }

	protected bool 丝丆业上丈丙世且东() { }

	protected virtual List<丘丟丏业丝丁且丂万> 丝上丟万丕七丗下丆() { }

	private void 丞上上丆万与下丑七(专丟七世丞丙丈不丐 丛东不丘丆丘丛丒丑 = null) { }

	private void 丞上上丆万与下丑七(丅万丟丂丆丙且一丂 且丙上七世丐万且丂) { }

}
