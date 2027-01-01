//Type is in global namespace

internal sealed class DelayedEnable : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 且丞丌丕上丞三上丑 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public DelayedEnable <>4__this; //Field offset: 0x20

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
		public 且丞丌丕上丞三上丑(int <>1__state) { }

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
	private Behaviour target; //Field offset: 0x50
	[SerializeField]
	private float delay; //Field offset: 0x58

	public DelayedEnable() { }

	private void Start() { }

	[IteratorStateMachine(typeof(且丞丌丕上丞三上丑))]
	private IEnumerator 丒丒东一七丂丝三一() { }

}
