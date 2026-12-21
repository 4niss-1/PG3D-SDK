namespace Rilisoft;

internal sealed class GameEventSetsViewChestContentTap : GameEventSetsViewBase, 丌丕且丝丕丞丆下丞
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GameEventSetItemView, Vector3> <>9__38_0; //Field offset: 0x8
		public static Action <>9__52_0; //Field offset: 0x10
		public static Action <>9__54_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal void 丆且丌丟丈业丌不丞() { }

		internal Vector3 丗丞丌万丘七三下丁(GameEventSetItemView v) { }

		internal void 业丁丁业不专且丂丝() { }

	}

	private enum 丁丄丈丑丈世七丏三 : int
	{
		None = 0,
		ExcludeChests = 1,
		ReadyForSpin = 2,
		Spin = 3,
		Completed = 4,
	}

	[CompilerGenerated]
	private sealed class 丅上丝业世与东丄丈 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventSetsViewChestContentTap <>4__this; //Field offset: 0x20
		public Action onComplete; //Field offset: 0x28
		private List<GameEventSetItemTwoSidedView> <_views>5__2; //Field offset: 0x30
		private Transform <centerView>5__3; //Field offset: 0x38
		private int <i>5__4; //Field offset: 0x40
		private GameEventSetItemTwoSidedView <view>5__5; //Field offset: 0x48
		private Vector3 <startPos>5__6; //Field offset: 0x50
		private Vector3 <endPos>5__7; //Field offset: 0x5C
		private float <moveElapsed>5__8; //Field offset: 0x68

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
		public 丅上丝业世与东丄丈(int <>1__state) { }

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
	private sealed class 丈丒丗丘丅丁丙丛丛
	{
		public GameEventSetItemView view; //Field offset: 0x10

		public 丈丒丗丘丅丁丙丛丛() { }

		internal bool 且丑一与东丟三丕丌(GameEventItemContainer c) { }

	}

	[CompilerGenerated]
	private sealed class 与丈下丛丐丈下丆专
	{
		public GameEventSetsViewChestContentTap <>4__this; //Field offset: 0x10
		public int toContainer; //Field offset: 0x18
		public Action onViewRewards; //Field offset: 0x20
		public GameEventSetItemView spinToView; //Field offset: 0x28
		public Action onComplete; //Field offset: 0x30

		public 与丈下丛丐丈下丆专() { }

		internal bool 丌七世丆丌丛七丞三(GameEventItemContainer c) { }

		internal void 丏丘丌丑丘三上丘丕() { }

		internal bool 丕与东东丁丒丌不下(GameEventSetItemView v) { }

		internal bool 丘丙丛东丆丅七下丟(GameEventSetItemView v) { }

	}

	[CompilerGenerated]
	private sealed class 丗不业万丏专三丟丞
	{
		public string chestName; //Field offset: 0x10

		public 丗不业万丏专三丟丞() { }

		internal void 丛丅东丟丙丕丅且丄(UILabel l) { }

	}

	[CompilerGenerated]
	private sealed class 丘丂丑七丗丘丞丁丄
	{
		public GameEventSetsViewChestContentTap <>4__this; //Field offset: 0x10
		public 丘东丏不丟七丌一一 resetPrice; //Field offset: 0x18
		public int paidCurrencyValue; //Field offset: 0x20
		public bool free; //Field offset: 0x24

		public 丘丂丑七丗丘丞丁丄() { }

		internal void 丟一世七七下丅万东() { }

	}

	[CompilerGenerated]
	private sealed class 丙丅丌下丏丙丙丞丑 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventSetsViewChestContentTap <>4__this; //Field offset: 0x20
		public GameEventSetItemView view; //Field offset: 0x28
		public Action onComplete; //Field offset: 0x30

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
		public 丙丅丌下丏丙丙丞丑(int <>1__state) { }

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
	private sealed class 业丒万东丈一丅丂丘
	{
		public int containerId; //Field offset: 0x10

		public 业丒万东丈一丅丂丘() { }

		internal bool 七丗万丆上丝东丟丄(GameEventItemContainer c) { }

	}

	[SerializeField]
	private List<UILabel> _chestNameLabels; //Field offset: 0x68
	[SerializeField]
	private UILabel _detailsCountLabel; //Field offset: 0x70
	[SerializeField]
	private GameObject _rollViewsContainer; //Field offset: 0x78
	[SerializeField]
	private PriceView _spinButtonView; //Field offset: 0x80
	[SerializeField]
	private PriceView _resetButtonView; //Field offset: 0x88
	public bool isShuffling; //Field offset: 0x90
	[SerializeField]
	private GameObject _touchBlocker; //Field offset: 0x98
	[SerializeField]
	private GameEventExcludeChestsView _excludeChestsView; //Field offset: 0xA0
	[SerializeField]
	private GameObject _resetExcludesGameObject; //Field offset: 0xA8
	[SerializeField]
	private GameObject _resetChestGameObject; //Field offset: 0xB0
	[SerializeField]
	private GameObject _playerGotNotif; //Field offset: 0xB8
	[SerializeField]
	private GameEventSetsChestCompleteView _chestCompleteView; //Field offset: 0xC0
	[SerializeField]
	private AudioClip _spinClip; //Field offset: 0xC8
	[SerializeField]
	private GameEventMostExpensiveItemsView _mostExpensiveView; //Field offset: 0xD0
	[SerializeField]
	private AudioClip _shuffleToClip; //Field offset: 0xD8
	[SerializeField]
	private AudioClip _shuffleFromClip; //Field offset: 0xE0
	[SerializeField]
	private GameObject _spinButtonNotif; //Field offset: 0xE8
	private 丁丄丈丑丈世七丏三 世不丕丁丟丑且且丅; //Field offset: 0xF0
	private Coroutine 专且与下丝上丞丈丒; //Field offset: 0xF8
	private int 不且丒丌一丌上丂丞; //Field offset: 0x100
	private List<GameEventSetItemView> 丐一丆丆七丞丕丄专; //Field offset: 0x108
	private List<Int32> 丘万丐丞丄丐下不丗; //Field offset: 0x110
	private Coroutine 丆丆丌丌丟丑丁丟丄; //Field offset: 0x118
	private List<Vector3> 不丆丘且丈丗丆丗且; //Field offset: 0x120

	public GameObject 丄一三丌丛丝丆丕丏
	{
		 get { } //Length: 8
	}

	internal virtual string 丅丅丈一上丟业七丞
	{
		internal get { } //Length: 44
	}

	private 丁丄丈丑丈世七丏三 三丄丄丝上丒丐专丄
	{
		private get { } //Length: 7
		private set { } //Length: 35
	}

	public List<GameEventSetItemView> 下下丑丕世丅一专万
	{
		 get { } //Length: 8
	}

	public GameEventSetsChestCompleteView 东与七下丈七且丗七
	{
		 get { } //Length: 8
	}

	public GameObject 丝与丙万七丒业丝业
	{
		 get { } //Length: 8
	}

	public GameEventSetsViewChestContentTap() { }

	public GameEventSetsChestCompleteView get_ChestCompleteView() { }

	public GameObject get_ResetChestGameObject() { }

	public GameObject get_ResetExcludesGameObject() { }

	public List<GameEventSetItemView> get_RollViews() { }

	public virtual void HideWindow() { }

	protected virtual void OnDisable() { }

	public void PrepareForSpin(Action 七且丏丁专世三丕丕) { }

	public virtual void Setup(业丕丆三丁丏丒且丒 丒丐一世丁不与专万, 不下东丂三丅专丑下 上丅丒丏一不丈不不) { }

	public virtual void ShowWindow() { }

	public override void Spin(int 丆丈上上丗丟万与与, Action 丅一丗不丒丟丈世丘, Action 七且丏丁专世三丕丕) { }

	public void U_ResetChestState() { }

	public void U_ResetChestStateFree() { }

	public void U_ResetExcludedItems() { }

	public void U_SaveExcludedItems() { }

	[IteratorStateMachine(typeof(丙丅丌下丏丙丙丞丑))]
	private IEnumerator 七不丂一丞丑丗与东(GameEventSetItemView 三下丈丟一丁丘丕丌, Action 七且丏丁专世三丕丕) { }

	private void 七丏丁万丌丟丏一丟() { }

	protected virtual void 七丒不丙七丂专丆七() { }

	[IteratorStateMachine(typeof(丅上丝业世与东丄丈))]
	private IEnumerator 七丘丑丐丐丛七丝与(Action 七且丏丁专世三丕丕) { }

	private void 万丈丘丛丕丞与专丘() { }

	private void 三三七丝业上一丟万() { }

	protected virtual void 三下丗且丛东丐丒业() { }

	private void 上丏丏丐丟丒上丑丕() { }

	private 丁丄丈丑丈世七丏三 丌上丘一丁丟七三丕() { }

	protected virtual string 丌丞丑丝不世丂丆丑() { }

	private void 不丏丘三专业下丒丑(GameEventSetsChestCompleteView 丅丆丏丄七丂丑世七) { }

	private void 丐丈东丟上上丈丛三(GameEventItemData 丝丑丙与上不万丈七) { }

	private void 专丘丘丈世丅丕丌下(bool 专丅丑下丛丟下丒东) { }

	private void 且业业一且丈专与七() { }

	internal virtual string 丘丟丄丂丌丗丑七与() { }

	private void 业世丂且一与专下丟(GameEventSetItemView 三下丈丟一丁丘丕丌) { }

	private void 东丁丏丌丌丌业一世() { }

	private void 丟世万丌丆丌丑丄丑(丁丄丈丑丈世七丏三 丒丂丐丘丂三丅丐丕) { }

}
