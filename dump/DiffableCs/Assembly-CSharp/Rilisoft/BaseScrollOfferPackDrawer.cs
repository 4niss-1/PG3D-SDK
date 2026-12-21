namespace Rilisoft;

public abstract class BaseScrollOfferPackDrawer : BaseOfferPackDrawer, 且丘丌丙万且与丘丘
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<OfferItem, Boolean> <>9__16_0; //Field offset: 0x8
		public static Func<OfferItem, Boolean> <>9__16_1; //Field offset: 0x10
		public static Func<OfferItem, Boolean> <>9__19_0; //Field offset: 0x18
		public static Func<OfferItem, Boolean> <>9__19_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool 专一七丏与丆丒丒丈(OfferItem i) { }

		internal bool 且丁丈业丞丗三丞与(OfferItem i) { }

		internal bool 丛丗丘且上三丛上丁(OfferItem t) { }

		internal bool 丟丘上丙丆上丕专业(OfferItem i) { }

	}

	[CompilerGenerated]
	private sealed class 丈丕丕业丆且丅且丙 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public BaseScrollOfferPackDrawer <>4__this; //Field offset: 0x20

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
		public 丈丕丕业丆且丅且丙(int <>1__state) { }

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

	[SerializeField]
	protected BaseOfferItemCellView _cellItemPrefab; //Field offset: 0x150
	[SerializeField]
	protected UICenterOnChild _centerOnChild; //Field offset: 0x158
	private bool 丛东东丒丛丈业丈七; //Field offset: 0x160
	private float 丒三七丅丈丟丂丞丒; //Field offset: 0x164
	[SerializeField]
	protected UIScrollView _scroll; //Field offset: 0x168
	[SerializeField]
	protected Transform _scrollCenterObject; //Field offset: 0x170
	[SerializeField]
	protected int _scrollVisibleItemsCount; //Field offset: 0x178
	private Color 世且下七丁丄丕丙与; //Field offset: 0x17C
	[SerializeField]
	protected UIWrapContent _wrap; //Field offset: 0x190
	private bool 业丘丆丁丏不丙不专; //Field offset: 0x198

	protected BaseScrollOfferPackDrawer() { }

	protected virtual void Awake() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual bool Show(丗丞丙丟且上丒与丗 丗世丂丒与三丌丝下, BonusData 丘东丂丙下业下丄丏) { }

	protected virtual void Update() { }

	protected abstract void 一丄丏三丒丆七上丅(BaseOfferItemCellView 丘丞丏下且丛丒上丈, BaseOfferItemCellView 丟丛上丗三丒丗丘丁) { }

	[IteratorStateMachine(typeof(丈丕丕业丆且丅且丙))]
	private IEnumerator 丂万世东丆丌丝丈万() { }

	protected int 丂万丙万三七丙万丑(BaseOfferItemCellView 丁专丂下丁丆七与上) { }

	protected override void 万丘七丅丛七丕丝丗() { }

	private OfferItem 丈丄且丛丘丈专丒丂() { }

	private void 三上丕业下三丂三三() { }

	private void 丌丂世东丄丂丝丕丏(BaseOfferItemCellView 丁专丂下丁丆七与上) { }

	private GameObject 不丆七丂丂不万上丙() { }

	private BaseOfferItemCellView 丏丛业万七业丗万丂(OfferItem 且且与丂丂丘且丘丗) { }

	protected virtual void 丗丙丂丄上丏万丕与() { }

	private static int 丕丁专丘丁丁丏丆丘(OfferItem 丒不丈业丐丅专丟下, OfferItem 丈与丞丟专丙丐丐丌) { }

	protected override int 丕丅一三丒东与丏不(OfferItem 丒不丈业丐丅专丟下, OfferItem 丈与丞丟专丙丐丐丌) { }

	private BaseOfferItemCellView 丕丌丌不丝一专上丙() { }

	private void 丘丝丄一与万且丙专(BaseOfferItemCellView 丁专丂下丁丆七与上) { }

	private void 东丈丙丄丌三丙丁丁(GameObject 东丂东下丂与下丂与, int 丏丌上三万丑丄丕上, int 丘业丐丞七万一三丅) { }

}
