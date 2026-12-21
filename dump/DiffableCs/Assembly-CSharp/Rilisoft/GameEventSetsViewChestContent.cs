namespace Rilisoft;

internal sealed class GameEventSetsViewChestContent : GameEventSetsViewBase, 丌丕且丝丕丞丆下丞
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__43_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丐东丞丏下下丕下上() { }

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
	private sealed class 七丂一丅丒丛下丞丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GameEventSetsViewChestContent <>4__this; //Field offset: 0x20
		public GameEventSetItemView toView; //Field offset: 0x28
		public int circlesAmount; //Field offset: 0x30
		public Action onComplete; //Field offset: 0x38
		private int <leftViews>5__2; //Field offset: 0x40
		private int <lastSelectedViewIdx>5__3; //Field offset: 0x44
		private 丁丄丈丑丈世七丏三 <baseState>5__4; //Field offset: 0x48
		private GameEventSetItemView <viewForSelect>5__5; //Field offset: 0x50
		private 丁丄丈丑丈世七丏三 <settedState>5__6; //Field offset: 0x58
		private int <i>5__7; //Field offset: 0x5C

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
		public 七丂一丅丒丛下丞丏(int <>1__state) { }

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
	private sealed class 三丑丙丆丑世丕丑丁
	{
		public int containerId; //Field offset: 0x10

		public 三丑丙丆丑世丕丑丁() { }

		internal bool 丌且丄丝东下丗东丑(GameEventItemContainer c) { }

	}

	[CompilerGenerated]
	private sealed class 下丄丁万世丅丞丑七
	{
		public GameEventSetsViewChestContent <>4__this; //Field offset: 0x10
		public 丘东丏不丟七丌一一 resetPrice; //Field offset: 0x18
		public int paidCurrencyValue; //Field offset: 0x20
		public bool free; //Field offset: 0x24

		public 下丄丁万世丅丞丑七() { }

		internal void 丟一世七七下丅万东() { }

	}

	[CompilerGenerated]
	private sealed class 丏丘世一东丄且丌丟
	{
		public int toContainer; //Field offset: 0x10
		public Action onViewRewards; //Field offset: 0x18
		public GameEventSetsViewChestContent <>4__this; //Field offset: 0x20
		public GameEventSetItemView spinToView; //Field offset: 0x28
		public Action onComplete; //Field offset: 0x30

		public 丏丘世一东丄且丌丟() { }

		internal void 丌七世丆丌丛七丞三() { }

		internal bool 丕与东东丁丒丌不下(GameEventSetItemView v) { }

	}

	[CompilerGenerated]
	private sealed class 丒且丕丈且三万丙丏
	{
		public string chestName; //Field offset: 0x10

		public 丒且丕丈且三万丙丏() { }

		internal void 丟专业业丏不三丙七(UILabel l) { }

	}

	[CompilerGenerated]
	private sealed class 丗不业万丏专三丟丞
	{
		public GameEventSetItemView view; //Field offset: 0x10

		public 丗不业万丏专三丟丞() { }

		internal bool 且丑一与东丟三丕丌(GameEventItemContainer c) { }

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
	private 丁丄丈丑丈世七丏三 世不丕丁丟丑且且丅; //Field offset: 0xD0
	private List<GameEventSetItemView> 丐一丆丆七丞丕丄专; //Field offset: 0xD8
	private List<Int32> 丘万丐丞丄丐下不丗; //Field offset: 0xE0
	private Coroutine 丂一丆丆丐丒万下丅; //Field offset: 0xE8

	internal virtual string 丅丅丈一上丟业七丞
	{
		internal get { } //Length: 44
	}

	public PriceView 丈丌与丄丏丆丁丏丛
	{
		 get { } //Length: 8
	}

	private 丁丄丈丑丈世七丏三 三丄丄丝上丒丐专丄
	{
		private get { } //Length: 7
		private set { } //Length: 35
	}

	public List<GameEventSetItemView> 下下丑丕世丅一专万
	{
		 get { } //Length: 440
	}

	public GameEventSetsChestCompleteView 东与七下丈七且丗七
	{
		 get { } //Length: 8
	}

	public GameEventSetsViewChestContent() { }

	public GameEventSetsChestCompleteView get_ChestCompleteView() { }

	public List<GameEventSetItemView> get_RollViews() { }

	public PriceView get_SpinButtonView() { }

	public virtual void HideWindow() { }

	protected virtual void OnDisable() { }

	public virtual void Setup(业丕丆三丁丏丒且丒 丒丐一世丁不与专万, 不下东丂三丅专丑下 上丅丒丏一不丈不不) { }

	public virtual void ShowWindow() { }

	public override void Spin(int 丆丈上上丗丟万与与, Action 丅一丗不丒丟丈世丘, Action 七且丏丁专世三丕丕) { }

	public void U_ResetChestState() { }

	public void U_ResetChestStateFree() { }

	public void U_ResetExcludedItems() { }

	public void U_SaveExcludedItems() { }

	private void 七丏丁万丌丟丏一丟() { }

	protected virtual void 七丒不丙七丂专丆七() { }

	private void 万丈丘丛丕丞与专丘() { }

	private void 三三七丝业上一丟万() { }

	protected virtual void 三下丗且丛东丐丒业() { }

	private void 上丏丏丐丟丒上丑丕() { }

	private 丁丄丈丑丈世七丏三 丌上丘一丁丟七三丕() { }

	protected virtual string 丌丞丑丝不世丂丆丑() { }

	[IteratorStateMachine(typeof(七丂一丅丒丛下丞丏))]
	private IEnumerator 不丏七丒七丅丞三且(GameEventSetItemView 丏丏世东且丅丛丘三, int 丒丛下丐丅上与丏世, Action 七且丏丁专世三丕丕) { }

	private void 不丏丘三专业下丒丑(GameEventSetsChestCompleteView 丅丆丏丄七丂丑世七) { }

	internal void 丒且东丗上丗丌丙且(Action 七且丏丁专世三丕丕) { }

	private void 专丘丘丈世丅丕丌下(bool 专丅丑下丛丟下丒东) { }

	private void 且业业一且丈专与七() { }

	internal virtual string 丘丟丄丂丌丗丑七与() { }

	private void 业世丂且一与专下丟(GameEventSetItemView 三下丈丟一丁丘丕丌) { }

	private void 东丁丏丌丌丌业一世() { }

	private void 丟世万丌丆丌丑丄丑(丁丄丈丑丈世七丏三 丒丂丐丘丂三丅丐丕) { }

}
