//Type is in global namespace

internal sealed class ScriptController : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丒丏丅丐上丘丏丂一 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ScriptController <>4__this; //Field offset: 0x20
		private Enumerator<ScriptData> <>7__wrap1; //Field offset: 0x28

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
		public 丒丏丅丐上丘丏丂一(int <>1__state) { }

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

	private const string 万丄上与七丒丈三一; //Field offset: 0x0
	[SerializeField]
	private AudioSource audioSource; //Field offset: 0x50
	[SerializeField]
	private ScriptContainer script; //Field offset: 0x58
	[SerializeField]
	private Text subtitlesText; //Field offset: 0x60
	[Header("Picture settings")]
	[SerializeField]
	private RectTransform rect; //Field offset: 0x68
	[SerializeField]
	private float speed; //Field offset: 0x70
	[SerializeField]
	private GameObject skipButton; //Field offset: 0x78
	private Coroutine 东丙丈丟丘丏丅丄丈; //Field offset: 0x80
	private bool 丗丌丕七丏丗丂七丑; //Field offset: 0x88

	public ScriptController() { }

	public void SkipButton() { }

	private void Start() { }

	private void Update() { }

	private void 业丌上与丆东丒丅丌() { }

	[IteratorStateMachine(typeof(丒丏丅丐上丘丏丂一))]
	private IEnumerator 丟万丅丅丞丐专丂丈() { }

}
