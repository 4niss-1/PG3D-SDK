namespace Rilisoft;

internal sealed class GameEventSetsViewChestContentField : GameEventSetsViewBase, 丌丕且丝丕丞丆下丞
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__48_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 上丄下丘丅丈业不丞() { }

	}

	[CompilerGenerated]
	private sealed class 一万丅丙丞三一丐丄
	{
		public GameEventSetsViewChestContentField <>4__this; //Field offset: 0x10
		public Action onComplete; //Field offset: 0x18

		public 一万丅丙丞三一丐丄() { }

		internal void 丕与东东丁丒丌不下() { }

	}

	private enum 丁丄丈丑丈世七丏三 : int
	{
		None = 0,
		ExcludeChests = 1,
		ReadyForSpin = 2,
		Spin = 3,
		Completed = 4,
		LapsCompleted = 5,
	}

	[CompilerGenerated]
	private sealed class 丄丏东丛世丝丂丛丂 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public int toContainer; //Field offset: 0x20
		public GameEventSetsViewChestContentField <>4__this; //Field offset: 0x28
		private 下丄丁万世丅丞丑七 <>8__1; //Field offset: 0x30
		private 丅七业丗且丏丈世丂 <>8__2; //Field offset: 0x38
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
		public 丄丏东丛世丝丂丛丂(int <>1__state) { }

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
	private sealed class 丅七业丗且丏丈世丂
	{
		public bool rewardViewOpened; //Field offset: 0x10

		public 丅七业丗且丏丈世丂() { }

		internal void 丛不与丆丄丌上下丁() { }

	}

	[CompilerGenerated]
	private sealed class 丈丐东下丞一丘丏业 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventSetsViewChestContentField <>4__this; //Field offset: 0x20
		private 丘不丘丙丕东丑且东 <>8__1; //Field offset: 0x28
		private GameEventItem <reward>5__2; //Field offset: 0x30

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
		public 丈丐东下丞一丘丏业(int <>1__state) { }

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
		public GameEventSetsViewChestContentField <>4__this; //Field offset: 0x10
		public 丘东丏不丟七丌一一 resetPrice; //Field offset: 0x18
		public int paidCurrencyValue; //Field offset: 0x20
		public bool free; //Field offset: 0x24

		public 丈丒丗丘丅丁丙丛丛() { }

		internal void 丟一世七七下丅万东() { }

	}

	[CompilerGenerated]
	private sealed class 下丄丁万世丅丞丑七
	{
		public GameEventItemContainer previousDropped; //Field offset: 0x10
		public bool animPlaying; //Field offset: 0x18
		public int toContainer; //Field offset: 0x1C

		public 下丄丁万世丅丞丑七() { }

		internal void 丏丆不丞业丕丄且丐() { }

		internal bool 丏丙丝丟一丟下丄业() { }

		internal bool 东不与丌丈丟三丌丒(GameEventSetItemView v) { }

		internal bool 丝业丌丛七一丗丕与(GameEventSetItemView v) { }

		internal bool 丟丆丝不且丆万丗丅(GameEventSetItemView v) { }

	}

	[CompilerGenerated]
	private sealed class 下丐业万专丁丝与丙
	{
		public string chestName; //Field offset: 0x10

		public 下丐业万专丁丝与丙() { }

		internal void 丟专业业丏不三丙七(UILabel l) { }

	}

	[CompilerGenerated]
	private sealed class 丒世丕丅三与专与丒 : IEnumerator<Object>, IEnumerator, IDisposable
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
		private 丁丄丈丑丈世七丏三 <settedState>5__6; //Field offset: 0x50
		private bool <lastDollActive>5__7; //Field offset: 0x54
		private WaitForSecondsRealtime <waitForSecondsRealtime>5__8; //Field offset: 0x58
		private int <i>5__9; //Field offset: 0x60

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
		public 丒世丕丅三与专与丒(int <>1__state) { }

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
	private sealed class 丘不丘丙丕东丑且东
	{
		public bool rewardViewOpened; //Field offset: 0x10

		public 丘不丘丙丕东丑且东() { }

		internal void 下丐丐万丟丈丙丄东() { }

	}

	[CompilerGenerated]
	private sealed class 丞与丄丄丐丏丒世丅
	{
		public int containerId; //Field offset: 0x10

		public 丞与丄丄丐丏丒世丅() { }

		internal bool 丌且丄丝东下丗东丑(GameEventItemContainer c) { }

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
	private Coroutine 丐丐丈丘丆丌万丒丌; //Field offset: 0xE0
	private 丁丄丈丑丈世七丏三 世不丕丁丟丑且且丅; //Field offset: 0xE8
	private List<GameEventSetItemView> 丐一丆丆七丞丕丄专; //Field offset: 0xF0
	private List<Int32> 丘万丐丞丄丐下不丗; //Field offset: 0xF8
	private Coroutine 丂一丆丆丐丒万下丅; //Field offset: 0x100
	[CompilerGenerated]
	private Action 丝丝丄一丟丒丏下丌; //Field offset: 0x108

	private event Action 丝丝丄一丟丒丏下丌
	{
		[CompilerGenerated]
		private add { } //Length: 162
		[CompilerGenerated]
		private remove { } //Length: 162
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

	private List<GameEventSetItemView> 下下丑丕世丅一专万
	{
		private get { } //Length: 440
	}

	public GameEventSetsChestCompleteView 东与七下丈七且丗七
	{
		 get { } //Length: 8
	}

	public GameEventSetsViewChestContentField() { }

	public GameEventSetsChestCompleteView get_ChestCompleteView() { }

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

	[CompilerGenerated]
	private void 七一丁不七丏七与丁(Action 丒丂丐丘丂三丅丐丕) { }

	private void 七丏丁万丌丟丏一丟() { }

	protected virtual void 七丒不丙七丂专丆七() { }

	[CompilerGenerated]
	private void 丄丆丕丐丂丏七丏丁(Action 丒丂丐丘丂三丅丐丕) { }

	private void 万丈丘丛丕丞与专丘() { }

	private void 三三七丝业上一丟万() { }

	protected virtual void 三下丗且丛东丐丒业() { }

	private void 上丏丏丐丟丒上丑丕() { }

	private 丁丄丈丑丈世七丏三 丌上丘一丁丟七三丕() { }

	protected virtual string 丌丞丑丝不世丂丆丑() { }

	[IteratorStateMachine(typeof(丄丏东丛世丝丂丛丂))]
	private IEnumerator 不丏七丒七丅丞三且(int 丆丈上上丗丟万与与, Action 七且丏丁专世三丕丕) { }

	private void 不丏丘三专业下丒丑(GameEventSetsChestCompleteView 丅丆丏丄七丂丑世七) { }

	[IteratorStateMachine(typeof(丒世丕丅三与专与丒))]
	private IEnumerator 与世上丝丕丌丌丑不(int 丑丞三业万丅丈东三, int 且一丄丟万专丞东业, bool 下丘丁业丟业专丘丟) { }

	private void 专丘丘丈世丅丕丌下(bool 专丅丑下丛丟下丒东) { }

	[IteratorStateMachine(typeof(丈丐东下丞一丘丏业))]
	private IEnumerator 且万丌七丅一丞丂万() { }

	private void 且业业一且丈专与七() { }

	internal virtual string 丘丟丄丂丌丗丑七与() { }

	private List<GameEventSetItemView> 业七丟七丙七丄不丌() { }

	private void 业世丂且一与专下丟(GameEventSetItemView 三下丈丟一丁丘丕丌) { }

	private GameEventSetItemView 丛业与东丌丗上不且() { }

	private void 东丁丏丌丌丌业一世() { }

	private void 丟世万丌丆丌丑丄丑(丁丄丈丑丈世七丏三 丒丂丐丘丂三丅丐丕) { }

}
