//Type is in global namespace

public class ImposterVoteResultUi : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丐业丅与与丅上七万 : IEnumerator<object>, IEnumerator, IDisposable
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
		public 丐业丅与与丅上七万(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

		private void 丝丁下丗东丅丆业丘() { }

	}

	[CompilerGenerated]
	private sealed class 丙丆三丌丂专七一丛 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public UILabel label; //Field offset: 0x20
		public string text; //Field offset: 0x28
		public float speed; //Field offset: 0x30
		public ImposterVoteResultUi <>4__this; //Field offset: 0x38
		private WaitForSecondsRealtime <waitCoroutine>5__2; //Field offset: 0x40
		private int <i>5__3; //Field offset: 0x48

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
		public 丙丆三丌丂专七一丛(int <>1__state) { }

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
	private sealed class 丙丈业丒不丕丌丂丆
	{
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"imposter", "avatar", "name"})]
		public ValueTuple<bool, string, string> playerData; //Field offset: 0x10

		public 丙丈业丒不丕丌丂丆() { }

		internal bool 世下且丆专三丌丙丏(ValueTuple<string, Color32> x) { }

	}

	private static readonly int 丞丗七丁丞世丞三丅; //Field offset: 0x0
	private static readonly int 丆丛不丙且丝丄与丁; //Field offset: 0x4
	private static readonly int 七专世不丏丌七丈下; //Field offset: 0x8
	private static readonly int 上丏丅与丝丐丑一万; //Field offset: 0xC
	private static readonly int 上丈与丕丛丒上不丛; //Field offset: 0x10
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
	private ImposterVoteController 下七业丙下上丄下丈; //Field offset: 0xA0
	private bool 上丂丞丒丝不丛丂与; //Field offset: 0xA8
	private bool 三丑世丗丒丑且一丏; //Field offset: 0xA9
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"imposter", "avatar", "name"})]
	private Dictionary<int, ValueTuple<bool, string, string>> 丈专万三且丅一一丐; //Field offset: 0xB0

	private static ImposterVoteResultUi() { }

	public ImposterVoteResultUi() { }

	public void OnCanExitAnimationEvent() { }

	private void OnDisable() { }

	public void OnPrintTextAnimationEvent() { }

	[IteratorStateMachine(typeof(丙丆三丌丂专七一丛))]
	private IEnumerator 丆丗下且一丈万丒丁(float 三与丛业三上丝丐丑, string 丄七丏丝万万丈三且, UILabel 东丄丗丕丆丅丟丌丑) { }

	[CompilerGenerated]
	private bool 三丏丁上丈不丌与专() { }

	private void 丌丟丏万丅业不丐丌() { }

	internal void 专丅丁丄万丐丝丂业() { }

	[IteratorStateMachine(typeof(丐业丅与与丅上七万))]
	private IEnumerator 世丁丈世丐丌不丌丁(int 丁丗丌丄世三业丌上, Action 丁丈丆下丂丄丕丄一) { }

	internal void 世丈丝丘丐一专丟丅(ImposterVoteController 丄东丞丘万一丕三丁) { }

	[CompilerGenerated]
	private bool 丛丝东丌专三丟不与() { }

	private void 东丏与丘丛丝丌七东() { }

}
