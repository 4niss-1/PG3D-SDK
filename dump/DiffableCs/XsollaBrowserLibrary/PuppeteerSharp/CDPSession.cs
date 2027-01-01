namespace PuppeteerSharp;

internal class CDPSession : ICDPSession, ICDPConnection
{
	[CompilerGenerated]
	private struct <SendAsync>d__31`1 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
		public CDPSession <>4__this; //Field offset: 0x0
		public string method; //Field offset: 0x0
		public object args; //Field offset: 0x0
		private ConfiguredTaskAwaiter<JObject> <>u__1; //Field offset: 0x0

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SendAsync>d__32 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<JObject> <>t__builder; //Field offset: 0x8
		public CDPSession <>4__this; //Field offset: 0x20
		public string method; //Field offset: 0x28
		public bool waitForCallback; //Field offset: 0x30
		public object args; //Field offset: 0x38
		private int <id>5__2; //Field offset: 0x40
		private MessageTask <callback>5__3; //Field offset: 0x48
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x50
		private ConfiguredTaskAwaiter<JObject> <>u__2; //Field offset: 0x60

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly ConcurrentDictionary<int, MessageTask> _callbacks; //Field offset: 0x10
	[CompilerGenerated]
	private EventHandler<MessageEventArgs> MessageReceived; //Field offset: 0x18
	[CompilerGenerated]
	private EventHandler Disconnected; //Field offset: 0x20
	[CompilerGenerated]
	private EventHandler<SessionEventArgs> SessionAttached; //Field offset: 0x28
	[CompilerGenerated]
	private readonly TargetType <TargetType>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly string <Id>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private bool <IsClosed>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <CloseReason>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private Connection <Connection>k__BackingField; //Field offset: 0x50

	public event EventHandler Disconnected
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public event EventHandler<MessageEventArgs> MessageReceived
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public string CloseReason
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal Connection Connection
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public string Id
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsClosed
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public ILoggerFactory LoggerFactory
	{
		 get { } //Length: 30
	}

	public TargetType TargetType
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	internal CDPSession(Connection connection, TargetType targetType, string sessionId) { }

	[CompilerGenerated]
	public void add_Disconnected(EventHandler value) { }

	[CompilerGenerated]
	public void add_MessageReceived(EventHandler<MessageEventArgs> value) { }

	internal void Close(string closeReason) { }

	[CompilerGenerated]
	public string get_CloseReason() { }

	[CompilerGenerated]
	internal Connection get_Connection() { }

	[CompilerGenerated]
	public string get_Id() { }

	[CompilerGenerated]
	public bool get_IsClosed() { }

	public ILoggerFactory get_LoggerFactory() { }

	[CompilerGenerated]
	public TargetType get_TargetType() { }

	internal void OnMessage(ConnectionResponse obj) { }

	internal void OnSessionAttached(CDPSession session) { }

	[CompilerGenerated]
	public void remove_Disconnected(EventHandler value) { }

	[CompilerGenerated]
	public void remove_MessageReceived(EventHandler<MessageEventArgs> value) { }

	internal void Send(string method, object args = null) { }

	[AsyncStateMachine(typeof(<SendAsync>d__31`1))]
	public Task<T> SendAsync(string method, object args = null) { }

	[AsyncStateMachine(typeof(<SendAsync>d__32))]
	public Task<JObject> SendAsync(string method, object args = null, bool waitForCallback = true) { }

	[CompilerGenerated]
	private void set_CloseReason(string value) { }

	[CompilerGenerated]
	private void set_Connection(Connection value) { }

	[CompilerGenerated]
	internal void set_IsClosed(bool value) { }

}
