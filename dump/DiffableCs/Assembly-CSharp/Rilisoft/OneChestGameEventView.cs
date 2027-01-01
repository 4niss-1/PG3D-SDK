namespace Rilisoft;

public class OneChestGameEventView : AbstractGameEventView
{
	[CompilerGenerated]
	private sealed class 七丐丐万丄丒业万丏 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 丁不一丒丂丗丆东丂 gameEvent; //Field offset: 0x20
		public OneChestGameEventView <>4__this; //Field offset: 0x28
		public bool playChangeAnimationIfPossible; //Field offset: 0x30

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
		public 七丐丐万丄丒业万丏(int <>1__state) { }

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
	private sealed class 三上丁丙丛丏丁丞世 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public OneChestGameEventView <>4__this; //Field offset: 0x20
		public bool toSuperChest; //Field offset: 0x28
		private 丒一丁万万丐丟丕丟 <>8__1; //Field offset: 0x30
		private Action <onChestHided>5__2; //Field offset: 0x38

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
		public 三上丁丙丛丏丁丞世(int <>1__state) { }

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
	private sealed class 三丘丞丁丅业丁与丂
	{
		public OneChestGameEventView <>4__this; //Field offset: 0x10
		public bool waitHideChests; //Field offset: 0x18
		public Action onChestsClose; //Field offset: 0x20
		public Action hideChest; //Field offset: 0x28
		public Action <>9__2; //Field offset: 0x30

		public 三丘丞丁丅业丁与丂() { }

		internal void 上不丒三丂丗丑丑丞() { }

		internal void 丒下一丁丁丙丕不上() { }

		internal void 丞与上丑丑丆七丙丐() { }

	}

	[CompilerGenerated]
	private sealed class 丒一丁万万丐丟丕丟
	{
		public bool fillUpdated; //Field offset: 0x10

		public 丒一丁万万丐丟丕丟() { }

		internal void 丞不世丏丒丅丅丝丂() { }

	}

	[CompilerGenerated]
	private sealed class 丕丞与丛丗丅下丅专 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public OneChestGameEventView <>4__this; //Field offset: 0x20
		public int containerId; //Field offset: 0x28
		private UICenterOnChild <centerOnChild>5__2; //Field offset: 0x30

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
		public 丕丞与丛丗丅下丅专(int <>1__state) { }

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

	private const string 丆丟丄丁七下丐丞丐; //Field offset: 0x0
	private const string 万上世丐世丝丁丘丄; //Field offset: 0x0
	private const string 业丐下丛万三丘丗丐; //Field offset: 0x0
	private const string 丅丙丌丑三丅丒专丂; //Field offset: 0x0
	private const string 丗且下丗丒丄业丑丟; //Field offset: 0x0
	private 丁不一丒丂丗丆东丂 与世专丂丌一丙丞且; //Field offset: 0xE0
	[SerializeField]
	private UILabel _spinPriceLabel; //Field offset: 0xE8
	[SerializeField]
	private GameObject _parentEventSpinButton; //Field offset: 0xF0
	[SerializeField]
	private GameObject _childEventSpinButton; //Field offset: 0xF8
	[Header("chest settings")]
	[SerializeField]
	private Animator _animator; //Field offset: 0x100
	[SerializeField]
	private Animator _baseChestAnimator; //Field offset: 0x108
	[SerializeField]
	private Animator _superChestAnimator; //Field offset: 0x110
	[SerializeField]
	private float _animationNewChestTime; //Field offset: 0x118
	[SerializeField]
	private float _animationHideChestTime; //Field offset: 0x11C
	[SerializeField]
	private float _animationShowChestTime; //Field offset: 0x120
	[CompilerGenerated]
	private bool <丙上丗丐丁丈丗丙丕>k__BackingField; //Field offset: 0x124
	[CompilerGenerated]
	private bool <上一业丁丝丈下丝丗>k__BackingField; //Field offset: 0x125

	public override bool 七且上丂丁业下东丆
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 7
	}

	public override bool 世丆丑丈不丝三业丙
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 7
	}

	public OneChestGameEventView() { }

	public override void CloseChests(Action 丝丌东与万丑与丗丛, bool 丄丑丝丙且东一丙丌 = false) { }

	[CompilerGenerated]
	public override bool get_AnyAnimationsPlaying() { }

	[CompilerGenerated]
	public override bool get_SpinActive() { }

	public void Hide() { }

	protected override void OnEnable() { }

	public override void Show(丁不一丒丂丗丆东丂 丙丝丗丄东一下丐东, bool 丁丞丑丈东丅业丐七 = false) { }

	public override void Shutdown() { }

	public override void SpinTo(int 万且万丙丛丂丘丗不, List<GameEventItemData> 丐丗丄丑与专丛丙一) { }

	public void UpdateSpinButtonsAndChests() { }

	[CompilerGenerated]
	protected override void 一丑不万丂丟东丟丕(bool 丁丗世下七丒丑丏丒) { }

	[IteratorStateMachine(typeof(七丐丐万丄丒业万丏))]
	private IEnumerator 丁丗丏丒丏丞与丁丝(丁不一丒丂丗丆东丂 丙丝丗丄东一下丐东, bool 丁丞丑丈东丅业丐七 = false) { }

	[IteratorStateMachine(typeof(丕丞与丛丗丅下丅专))]
	private IEnumerator 丂丈且七丒丞丑东丌(int 万且万丙丛丂丘丗不) { }

	[CompilerGenerated]
	private void 丅丗不丟丅世丐丞丙() { }

	[IteratorStateMachine(typeof(三上丁丙丛丏丁丞世))]
	private IEnumerator 万丌且丆丞丘丈上丟(bool 丘丅下丅丘下丗丁世) { }

	[CompilerGenerated]
	protected override void 不丏丌丌丒且下万上(bool 丁丗世下七丒丑丏丒) { }

	private void 丛丅丅下丆丐丆业丆() { }

}
