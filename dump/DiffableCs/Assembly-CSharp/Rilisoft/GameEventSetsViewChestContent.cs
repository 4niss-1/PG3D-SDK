namespace Rilisoft;

internal sealed class GameEventSetsViewChestContent : GameEventSetsViewBase, 三丁丆丁丙丁丏且丐
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__43_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丗丞丏丆丌下丈下丌() { }

	}

	[CompilerGenerated]
	private sealed class 七业丈万丕丑丙丞丄
	{
		public GameEventSetsViewChestContent <>4__this; //Field offset: 0x10
		public 丕万丑丗丏丟万东丟 resetPrice; //Field offset: 0x18
		public int paidCurrencyValue; //Field offset: 0x20
		public bool free; //Field offset: 0x24

		public 七业丈万丕丑丙丞丄() { }

		internal void 专丐丄丛丑三上七丝() { }

	}

	[CompilerGenerated]
	private sealed class 丅不丄丅丌丈丞丌东
	{
		public int toContainer; //Field offset: 0x10
		public Action onViewRewards; //Field offset: 0x18
		public GameEventSetsViewChestContent <>4__this; //Field offset: 0x20
		public GameEventSetItemView spinToView; //Field offset: 0x28
		public Action onComplete; //Field offset: 0x30

		public 丅不丄丅丌丈丞丌东() { }

		internal void 丌丁与下三不丛丈丕() { }

		internal bool 丌七丐业丂丛三丈下(GameEventSetItemView v) { }

	}

	[CompilerGenerated]
	private sealed class 丅丕丏东丅与一不万
	{
		public GameEventSetItemView view; //Field offset: 0x10

		public 丅丕丏东丅与一不万() { }

		internal bool 丅一丕万与丁丏业与(GameEventItemContainer c) { }

	}

	[CompilerGenerated]
	private sealed class 丏不丕专一丌丁下业 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventSetsViewChestContent <>4__this; //Field offset: 0x20
		public GameEventSetItemView toView; //Field offset: 0x28
		public int circlesAmount; //Field offset: 0x30
		public Action onComplete; //Field offset: 0x38
		private int <leftViews>5__2; //Field offset: 0x40
		private int <lastSelectedViewIdx>5__3; //Field offset: 0x44
		private 且丕丗丏一丝丄丟丛 <baseState>5__4; //Field offset: 0x48
		private GameEventSetItemView <viewForSelect>5__5; //Field offset: 0x50
		private 且丕丗丏一丝丄丟丛 <settedState>5__6; //Field offset: 0x58
		private int <i>5__7; //Field offset: 0x5C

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
		public 丏不丕专一丌丁下业(int <>1__state) { }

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

	private enum 且丕丗丏一丝丄丟丛
	{
		None = 0,
		ExcludeChests = 1,
		ReadyForSpin = 2,
		Spin = 3,
		Completed = 4,
	}

	[CompilerGenerated]
	private sealed class 丘丅丁丗世丘一专丅
	{
		public string chestName; //Field offset: 0x10

		public 丘丅丁丗世丘一专丅() { }

		internal void 丝专丞东丛专丘丕七(UILabel l) { }

	}

	[CompilerGenerated]
	private sealed class 东三丏与万专上丑七
	{
		public int containerId; //Field offset: 0x10

		public 东三丏与万专上丑七() { }

		internal bool 丈丗丒且上且世上丕(GameEventItemContainer c) { }

	}

	[SerializeField]
	private List<UILabel> _chestNameLabels; //Field offset: 0x68
	[SerializeField]
	private UILabel _detailsCountLabel; //Field offset: 0x70
	[SerializeField]
	private Transform _rollViewsContainer; //Field offset: 0x78
	[SerializeField]
	private PriceView _spinButtonView; //Field offset: 0x80
	[SerializeField]
	private PriceView _resetButtonView; //Field offset: 0x88
	[SerializeField]
	private GameObject _touchBlocker; //Field offset: 0x90
	[SerializeField]
	private GameEventExcludeChestsView _excludeChestsView; //Field offset: 0x98
	[SerializeField]
	private GameObject _resetExcludesGameObject; //Field offset: 0xA0
	[SerializeField]
	private GameObject _resetChestGameObject; //Field offset: 0xA8
	[SerializeField]
	private GameObject _playerGotNotif; //Field offset: 0xB0
	[SerializeField]
	private GameEventSetsChestCompleteView _chestCompleteView; //Field offset: 0xB8
	[SerializeField]
	private AudioClip _spinClip; //Field offset: 0xC0
	[SerializeField]
	private GameObject _spinButtonNotif; //Field offset: 0xC8
	private 且丕丗丏一丝丄丟丛 丄且丕且丛丌丈与丌; //Field offset: 0xD0
	private List<GameEventSetItemView> 业丂三专丁丑且专丈; //Field offset: 0xD8
	private List<int> 与业丐丙世一丌不丄; //Field offset: 0xE0
	private Coroutine 丕丌一专一丘丐丑丟; //Field offset: 0xE8

	internal override string 丁丄丞业丕世丝丈丆
	{
		 get { } //Length: 44
	}

	public List<GameEventSetItemView> 万一且丈丙丟与三丘
	{
		 get { } //Length: 440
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

	public PriceView 三丛下丁三丘业丐与
	{
		 get { } //Length: 8
	}

	public GameEventSetsViewChestContent() { }

	public GameEventSetsChestCompleteView get_ChestCompleteView() { }

	public List<GameEventSetItemView> get_RollViews() { }

	public PriceView get_SpinButtonView() { }

	public override void HideWindow() { }

	protected override void OnDisable() { }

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

	internal void 万丛丗且且丐三丕丘(Action 丁丈丆下丂丄丕丄一) { }

	private void 上不世丆丛丙与丐业() { }

	protected override void 下丛上专丆且丗万丕() { }

	[IteratorStateMachine(typeof(丏不丕专一丌丁下业))]
	private IEnumerator 丑丏与一不丄丁丐丙(GameEventSetItemView 丞业上丝丆丞专丝三, int 业丄万丏丕下七万万, Action 丁丈丆下丂丄丕丄一) { }

	private void 丑丗丅业与丗三不专() { }

	internal override string 专丐丄丁丘不世丆丆() { }

	private 且丕丗丏一丝丄丟丛 且丒丑丙不丛下三不() { }

	private void 丛丌丂丄丙世专丘东(bool 且丁丟丂丛且丈一丒) { }

	protected override string 丛丙一丁下丗一世三() { }

	protected override void 丞世丅丝与万丗且丙() { }

	private void 丞丙丁专丑七丒丑丑(GameEventSetsChestCompleteView 丛且丈丕丅上下世不) { }

}
