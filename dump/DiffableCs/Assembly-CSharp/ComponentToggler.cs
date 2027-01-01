//Type is in global namespace

internal sealed class ComponentToggler : PGBehaviour
{
	[CompilerGenerated]
	private sealed class 丅丂丁丌丑丅丗丑丝 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public ComponentToggler <>4__this; //Field offset: 0x20
		private int <framesLeft>5__2; //Field offset: 0x28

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
		public 丅丂丁丌丑丅丗丑丝(int <>1__state) { }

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

	public enum 丒丂丁丙东丂东丑丘
	{
		None = 0,
		OnAwake = 1,
		OnStart = 2,
		OnEnable = 3,
	}

	public int delyInFrames; //Field offset: 0x50
	public 丒丂丁丙东丂东丑丘 trigger; //Field offset: 0x54
	public List<MonoBehaviour> components; //Field offset: 0x58
	private Coroutine 下丑三万上丛不丑业; //Field offset: 0x60

	public ComponentToggler() { }

	private void Awake() { }

	private void OnEnable() { }

	private void Start() { }

	public void Toggle() { }

	private void 丅丒丄丅丂丌不万万() { }

	private void 上丅丙丒丞丄丈丄丏() { }

	[IteratorStateMachine(typeof(丅丂丁丌丑丅丗丑丝))]
	private IEnumerator 丝丘丗丅丑三丌丐一() { }

}
