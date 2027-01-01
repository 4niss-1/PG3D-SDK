//Type is in global namespace

public class XsollaBrowser : MonoBehaviour, IXsollaBrowser
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		public Action<XsollaBrowserDialog> callback; //Field offset: 0x10

		public <>c__DisplayClass26_0() { }

		internal void <SetDialogHandler>b__0(Dialog dialog) { }

	}

	private XsollaBrowserDriver Driver; //Field offset: 0x20
	private XsollaBrowserRenderer browserRenderer; //Field offset: 0x28
	private XsollaBrowserNavigation browserNavigation; //Field offset: 0x30
	private XsollaBrowserInput browserInput; //Field offset: 0x38
	private XsollaBrowserQuery browserQuery; //Field offset: 0x40
	private MainThreadCallback eventDispatcher; //Field offset: 0x48
	[CompilerGenerated]
	private Action<string> LogEvent; //Field offset: 0x50
	[CompilerGenerated]
	private Action<int> FetchingBrowserEvent; //Field offset: 0x58
	[CompilerGenerated]
	private int <FetchingProgress>k__BackingField; //Field offset: 0x60

	public event Action<int> FetchingBrowserEvent
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event Action<string> LogEvent
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public int FetchingProgress
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public IXsollaBrowserInput Input
	{
		 get { } //Length: 64
	}

	public IXsollaBrowserNavigation Navigate
	{
		 get { } //Length: 64
	}

	public IXsollaBrowserQuery Query
	{
		 get { } //Length: 64
	}

	public IXsollaBrowserRender Render
	{
		 get { } //Length: 64
	}

	public XsollaBrowser() { }

	[CompilerGenerated]
	private void <Launch>b__25_0(string s) { }

	[CompilerGenerated]
	private void <Launch>b__25_1(int progress) { }

	[CompilerGenerated]
	private void <Launch>b__25_2(string s) { }

	[CompilerGenerated]
	private void <RegisterModule>b__28_0(string s) { }

	[CompilerGenerated]
	public void add_FetchingBrowserEvent(Action<int> value) { }

	[CompilerGenerated]
	public void add_LogEvent(Action<string> value) { }

	private void Awake() { }

	[CompilerGenerated]
	public int get_FetchingProgress() { }

	public IXsollaBrowserInput get_Input() { }

	public IXsollaBrowserNavigation get_Navigate() { }

	public IXsollaBrowserQuery get_Query() { }

	public IXsollaBrowserRender get_Render() { }

	private T InitializeModule(ref T obj, Action<T> callback = null) { }

	public void Launch(int viewWidth, int viewHeight, string browserPlatform, string browserPath, string browserRevision, string customUserAgent) { }

	private void Log(string message) { }

	private void OnDestroy() { }

	private void RegisterModule(IXsollaBaseModule module) { }

	[CompilerGenerated]
	public void remove_FetchingBrowserEvent(Action<int> value) { }

	[CompilerGenerated]
	public void remove_LogEvent(Action<string> value) { }

	[CompilerGenerated]
	private void set_FetchingProgress(int value) { }

	public void SetDialogHandler(Action<XsollaBrowserDialog> callback) { }

}
