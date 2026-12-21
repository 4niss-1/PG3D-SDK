//Type is in global namespace

public class ImposterVoteResultUi : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丈丘丆丕丌世丘丝东
	{
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"imposter", "avatar", "name"})]
		public ValueTuple<Boolean, String, String> playerData; //Field offset: 0x10

		public 丈丘丆丕丌世丘丝东() { }

		internal bool 一丆丝下丏丌丂丝丗(ValueTuple<String, Color32> x) { }

	}

	[CompilerGenerated]
	private sealed class 上丄一丈丝世丟万丂 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ImposterVoteResultUi <>4__this; //Field offset: 0x20
		public int voteResult; //Field offset: 0x28
		public Action onComplete; //Field offset: 0x30
		private bool <delayTwoPrints>5__2; //Field offset: 0x38
		private bool <imposterFound>5__3; //Field offset: 0x39
		private bool <voteForPlayer>5__4; //Field offset: 0x3A
		private string <topText>5__5; //Field offset: 0x40
		private string <centerText>5__6; //Field offset: 0x48
		private string <bottomText>5__7; //Field offset: 0x50
		private Enumerator<UILabel> <>7__wrap7; //Field offset: 0x58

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
		public 上丄一丈丝世丟万丂(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 业丝一丆丅丟不东一() { }

	}

	[CompilerGenerated]
	private sealed class 丕丅丂专丒丑丑丈丞 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UILabel label; //Field offset: 0x20
		public string text; //Field offset: 0x28
		public float speed; //Field offset: 0x30
		public ImposterVoteResultUi <>4__this; //Field offset: 0x38
		private WaitForSecondsRealtime <waitCoroutine>5__2; //Field offset: 0x40
		private int <i>5__3; //Field offset: 0x48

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
		public 丕丅丂专丒丑丑丈丞(int <>1__state) { }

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

	private static readonly int 三丁丅丘丅丈不丌丝; //Field offset: 0x0
	private static readonly int 丆丝丞丝且丙丌且下; //Field offset: 0x4
	private static readonly int 丙万业丌丄七万丐下; //Field offset: 0x8
	private static readonly int 丑丞丙丐丄丒丐丂丒; //Field offset: 0xC
	private static readonly int 丟万丞丑丂东丄丗丈; //Field offset: 0x10
	[SerializeField]
	private UILabel _topTextLabel; //Field offset: 0x50
	[SerializeField]
	private UILabel _bottomTextLabel; //Field offset: 0x58
	[SerializeField]
	private List<UILabel> _centerTextLabel; //Field offset: 0x60
	[SerializeField]
	private Animator _animator; //Field offset: 0x68
	[SerializeField]
	private UITextureMasked _playerTexture; //Field offset: 0x70
	[SerializeField]
	private GameObject _crossGameObject; //Field offset: 0x78
	[SerializeField]
	private GameObject _imposterStampGameObject; //Field offset: 0x80
	[SerializeField]
	private UISprite _playerColoredBackground; //Field offset: 0x88
	[Header("Задержка между символами")]
	[Range(0, 1)]
	[SerializeField]
	private float _textPrintDelay; //Field offset: 0x90
	[Header("Sound fx")]
	[SerializeField]
	private AudioClip resultSound; //Field offset: 0x98
	private ImposterVoteController 丛且下上丅七东丞东; //Field offset: 0xA0
	private bool 丌丝下与专丗业丝七; //Field offset: 0xA8
	private bool 丂不丈丟三丝万丞丙; //Field offset: 0xA9
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"imposter", "avatar", "name"})]
	private Dictionary<Int32, ValueTuple`3<Boolean, String, String>> 丗丏上丌丂丙丏丟一; //Field offset: 0xB0

	private static ImposterVoteResultUi() { }

	public ImposterVoteResultUi() { }

	public void OnCanExitAnimationEvent() { }

	private void OnDisable() { }

	public void OnPrintTextAnimationEvent() { }

	internal void 丌业东丛丁业七且丏(ImposterVoteController 丟丑丙丅丌业丆丂丆) { }

	[CompilerGenerated]
	private bool 不丗丗万三丙丗万三() { }

	[CompilerGenerated]
	private bool 丗一丂不与专三三丗() { }

	private void 丘一下丈丝丞丕丌东() { }

	private void 业丈与丕丘丂丟丆丂() { }

	[IteratorStateMachine(typeof(丕丅丂专丒丑丑丈丞))]
	private IEnumerator 业丝丞丕丐不上丂丘(float 万丐丙丝下丛丁丛业, string 丁业丞万丌丄丘丕上, UILabel 七万丆东丒丂丐丈丂) { }

	internal void 丝三业世丛丄下丗丙() { }

	[IteratorStateMachine(typeof(上丄一丈丝世丟万丂))]
	private IEnumerator 丝专丙下东丘万上丞(int 丝丐专丆丄上上丛丁, Action 七且丏丁专世三丕丕) { }

}
