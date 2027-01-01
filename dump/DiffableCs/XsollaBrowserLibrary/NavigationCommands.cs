//Type is in global namespace

internal class NavigationCommands : IBrowserNavigation
{
	public class GoBackCommand : IBrowserCommand
	{
		[CompilerGenerated]
		private struct <IBrowserCommand-Perform>d__2 : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public IPage browserPage; //Field offset: 0x20
			public GoBackCommand <>4__this; //Field offset: 0x28
			private TaskAwaiter<IResponse> <>u__1; //Field offset: 0x30

			private void MoveNext() { }

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private readonly Action<string> callback; //Field offset: 0x10

		public GoBackCommand(Action<string> callback = null) { }

		[AsyncStateMachine(typeof(<IBrowserCommand-Perform>d__2))]
		private Task IBrowserCommand.Perform(IPage browserPage) { }

	}

	public class GoForwardCommand : IBrowserCommand
	{
		[CompilerGenerated]
		private struct <IBrowserCommand-Perform>d__2 : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public IPage browserPage; //Field offset: 0x20
			public GoForwardCommand <>4__this; //Field offset: 0x28
			private TaskAwaiter<IResponse> <>u__1; //Field offset: 0x30

			private void MoveNext() { }

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private readonly Action<string> callback; //Field offset: 0x10

		public GoForwardCommand(Action<string> callback = null) { }

		[AsyncStateMachine(typeof(<IBrowserCommand-Perform>d__2))]
		private Task IBrowserCommand.Perform(IPage browserPage) { }

	}

	public class GoToCommand : IBrowserCommand
	{
		[CompilerGenerated]
		private struct <IBrowserCommand-Perform>d__3 : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public IPage browserPage; //Field offset: 0x20
			public GoToCommand <>4__this; //Field offset: 0x28
			private TaskAwaiter<IResponse> <>u__1; //Field offset: 0x30

			private void MoveNext() { }

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private readonly Action<string> callback; //Field offset: 0x10
		private readonly string url; //Field offset: 0x18

		public GoToCommand(string url, Action<string> callback = null) { }

		[AsyncStateMachine(typeof(<IBrowserCommand-Perform>d__3))]
		private Task IBrowserCommand.Perform(IPage browserPage) { }

	}

	public class SetOnAlertListenerCommand : IBrowserCommand
	{
		[CompilerGenerated]
		private struct <IBrowserCommand-Perform>d__2 : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public IPage browserPage; //Field offset: 0x20
			public SetOnAlertListenerCommand <>4__this; //Field offset: 0x28

			private void MoveNext() { }

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private readonly Action<Dialog> callback; //Field offset: 0x10

		public SetOnAlertListenerCommand(Action<Dialog> callback = null) { }

		[CompilerGenerated]
		private void <IBrowserCommand.Perform>b__2_0(object sender, DialogEventArgs args) { }

		[AsyncStateMachine(typeof(<IBrowserCommand-Perform>d__2))]
		private Task IBrowserCommand.Perform(IPage browserPage) { }

	}

	public class SetOnPopupListenerCommand : IBrowserCommand
	{
		[CompilerGenerated]
		private struct <IBrowserCommand-Perform>d__2 : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public IPage browserPage; //Field offset: 0x20
			public SetOnPopupListenerCommand <>4__this; //Field offset: 0x28

			private void MoveNext() { }

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private readonly Action<string> callback; //Field offset: 0x10

		public SetOnPopupListenerCommand(Action<string> callback = null) { }

		[CompilerGenerated]
		private void <IBrowserCommand.Perform>b__2_0(object sender, PopupEventArgs args) { }

		[AsyncStateMachine(typeof(<IBrowserCommand-Perform>d__2))]
		private Task IBrowserCommand.Perform(IPage browserPage) { }

	}

	public class UrlCommand : IBrowserCommand
	{
		[CompilerGenerated]
		private struct <IBrowserCommand-Perform>d__2 : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public UrlCommand <>4__this; //Field offset: 0x20
			public IPage browserPage; //Field offset: 0x28

			private void MoveNext() { }

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private Action<string> _callback; //Field offset: 0x10

		public UrlCommand(Action<string> callback) { }

		[AsyncStateMachine(typeof(<IBrowserCommand-Perform>d__2))]
		private Task IBrowserCommand.Perform(IPage browserPage) { }

	}


	public NavigationCommands() { }

	private IBrowserCommand IBrowserNavigation.Back(Action<string> callback) { }

	private IBrowserCommand IBrowserNavigation.Forward(Action<string> callback) { }

	private IBrowserCommand IBrowserNavigation.GetUrl(Action<string> callback) { }

	private IBrowserCommand IBrowserNavigation.To(string url, Action<string> callback) { }

	public IBrowserCommand SetOnAlertListener(Action<Dialog> callback) { }

	public IBrowserCommand SetOnPopupListener(Action<string> callback) { }

}
