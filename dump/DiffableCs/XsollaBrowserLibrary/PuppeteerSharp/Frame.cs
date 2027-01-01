namespace PuppeteerSharp;

internal class Frame : IFrame
{
	[CompilerGenerated]
	private struct <GetExecutionContextAsync>d__65 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IExecutionContext> <>t__builder; //Field offset: 0x8
		public Frame <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter<ExecutionContext> <>u__1; //Field offset: 0x28

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly List<IFrame> _childFrames; //Field offset: 0x10
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Url>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <Detached>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private IFrame <ParentFrame>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <Id>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly FrameManager <FrameManager>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <LoaderId>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly List<string> <LifecycleEvents>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private string <NavigationURL>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private DOMWorld <MainWorld>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private DOMWorld <SecondaryWorld>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private CDPSession <Client>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private bool <HasStartedLoading>k__BackingField; //Field offset: 0x78

	public List<IFrame> ChildFrames
	{
		 get { } //Length: 193
	}

	internal CDPSession Client
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool Detached
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	internal FrameManager FrameManager
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal bool HasStartedLoading
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public string Id
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public bool IsOopFrame
	{
		 get { } //Length: 34
	}

	internal List<string> LifecycleEvents
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal string LoaderId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	internal DOMWorld MainWorld
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private string Name
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	private string NavigationURL
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IFrame ParentFrame
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal DOMWorld SecondaryWorld
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public string Url
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal Frame(FrameManager frameManager, Frame parentFrame, string frameId, CDPSession client) { }

	internal void AddChildFrame(Frame frame) { }

	internal void Detach() { }

	public Task<T> EvaluateExpressionAsync(string script) { }

	public List<IFrame> get_ChildFrames() { }

	[CompilerGenerated]
	internal CDPSession get_Client() { }

	[CompilerGenerated]
	internal FrameManager get_FrameManager() { }

	[CompilerGenerated]
	internal bool get_HasStartedLoading() { }

	[CompilerGenerated]
	public string get_Id() { }

	public bool get_IsOopFrame() { }

	[CompilerGenerated]
	internal List<string> get_LifecycleEvents() { }

	[CompilerGenerated]
	internal string get_LoaderId() { }

	[CompilerGenerated]
	internal DOMWorld get_MainWorld() { }

	[CompilerGenerated]
	public IFrame get_ParentFrame() { }

	[CompilerGenerated]
	internal DOMWorld get_SecondaryWorld() { }

	[CompilerGenerated]
	public string get_Url() { }

	[AsyncStateMachine(typeof(<GetExecutionContextAsync>d__65))]
	public Task<IExecutionContext> GetExecutionContextAsync() { }

	public Task<IResponse> GoToAsync(string url, NavigationOptions options) { }

	internal void Navigated(FramePayload framePayload) { }

	internal void NavigatedWithinDocument(string url) { }

	internal void OnLifecycleEvent(string loaderId, string name) { }

	internal void OnLoadingStarted() { }

	internal void OnLoadingStopped() { }

	internal void RemoveChildFrame(Frame frame) { }

	[CompilerGenerated]
	private void set_Client(CDPSession value) { }

	[CompilerGenerated]
	public void set_Detached(bool value) { }

	[CompilerGenerated]
	private void set_HasStartedLoading(bool value) { }

	[CompilerGenerated]
	internal void set_Id(string value) { }

	[CompilerGenerated]
	internal void set_LoaderId(string value) { }

	[CompilerGenerated]
	private void set_MainWorld(DOMWorld value) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

	[CompilerGenerated]
	private void set_NavigationURL(string value) { }

	[CompilerGenerated]
	private void set_ParentFrame(IFrame value) { }

	[CompilerGenerated]
	private void set_SecondaryWorld(DOMWorld value) { }

	[CompilerGenerated]
	private void set_Url(string value) { }

	internal void UpdateClient(CDPSession client) { }

	public Task<IJSHandle> WaitForFunctionAsync(string script, WaitForFunctionOptions options, object[] args) { }

}
