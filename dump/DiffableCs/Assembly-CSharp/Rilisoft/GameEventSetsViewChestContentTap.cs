namespace Rilisoft;

internal sealed class GameEventSetsViewChestContentTap : GameEventSetsViewBase, 三丁丆丁丙丁丏且丐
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

		internal Vector3 丄丁丏丒丑丄丅丄丛(GameEventSetItemView v) { }

		internal void 不东七丅丘丐丏丗丌() { }

		internal void 丙万丁丏下丗丄世东() { }

	}

	[CompilerGenerated]
	private sealed class 丅丐丑丒丗东上丄丙 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventSetsViewChestContentTap <>4__this; //Field offset: 0x20
		public GameEventSetItemView view; //Field offset: 0x28
		public Action onComplete; //Field offset: 0x30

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
		public 丅丐丑丒丗东上丄丙(int <>1__state) { }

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
	private sealed class 丅丕丏东丅与一不万
	{
		public string chestName; //Field offset: 0x10

		public 丅丕丏东丅与一不万() { }

		internal void 丙丅丌丆世世丘七业(UILabel l) { }

	}

	[CompilerGenerated]
	private sealed class 三丏丑世丂丅业与专
	{
		public GameEventSetsViewChestContentTap <>4__this; //Field offset: 0x10
		public int toContainer; //Field offset: 0x18
		public Action onViewRewards; //Field offset: 0x20
		public GameEventSetItemView spinToView; //Field offset: 0x28
		public Action onComplete; //Field offset: 0x30

		public 三丏丑世丂丅业与专() { }

		internal void 万下丆丒丝丌专丏丞() { }

		internal bool 丌丁与下三不丛丈丕(GameEventItemContainer c) { }

		internal bool 丌七丐业丂丛三丈下(GameEventSetItemView v) { }

		internal bool 丟丝丙丞丘业专丂丞(GameEventSetItemView v) { }

	}

	[CompilerGenerated]
	private sealed class 丒丐丏与丑丌东丈与
	{
		public GameEventSetItemView view; //Field offset: 0x10

		public 丒丐丏与丑丌东丈与() { }

		internal bool 丅一丕万与丁丏业与(GameEventItemContainer c) { }

	}

	[CompilerGenerated]
	private sealed class 丗世丞丌丆丑丟丈丟 : IEnumerator<object>, IEnumerator, IDisposable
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
		public 丗世丞丌丆丑丟丈丟(int <>1__state) { }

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
	private sealed class 丗丘丗与丌丏丅丐上
	{
		public int containerId; //Field offset: 0x10

		public 丗丘丗与丌丏丅丐上() { }

		internal bool 上丛丙且不与丛丟万(GameEventItemContainer c) { }

	}

	private enum 且丕丗丏一丝丄丟丛
	{
		None = 0,
		ExcludeChests = 1,
		ReadyForSpin = 2,
		Spin = 3,
		Completed = 4,
	}

	[CompilerGenerated]
	private sealed class 丕丗丐丈专丂三东丘
	{
		public GameEventSetsViewChestContentTap <>4__this; //Field offset: 0x10
		public 丕万丑丗丏丟万东丟 resetPrice; //Field offset: 0x18
		public int paidCurrencyValue; //Field offset: 0x20
		public bool free; //Field offset: 0x24

		public 丕丗丐丈专丂三东丘() { }

		internal void 专丐丄丛丑三上七丝() { }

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
	private 且丕丗丏一丝丄丟丛 丄且丕且丛丌丈与丌; //Field offset: 0xF0
	private Coroutine 丒丞丁东三丛丏丕丐; //Field offset: 0xF8
	private int 下丒与与丏世丌丏七; //Field offset: 0x100
	private List<GameEventSetItemView> 业丂三专丁丑且专丈; //Field offset: 0x108
	private List<int> 与业丐丙世一丌不丄; //Field offset: 0x110
	private Coroutine 万东丂丐七丅一丒丌; //Field offset: 0x118
	private List<Vector3> 丕丞丏丂下世上丛丘; //Field offset: 0x120

	internal override string 丁丄丞业丕世丝丈丆
	{
		 get { } //Length: 44
	}

	public GameObject 丅丞丏丅丙东丅丘丒
	{
		 get { } //Length: 8
	}

	public List<GameEventSetItemView> 万一且丈丙丟与三丘
	{
		 get { } //Length: 8
	}

	private 且丕丗丏一丝丄丟丛 丈世丆上丝丄丞一万
	{
		 get { } //Length: 7
		 set { } //Length: 35
	}

	public GameEventSetsChestCompleteView 三万丄丏七丏东世丝
	{
		 get { } //Length: 8
	}

	public GameObject 下丌丝下丟下丙业丛
	{
		 get { } //Length: 8
	}

	public GameEventSetsViewChestContentTap() { }

	public GameEventSetsChestCompleteView get_ChestCompleteView() { }

	public GameObject get_ResetChestGameObject() { }

	public GameObject get_ResetExcludesGameObject() { }

	public List<GameEventSetItemView> get_RollViews() { }

	public override void HideWindow() { }

	protected override void OnDisable() { }

	public void PrepareForSpin(Action 丁丈丆下丂丄丕丄一) { }

	public override void Setup(丁不一丒丂丗丆东丂 丙丝丗丄东一下丐东, 不三万三一丑丁丏丆 丟丅七下丞丝丈丝丟) { }

	public override void ShowWindow() { }

	public void Spin(int 业丙七七丂丄专上丗, Action 丐丟丏上东丌东丒丅, Action 丁丈丆下丂丄丕丄一) { }

	public void U_ResetChestState() { }

	public void U_ResetChestStateFree() { }

	public void U_ResetExcludedItems() { }

	public void U_SaveExcludedItems() { }

	private void 丁下三丟丁丞丘丞上() { }

	private void 七业丌丟业万丆丟丕(且丕丗丏一丝丄丟丛 丁丗世下七丒丑丏丒) { }

	private void 丄丅丑丒丝世下丏丌() { }

	private void 丄丅业专丕丑丙下丕() { }

	private void 丆专世丙一业丁不丘() { }

	private void 丆业丒不世业丞专且(GameEventSetItemView 丒丗丏丂丌丌丘丟丌) { }

	private void 上不世丆丛丙与丐业() { }

	protected override void 下丛上专丆且丗万丕() { }

	[IteratorStateMachine(typeof(丅丐丑丒丗东上丄丙))]
	private IEnumerator 丐丐丛丒下世丐与丕(GameEventSetItemView 丒丗丏丂丌丌丘丟丌, Action 丁丈丆下丂丄丕丄一) { }

	private void 丑丗丅业与丗三不专() { }

	private void 丑且不丑丗七丕丁丈(GameEventItemData 七业丌丑丙七丄丏丟) { }

	internal override string 专丐丄丁丘不世丆丆() { }

	private 且丕丗丏一丝丄丟丛 且丒丑丙不丛下三不() { }

	private void 丛丌丂丄丙世专丘东(bool 且丁丟丂丛且丈一丒) { }

	protected override string 丛丙一丁下丗一世三() { }

	[IteratorStateMachine(typeof(丗世丞丌丆丑丟丈丟))]
	private IEnumerator 丝东且丈丕丙丈丌专(Action 丁丈丆下丂丄丕丄一) { }

	protected override void 丞世丅丝与万丗且丙() { }

	private void 丞丙丁专丑七丒丑丑(GameEventSetsChestCompleteView 丛且丈丕丅上下世不) { }

}
