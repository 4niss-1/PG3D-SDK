namespace PuppeteerSharp;

[JsonConverter(typeof(JSHandleMethodConverter))]
internal class JSHandle : IJSHandle, IAsyncDisposable
{
	[CompilerGenerated]
	private struct <DisposeAsync>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncValueTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public JSHandle <>4__this; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetPropertiesAsync>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Dictionary<string, IJSHandle>> <>t__builder; //Field offset: 0x8
		public JSHandle <>4__this; //Field offset: 0x20
		private ConfiguredTaskAwaiter<RuntimeGetPropertiesResponse> <>u__1; //Field offset: 0x28

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private readonly ExecutionContext <ExecutionContext>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <Disposed>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly RemoteObject <RemoteObject>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly CDPSession <Client>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ILogger <Logger>k__BackingField; //Field offset: 0x30

	internal CDPSession Client
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool Disposed
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public ExecutionContext ExecutionContext
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	protected ILogger Logger
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private IExecutionContext PuppeteerSharp.IJSHandle.ExecutionContext
	{
		 get { } //Length: 5
	}

	public RemoteObject RemoteObject
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal JSHandle(ExecutionContext context, CDPSession client, RemoteObject remoteObject) { }

	[AsyncStateMachine(typeof(<DisposeAsync>d__23))]
	public ValueTask DisposeAsync() { }

	public Task<IJSHandle> EvaluateFunctionHandleAsync(string pageFunction, object[] args) { }

	[CompilerGenerated]
	internal CDPSession get_Client() { }

	[CompilerGenerated]
	public bool get_Disposed() { }

	[CompilerGenerated]
	public ExecutionContext get_ExecutionContext() { }

	[CompilerGenerated]
	protected ILogger get_Logger() { }

	[CompilerGenerated]
	public RemoteObject get_RemoteObject() { }

	[AsyncStateMachine(typeof(<GetPropertiesAsync>d__20))]
	public Task<Dictionary<string, IJSHandle>> GetPropertiesAsync() { }

	private IExecutionContext PuppeteerSharp.IJSHandle.get_ExecutionContext() { }

	[CompilerGenerated]
	private void set_Disposed(bool value) { }

	public override string ToString() { }

}
