//Type is in global namespace

internal sealed class TaskUIImposterModeTransgerData : TaskUIImposterModeAbstract
{
	[CompilerGenerated]
	private sealed class 与上丂丛丐丂一丑丞 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TaskUIImposterModeTransgerData <>4__this; //Field offset: 0x20
		private int <days>5__2; //Field offset: 0x28
		private int <hours>5__3; //Field offset: 0x2C
		private int <mins>5__4; //Field offset: 0x30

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
		public 与上丂丛丐丂一丑丞(int <>1__state) { }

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
	private float barTime; //Field offset: 0x68
	[SerializeField]
	private UISprite progressBar; //Field offset: 0x70
	[SerializeField]
	private UILabel timerLabel; //Field offset: 0x78
	[SerializeField]
	private UILabel percentLabel; //Field offset: 0x80
	[SerializeField]
	private GameObject state_Initial; //Field offset: 0x88
	[SerializeField]
	private GameObject state_Bar; //Field offset: 0x90
	[SerializeField]
	private GameObject completeMessage; //Field offset: 0x98
	private float 丁万丝丏丐丗丑与不; //Field offset: 0xA0
	public AudioClip fillingClip; //Field offset: 0xA8
	public AudioSource audioSource; //Field offset: 0xB0
	private Coroutine 丐上丛与东三与上丟; //Field offset: 0xB8

	public TaskUIImposterModeTransgerData() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public void U_OnStartButtonPressed() { }

	private void 丅七不东丑不丙丒丐() { }

	[IteratorStateMachine(typeof(与上丂丛丐丂一丑丞))]
	private IEnumerator 世丒东上下丒丁丐且() { }

	protected override void 丙丟丟丕专丙下丅三() { }

	protected override void 业丕丟丁不专一万丟() { }

}
