namespace Rilisoft;

internal sealed class GameEventSetsViewChestContentField : GameEventSetsViewBase, 三丁丆丁丙丁丏且丐
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__48_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丞丅上业且七丂七业() { }

	}

	[CompilerGenerated]
	private sealed class 丁丅丒下丅一世丏丗
	{
		public bool rewardViewOpened; //Field offset: 0x10

		public 丁丅丒下丅一世丏丗() { }

		internal void 丏丛丆且且丑丏丟丁() { }

	}

	[CompilerGenerated]
	private sealed class 七业丈万丕丑丙丞丄
	{
		public GameEventItemContainer previousDropped; //Field offset: 0x10
		public bool animPlaying; //Field offset: 0x18
		public int toContainer; //Field offset: 0x1C

		public 七业丈万丕丑丙丞丄() { }

		internal bool 丏东丛丗丐丟丛专丅(GameEventSetItemView v) { }

		internal bool 专专业丏丟上与三丑(GameEventSetItemView v) { }

		internal void 专世一丏万丄丘丏三() { }

		internal bool 丕丞万业世丟七丄丑(GameEventSetItemView v) { }

		internal bool 东与世丂丄丄丙丕丕() { }

	}

	[CompilerGenerated]
	private sealed class 三丆丕丑七丘丆丄丏 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public int toViewIdx; //Field offset: 0x20
		public int fromViewIdx; //Field offset: 0x24
		public GameEventSetsViewChestContentField <>4__this; //Field offset: 0x28
		public bool blink; //Field offset: 0x30
		private int <leftViews>5__2; //Field offset: 0x34
		private int <lastSelectedViewIdx>5__3; //Field offset: 0x38
		private GameEventSetItemView <toView>5__4; //Field offset: 0x40
		private GameEventSetItemView <viewForSelect>5__5; //Field offset: 0x48
		private 且丕丗丏一丝丄丟丛 <settedState>5__6; //Field offset: 0x50
		private bool <lastDollActive>5__7; //Field offset: 0x54
		private WaitForSecondsRealtime <waitForSecondsRealtime>5__8; //Field offset: 0x58
		private int <i>5__9; //Field offset: 0x60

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
		public 三丆丕丑七丘丆丄丏(int <>1__state) { }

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
	private sealed class 丌万丂丕丆七专丙三
	{
		public bool rewardViewOpened; //Field offset: 0x10

		public 丌万丂丕丆七专丙三() { }

		internal void 丄东丗专丝丗丐且丂() { }

	}

	[CompilerGenerated]
	private sealed class 丌丝丁丝丒东丛不上
	{
		public int containerId; //Field offset: 0x10

		public 丌丝丁丝丒东丛不上() { }

		internal bool 丈丗丒且上且世上丕(GameEventItemContainer c) { }

	}

	[CompilerGenerated]
	private sealed class 丑丑丟丌丈且丕业一
	{
		public GameEventSetsViewChestContentField <>4__this; //Field offset: 0x10
		public Action onComplete; //Field offset: 0x18

		public 丑丑丟丌丈且丕业一() { }

		internal void 丌七丐业丂丛三丈下() { }

	}

	[CompilerGenerated]
	private sealed class 丒丐丏与丑丌东丈与
	{
		public GameEventSetsViewChestContentField <>4__this; //Field offset: 0x10
		public 丕万丑丗丏丟万东丟 resetPrice; //Field offset: 0x18
		public int paidCurrencyValue; //Field offset: 0x20
		public bool free; //Field offset: 0x24

		public 丒丐丏与丑丌东丈与() { }

		internal void 专丐丄丛丑三上七丝() { }

	}

	private enum 且丕丗丏一丝丄丟丛
	{
		None = 0,
		ExcludeChests = 1,
		ReadyForSpin = 2,
		Spin = 3,
		Completed = 4,
		LapsCompleted = 5,
	}

	[CompilerGenerated]
	private sealed class 且世且不丗下三丛丐 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public int toContainer; //Field offset: 0x20
		public GameEventSetsViewChestContentField <>4__this; //Field offset: 0x28
		private 七业丈万丕丑丙丞丄 <>8__1; //Field offset: 0x30
		private 丌万丂丕丆七专丙三 <>8__2; //Field offset: 0x38
		public Action onComplete; //Field offset: 0x40
		private GameEventItemContainer <lastDropped>5__2; //Field offset: 0x48
		private int <previousLap>5__3; //Field offset: 0x50
		private int <previousViewIdx>5__4; //Field offset: 0x54
		private GameEventSetItemView <prevView>5__5; //Field offset: 0x58
		private int <currentLap>5__6; //Field offset: 0x60
		private List<GameEventItemContainer> <allContainers>5__7; //Field offset: 0x68
		private GameEventItemContainer <lastDroppedContainer>5__8; //Field offset: 0x70
		private GameEventSetItemView <startCell>5__9; //Field offset: 0x78
		private int <i>5__10; //Field offset: 0x80
		private WaitForSecondsRealtime <waitForSecondsRealtime>5__11; //Field offset: 0x88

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
		public 且世且不丗下三丛丐(int <>1__state) { }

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
	private sealed class 丕三丞丛丘丑世丒下
	{
		public string chestName; //Field offset: 0x10

		public 丕三丞丛丘丑世丒下() { }

		internal void 丝专丞东丛专丘丕七(UILabel l) { }

	}

	[CompilerGenerated]
	private sealed class 业上专丘上丟丂丐丞 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventSetsViewChestContentField <>4__this; //Field offset: 0x20
		private 丁丅丒下丅一世丏丗 <>8__1; //Field offset: 0x28
		private GameEventItem <reward>5__2; //Field offset: 0x30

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
		public 业上专丘上丟丂丐丞(int <>1__state) { }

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
	private GameEventDiceView _diceView; //Field offset: 0xC8
	[SerializeField]
	private GameEventChestLapsView _lapsView; //Field offset: 0xD0
	[SerializeField]
	private GameObject _spinButtonNotif; //Field offset: 0xD8
	private Coroutine 丁丟丝丑丙丑七业丄; //Field offset: 0xE0
	private 且丕丗丏一丝丄丟丛 丄且丕且丛丌丈与丌; //Field offset: 0xE8
	private List<GameEventSetItemView> 业丂三专丁丑且专丈; //Field offset: 0xF0
	private List<int> 与业丐丙世一丌不丄; //Field offset: 0xF8
	private Coroutine 丕丌一专一丘丐丑丟; //Field offset: 0x100
	[CompilerGenerated]
	private Action 丄七丏与世业丕丗丅; //Field offset: 0x108

	private event Action 丄七丏与世业丕丗丅
	{
		[CompilerGenerated]
		 add { } //Length: 162
		[CompilerGenerated]
		 remove { } //Length: 162
	}

	internal override string 丁丄丞业丕世丝丈丆
	{
		 get { } //Length: 44
	}

	private List<GameEventSetItemView> 万一且丈丙丟与三丘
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

	public GameEventSetsViewChestContentField() { }

	public GameEventSetsChestCompleteView get_ChestCompleteView() { }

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

	[IteratorStateMachine(typeof(业上专丘上丟丂丐丞))]
	private IEnumerator 丄丘世世万丞一丅不() { }

	private void 丆专世丙一业丁不丘() { }

	private void 丆业丒不世业丞专且(GameEventSetItemView 丒丗丏丂丌丌丘丟丌) { }

	private void 上不世丆丛丙与丐业() { }

	protected override void 下丛上专丆且丗万丕() { }

	[IteratorStateMachine(typeof(三丆丕丑七丘丆丄丏))]
	private IEnumerator 丐丒丛丞丞丄丆世丄(int 丞丌丐且丂万丒业下, int 丐丏世丟一上丗且丗, bool 丙丅世万与丑丙丒丄) { }

	[IteratorStateMachine(typeof(且世且不丗下三丛丐))]
	private IEnumerator 丑丏与一不丄丁丐丙(int 业丙七七丂丄专上丗, Action 丁丈丆下丂丄丕丄一) { }

	[CompilerGenerated]
	private void 丑丒丕丑世世上丁丕(Action 丁丗世下七丒丑丏丒) { }

	private void 丑丗丅业与丗三不专() { }

	internal override string 专丐丄丁丘不世丆丆() { }

	[CompilerGenerated]
	private void 丗丗丟丒专丄丕丅丈(Action 丁丗世下七丒丑丏丒) { }

	private 且丕丗丏一丝丄丟丛 且丒丑丙不丛下三不() { }

	private GameEventSetItemView 丕丑丞业一丑丆万专() { }

	private List<GameEventSetItemView> 业丁丒丛丝丅丑万东() { }

	private void 丛丌丂丄丙世专丘东(bool 且丁丟丂丛且丈一丒) { }

	protected override string 丛丙一丁下丗一世三() { }

	protected override void 丞世丅丝与万丗且丙() { }

	private void 丞丙丁专丑七丒丑丑(GameEventSetsChestCompleteView 丛且丈丕丅上下世不) { }

}
