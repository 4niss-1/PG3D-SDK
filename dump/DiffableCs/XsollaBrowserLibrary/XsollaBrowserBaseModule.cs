//Type is in global namespace

public class XsollaBrowserBaseModule : MonoBehaviour, IXsollaBaseModule, IDisposable
{
	[CompilerGenerated]
	private sealed class <InitCoroutine>d__12 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public XsollaBrowserBaseModule <>4__this; //Field offset: 0x20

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
		public <InitCoroutine>d__12(int <>1__state) { }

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
	private Action<string> LogEvent; //Field offset: 0x20
	[CompilerGenerated]
	private IBrowserDriver <Driver>k__BackingField; //Field offset: 0x28
	protected XsollaBrowser browser; //Field offset: 0x30
	protected MainThreadCallback mainThreadCallback; //Field offset: 0x38

	public event Action<string> LogEvent
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	protected IBrowserDriver Driver
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public XsollaBrowserBaseModule() { }

	[CompilerGenerated]
	private bool <InitCoroutine>b__12_0() { }

	[CompilerGenerated]
	public void add_LogEvent(Action<string> value) { }

	protected void Awake() { }

	public void Dispose() { }

	[CompilerGenerated]
	protected IBrowserDriver get_Driver() { }

	[IteratorStateMachine(typeof(<InitCoroutine>d__12))]
	private IEnumerator InitCoroutine() { }

	private bool Initialize() { }

	private void IXsollaBaseModule.SetDriver(IBrowserDriver driver) { }

	protected virtual void Log(string message, int lineNumber = 0, string caller = null) { }

	protected virtual void OnDestroy() { }

	[CompilerGenerated]
	public void remove_LogEvent(Action<string> value) { }

	[CompilerGenerated]
	private void set_Driver(IBrowserDriver value) { }

}
