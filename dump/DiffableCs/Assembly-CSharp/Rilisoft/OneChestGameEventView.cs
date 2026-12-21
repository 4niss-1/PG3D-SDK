namespace Rilisoft;

public class OneChestGameEventView : AbstractGameEventView
{
	[CompilerGenerated]
	private sealed class 丄七且上七三不丝丌 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public OneChestGameEventView <>4__this; //Field offset: 0x20
		public bool toSuperChest; //Field offset: 0x28
		private 三一丟丗业丐丑丒丐 <>8__1; //Field offset: 0x30
		private Action <onChestHided>5__2; //Field offset: 0x38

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
		public 丄七且上七三不丝丌(int <>1__state) { }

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
	private sealed class 丅丕世东下下丅业丏 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public OneChestGameEventView <>4__this; //Field offset: 0x20
		public int containerId; //Field offset: 0x28
		private UICenterOnChild <centerOnChild>5__2; //Field offset: 0x30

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
		public 丅丕世东下下丅业丏(int <>1__state) { }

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
	private sealed class 三一丟丗业丐丑丒丐
	{
		public bool fillUpdated; //Field offset: 0x10

		public 三一丟丗业丐丑丒丐() { }

		internal void 丗下下东世丆丟七丁() { }

	}

	[CompilerGenerated]
	private sealed class 丐丒丗下丝丑不丄丁 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public 业丕丆三丁丏丒且丒 gameEvent; //Field offset: 0x20
		public OneChestGameEventView <>4__this; //Field offset: 0x28
		public bool playChangeAnimationIfPossible; //Field offset: 0x30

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
		public 丐丒丗下丝丑不丄丁(int <>1__state) { }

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
	private sealed class 丒业七丙丙一丙丟丁
	{
		public OneChestGameEventView <>4__this; //Field offset: 0x10
		public bool waitHideChests; //Field offset: 0x18
		public Action onChestsClose; //Field offset: 0x20
		public Action hideChest; //Field offset: 0x28
		public Action <>9__2; //Field offset: 0x30

		public 丒业七丙丙一丙丟丁() { }

		internal void 丆丕丏丄丁业东丆丆() { }

		internal void 世丛丒且丆丏万丗下() { }

		internal void 东丕丙丝丆东丑丘丒() { }

	}

	private const string 七丑世丐丌丂且三万; //Field offset: 0x0
	private const string 丑且丐丐丗丂丄丂丛; //Field offset: 0x0
	private const string 专上丑万丂丛丆世丝; //Field offset: 0x0
	private const string 上丏三东丌业丈万丑; //Field offset: 0x0
	private const string 丒业丈丐不万上专专; //Field offset: 0x0
	private 业丕丆三丁丏丒且丒 丆丈丐丂东丆丅且七; //Field offset: 0xE0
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
	private bool <世专丛一且丐丞丕丄>k__BackingField; //Field offset: 0x124
	[CompilerGenerated]
	private bool <丙业丞丕丅丕丘丒七>k__BackingField; //Field offset: 0x125

	public virtual bool 丂三丈世丏丗七丈丙
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public virtual bool 专一万三万上一不丕
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public OneChestGameEventView() { }

	public virtual void CloseChests(Action 丌丌丈丗丑丅业丈丆, bool 丗丕丒丗不丏丛七丐 = false) { }

	[CompilerGenerated]
	public virtual bool get_AnyAnimationsPlaying() { }

	[CompilerGenerated]
	public virtual bool get_SpinActive() { }

	public void Hide() { }

	protected virtual void OnEnable() { }

	public virtual void Show(业丕丆三丁丏丒且丒 丒丐一世丁不与专万, bool 丗七丄丑丙丐丅丝丅 = false) { }

	public virtual void Shutdown() { }

	public virtual void SpinTo(int 丟且丕丕专业丛丝丙, List<GameEventItemData> 丒丈东专丙丒上且万) { }

	public void UpdateSpinButtonsAndChests() { }

	[IteratorStateMachine(typeof(丅丕世东下下丅业丏))]
	private IEnumerator 丂丛丟东丗丒且丄丑(int 丟且丕丕专业丛丝丙) { }

	private void 下丘丕万丕丒丁丏三() { }

	[IteratorStateMachine(typeof(丄七且上七三不丝丌))]
	private IEnumerator 与丈丄丛丒下东丟丌(bool 丈丁丈七业丆与与下) { }

	[CompilerGenerated]
	protected virtual void 丏丈丅丘丕下东丒与(bool 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void 丐丁丂丌业七三丕丈() { }

	[IteratorStateMachine(typeof(丐丒丗下丝丑不丄丁))]
	private IEnumerator 丕与七专丗与丝世世(业丕丆三丁丏丒且丒 丒丐一世丁不与专万, bool 丗七丄丑丙丐丅丝丅 = false) { }

	[CompilerGenerated]
	protected virtual void 世丞丌与丒东丐七丛(bool 丒丂丐丘丂三丅丐丕) { }

}
