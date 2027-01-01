//Type is in global namespace

public class XsollaBrowserNavigation : XsollaBrowserBaseModule, IXsollaBrowserNavigation
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public string url; //Field offset: 0x10
		public XsollaBrowserNavigation <>4__this; //Field offset: 0x18
		public IXsollaBrowser browser; //Field offset: 0x20

		public <>c__DisplayClass8_0() { }

		internal void <UrlChangeCoroutine>b__0(string newUrl) { }

	}

	[CompilerGenerated]
	private sealed class <UrlChangeCoroutine>d__8 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public string url; //Field offset: 0x20
		public XsollaBrowserNavigation <>4__this; //Field offset: 0x28
		public IXsollaBrowser browser; //Field offset: 0x30
		private <>c__DisplayClass8_0 <>8__1; //Field offset: 0x38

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
		public <UrlChangeCoroutine>d__8(int <>1__state) { }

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

	private Dictionary<object, Action<IXsollaBrowser, string>> subscribers; //Field offset: 0x40
	[CompilerGenerated]
	private Action<IXsollaBrowser, string> urlChangedEvent; //Field offset: 0x48

	private event Action<IXsollaBrowser, string> urlChangedEvent
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action<IXsollaBrowser, string> UrlChangedEvent
	{
		 add { } //Length: 306
		 remove { } //Length: 327
	}

	public XsollaBrowserNavigation() { }

	[CompilerGenerated]
	private void add_urlChangedEvent(Action<IXsollaBrowser, string> value) { }

	public void add_UrlChangedEvent(Action<IXsollaBrowser, string> value) { }

	public void Back(Action<string> callback = null) { }

	public void Forward(Action<string> callback = null) { }

	private void IXsollaBrowserNavigation.GetUrl(Action<string> callback) { }

	private void IXsollaBrowserNavigation.To(string url, Action<string> callback) { }

	[CompilerGenerated]
	private void remove_urlChangedEvent(Action<IXsollaBrowser, string> value) { }

	public void remove_UrlChangedEvent(Action<IXsollaBrowser, string> value) { }

	public void SetOnAlertListener(Action<Dialog> callback) { }

	public void SetOnPopupListener(Action<string> callback) { }

	protected virtual void Start() { }

	[IteratorStateMachine(typeof(<UrlChangeCoroutine>d__8))]
	private IEnumerator UrlChangeCoroutine(IXsollaBrowser browser, string url) { }

}
