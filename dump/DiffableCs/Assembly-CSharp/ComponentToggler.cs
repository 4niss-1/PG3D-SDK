//Type is in global namespace

internal sealed class ComponentToggler : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 万丘一一丑业丞业丙 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ComponentToggler <>4__this; //Field offset: 0x20
		private int <framesLeft>5__2; //Field offset: 0x28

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
		public 万丘一一丑业丞业丙(int <>1__state) { }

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

	internal enum 不丛与丛丐七丌丂丙 : int
	{
		None = 0,
		OnAwake = 1,
		OnStart = 2,
		OnEnable = 3,
	}

	public int delyInFrames; //Field offset: 0x50
	public 不丛与丛丐七丌丂丙 trigger; //Field offset: 0x54
	public List<MonoBehaviour> components; //Field offset: 0x58
	private Coroutine 丑丘丏丘丌丄业上丐; //Field offset: 0x60

	public ComponentToggler() { }

	private void Awake() { }

	private void OnEnable() { }

	private void Start() { }

	public void Toggle() { }

	private void 丌丛丆业与丏丐一丞() { }

	private void 丏丑世丟丒丄下丈三() { }

	[IteratorStateMachine(typeof(万丘一一丑业丞业丙))]
	private IEnumerator 业三丅世丒丂丙下世() { }

}
