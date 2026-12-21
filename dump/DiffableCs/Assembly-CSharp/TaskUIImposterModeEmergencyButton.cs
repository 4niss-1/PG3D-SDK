//Type is in global namespace

internal sealed class TaskUIImposterModeEmergencyButton : TaskUIImposterModeAbstract
{
	[CompilerGenerated]
	private sealed class 世丌上丒丏丏丑业丒 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TaskUIImposterModeEmergencyButton <>4__this; //Field offset: 0x20
		private double <startPlayingTime>5__2; //Field offset: 0x28
		private string <formatStr>5__3; //Field offset: 0x30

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
		public 世丌上丒丏丏丑业丒(int <>1__state) { }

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

	private const string 丘丆一丄丐丟丒下丘; //Field offset: 0x0
	private const string 东丈三丂上与丟丞上; //Field offset: 0x0
	private const string 业不上下丒七下专丌; //Field offset: 0x0
	[SerializeField]
	private UILabel statusLabel; //Field offset: 0x68
	[SerializeField]
	private GameObject canBePressed; //Field offset: 0x70
	[SerializeField]
	private GameObject cannotBePressed; //Field offset: 0x78
	private Coroutine 上且丗下丟与下世一; //Field offset: 0x80

	public TaskUIImposterModeEmergencyButton() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public void StartVoting() { }

	public void U_PressStartVoting() { }

	[IteratorStateMachine(typeof(世丌上丒丏丏丑业丒))]
	private IEnumerator 丗丆上丘丈丛丑丆丏() { }

	protected virtual void 丙丑丆万丁丂丈下与() { }

	protected virtual void 丞丂专丞世丛七与丑() { }

}
