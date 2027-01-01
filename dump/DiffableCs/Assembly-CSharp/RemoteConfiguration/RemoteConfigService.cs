namespace RemoteConfiguration;

internal sealed class RemoteConfigService
{
	[CompilerGenerated]
	private struct 丂丁丙丂丗世丗丐万 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Task fetching; //Field offset: 0x20
		public RemoteConfigService <>4__this; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct 丏丁丌业丙丐世丌丛 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RemoteConfigService <>4__this; //Field offset: 0x20
		private Task <fetching>5__2; //Field offset: 0x28
		private TaskAwaiter<bool> <>u__1; //Field offset: 0x30
		private TaskAwaiter<Task> <>u__2; //Field offset: 0x38
		private TaskAwaiter <>u__3; //Field offset: 0x40

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string 七丒丌丟丞丌丝丅世; //Field offset: 0x0
	private const int 不丅且世与丒且东丌; //Field offset: 0x0
	private static RemoteConfigService 丈专丑丂丝丘丕世丏; //Field offset: 0x0
	private static SynchronizationContext 丑丈业三丄上丞丏丙; //Field offset: 0x8
	private readonly 丗丘丄丈且丞丛丙七 丘与且丝世丝东专丕; //Field offset: 0x10
	private readonly TaskCompletionSource<bool> 丛丙丐且丝丅丏世丄; //Field offset: 0x18
	private bool 丆丛丈丙一丏万丅丌; //Field offset: 0x20
	[CompilerGenerated]
	private Action 丘丄丒不世世万丂丒; //Field offset: 0x28

	internal event Action 丘丄丒不世世万丂丒
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	internal Task<bool> 丈业三丝丛不丕丝专
	{
		 get { } //Length: 61
	}

	internal static RemoteConfigService 丞丙丞丈东丝丛丅专
	{
		 get { } //Length: 447
	}

	private RemoteConfigService() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	private static void Bootstrap() { }

	internal Task<bool> 丂丄丟丑丗丂丈丕丘() { }

	private void 丌与丐丟业丒丛世丈() { }

	internal static RemoteConfigService 与丟丏丏丌丛丟专丝() { }

	[AsyncStateMachine(typeof(丏丁丌业丙丐世丌丛))]
	internal Task 丏东丗七丕三三东世() { }

	[AsyncStateMachine(typeof(丂丁丙丂丗世丗丐万))]
	private Task 丗丆丏丘一丐丌丕丐(Task 丁丌不丝世业丑丒世) { }

	private static 万丂丆万丄丗丝业丅 丕上不丏丗业专丒丙() { }

	[CompilerGenerated]
	internal void 世丈一丌丙丗世丘七(Action 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void 世丏丘丕丏丏不业丙(object 丝一丗丂万丂下七丂) { }

	[CompilerGenerated]
	internal void 丘丘丞专丗丗丐丐丄(Action 丁丗世下七丒丑丏丒) { }

	private void 丙丟七丒三三丗丝七() { }

	internal string 丛丞业丗丙丌下丅丘(string 丈丟丐与三丕丈万七) { }

}
