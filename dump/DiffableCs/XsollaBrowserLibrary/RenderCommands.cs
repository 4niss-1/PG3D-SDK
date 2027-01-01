//Type is in global namespace

internal class RenderCommands : IBrowserRender
{
	private class GetScreenshot : IBrowserCommand
	{
		[CompilerGenerated]
		private struct <IBrowserCommand-Perform>d__2 : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public IPage browserPage; //Field offset: 0x20
			public GetScreenshot <>4__this; //Field offset: 0x28
			private TaskAwaiter<byte[]> <>u__1; //Field offset: 0x30

			private void MoveNext() { }

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private readonly Action<byte[]> callback; //Field offset: 0x10

		public GetScreenshot(Action<byte[]> callback = null) { }

		[AsyncStateMachine(typeof(<IBrowserCommand-Perform>d__2))]
		private Task IBrowserCommand.Perform(IPage browserPage) { }

	}

	private class ViewportCommand : IBrowserCommand
	{
		[CompilerGenerated]
		private struct <IBrowserCommand-Perform>d__4 : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public ViewportCommand <>4__this; //Field offset: 0x20
			public IPage browserPage; //Field offset: 0x28
			private TaskAwaiter <>u__1; //Field offset: 0x30

			private void MoveNext() { }

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private readonly int Width; //Field offset: 0x10
		private readonly int Height; //Field offset: 0x14
		private readonly Action<int, int> callback; //Field offset: 0x18

		public ViewportCommand(int width, int height, Action<int, int> callback = null) { }

		[AsyncStateMachine(typeof(<IBrowserCommand-Perform>d__4))]
		private Task IBrowserCommand.Perform(IPage browserPage) { }

	}


	public RenderCommands() { }

	private IBrowserCommand IBrowserRender.GetScreenshot(Action<byte[]> callback) { }

	private IBrowserCommand IBrowserRender.SetViewport(int Width, int Height, Action<int, int> callback) { }

}
