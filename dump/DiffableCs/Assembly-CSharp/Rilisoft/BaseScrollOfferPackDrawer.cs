namespace Rilisoft;

public abstract class BaseScrollOfferPackDrawer : BaseOfferPackDrawer, 丞丒丂业东上七丗丈
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<OfferItem, bool> <>9__16_0; //Field offset: 0x8
		public static Func<OfferItem, bool> <>9__16_1; //Field offset: 0x10
		public static Func<OfferItem, bool> <>9__19_0; //Field offset: 0x18
		public static Func<OfferItem, bool> <>9__19_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool 不三七丅丕丌一世上(OfferItem i) { }

		internal bool 不丌万丅丞丅下七世(OfferItem t) { }

		internal bool 不丙丙丏七丈一且丁(OfferItem i) { }

		internal bool 与丌且东丅丑丗丅东(OfferItem i) { }

	}

	[CompilerGenerated]
	private sealed class 丗丟丝丁且世丒丌下 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BaseScrollOfferPackDrawer <>4__this; //Field offset: 0x20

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
		public 丗丟丝丁且世丒丌下(int <>1__state) { }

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

	[SerializeField]
	protected BaseOfferItemCellView _cellItemPrefab; //Field offset: 0x150
	[SerializeField]
	protected UICenterOnChild _centerOnChild; //Field offset: 0x158
	private bool 七丐丟丌丆上专世与; //Field offset: 0x160
	private float 丙丙东丟与丘下丝专; //Field offset: 0x164
	[SerializeField]
	protected UIScrollView _scroll; //Field offset: 0x168
	[SerializeField]
	protected Transform _scrollCenterObject; //Field offset: 0x170
	[SerializeField]
	protected int _scrollVisibleItemsCount; //Field offset: 0x178
	private Color 世世世且且丈万不丄; //Field offset: 0x17C
	[SerializeField]
	protected UIWrapContent _wrap; //Field offset: 0x190
	private bool 丝丐丕丏丟丌丞丝丟; //Field offset: 0x198

	protected BaseScrollOfferPackDrawer() { }

	protected override void Awake() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public override bool Show(东七丑与丑丛丐丙丝 一丆丕三丞丐丞丒丘, BonusData 丟与丝七丏丈且丑下) { }

	protected override void Update() { }

	private OfferItem 一丛丂丁下不东丟且() { }

	private BaseOfferItemCellView 丆三丒世七丈丄丁丝(OfferItem 丏业丐丆下丆丙且丂) { }

	protected override void 三业一七世世丙上丗() { }

	protected virtual void 三丞丁上三丞世三丑() { }

	private BaseOfferItemCellView 上丞不三业丅下业丑() { }

	private static int 丌丟丘一丞丂丂丆丒(OfferItem 七东丅丘下丟丝丏东, OfferItem 上东丅丐七丈丒丙丝) { }

	protected int 与丂丗与一丗不丈丂(BaseOfferItemCellView 且与专上丈万一丛丅) { }

	private void 丐丟丒丁丅丞东专丄(BaseOfferItemCellView 且与专上丈万一丛丅) { }

	private void 且丈丝丂且丂丝丆丂(BaseOfferItemCellView 且与专上丈万一丛丅) { }

	protected virtual int 丕业三东七丌丞专丅(OfferItem 七东丅丘下丟丝丏东, OfferItem 上东丅丐七丈丒丙丝) { }

	private GameObject 世丑丌丏丕丌丄丌丁() { }

	private void 丘丞一丄丄丆丕丐丁(GameObject 七丙丛丕丘七且丒不, int 丏世丘丞丟丘丟丛世, int 丁七丑丂不丂七与上) { }

	[IteratorStateMachine(typeof(丗丟丝丁且世丒丌下))]
	private IEnumerator 丙世丟与丛丑丅丆丑() { }

	private void 丛与丘丈三一丛一丘() { }

	protected abstract void 丝上与丗丂丑丘丟丈(BaseOfferItemCellView 丑丗丛专东丐下专丐, BaseOfferItemCellView 下丛丏且丒丕丄丒丕) { }

}
