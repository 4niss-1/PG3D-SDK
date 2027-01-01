//Type is in global namespace

internal class InputCommands : IBrowserInput
{
	protected class Keyboard : IBrowserKeyboardInput
	{
		private class KeyDownCommand : IBrowserCommand
		{
			[CompilerGenerated]
			private struct <IBrowserCommand-Perform>d__3 : IAsyncStateMachine
			{
				public int <>1__state; //Field offset: 0x0
				public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
				public IPage browserPage; //Field offset: 0x20
				public KeyDownCommand <>4__this; //Field offset: 0x28
				private TaskAwaiter <>u__1; //Field offset: 0x30

				private void MoveNext() { }

				[DebuggerHidden]
				private void SetStateMachine(IAsyncStateMachine stateMachine) { }

			}

			private readonly Action<string> callback; //Field offset: 0x10
			private readonly string key; //Field offset: 0x18

			public KeyDownCommand(string key, Action<string> callback = null) { }

			[AsyncStateMachine(typeof(<IBrowserCommand-Perform>d__3))]
			private Task IBrowserCommand.Perform(IPage browserPage) { }

		}

		private class KeyPressedCommand : IBrowserCommand
		{
			[CompilerGenerated]
			private struct <IBrowserCommand-Perform>d__3 : IAsyncStateMachine
			{
				public int <>1__state; //Field offset: 0x0
				public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
				public IPage browserPage; //Field offset: 0x20
				public KeyPressedCommand <>4__this; //Field offset: 0x28
				private TaskAwaiter <>u__1; //Field offset: 0x30

				private void MoveNext() { }

				[DebuggerHidden]
				private void SetStateMachine(IAsyncStateMachine stateMachine) { }

			}

			private readonly Action<string> callback; //Field offset: 0x10
			private readonly string key; //Field offset: 0x18

			public KeyPressedCommand(string key, Action<string> callback = null) { }

			[AsyncStateMachine(typeof(<IBrowserCommand-Perform>d__3))]
			private Task IBrowserCommand.Perform(IPage browserPage) { }

		}

		private class KeyUpCommand : IBrowserCommand
		{
			[CompilerGenerated]
			private struct <IBrowserCommand-Perform>d__3 : IAsyncStateMachine
			{
				public int <>1__state; //Field offset: 0x0
				public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
				public IPage browserPage; //Field offset: 0x20
				public KeyUpCommand <>4__this; //Field offset: 0x28
				private TaskAwaiter <>u__1; //Field offset: 0x30

				private void MoveNext() { }

				[DebuggerHidden]
				private void SetStateMachine(IAsyncStateMachine stateMachine) { }

			}

			private readonly Action<string> callback; //Field offset: 0x10
			private readonly string key; //Field offset: 0x18

			public KeyUpCommand(string key, Action<string> callback = null) { }

			[AsyncStateMachine(typeof(<IBrowserCommand-Perform>d__3))]
			private Task IBrowserCommand.Perform(IPage browserPage) { }

		}


		public Keyboard() { }

		private IBrowserCommand IBrowserKeyboardInput.KeyDown(string key, Action<string> callback) { }

		private IBrowserCommand IBrowserKeyboardInput.KeyUp(string key, Action<string> callback) { }

		private IBrowserCommand IBrowserKeyboardInput.PressKey(string key, Action<string> callback) { }

	}

	protected class Mouse : IBrowserMouseInput
	{
		private class ClickCommand : IBrowserCommand
		{
			[CompilerGenerated]
			private struct <IBrowserCommand-Perform>d__4 : IAsyncStateMachine
			{
				public int <>1__state; //Field offset: 0x0
				public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
				public IPage browserPage; //Field offset: 0x20
				public ClickCommand <>4__this; //Field offset: 0x28
				private TaskAwaiter <>u__1; //Field offset: 0x30

				private void MoveNext() { }

				[DebuggerHidden]
				private void SetStateMachine(IAsyncStateMachine stateMachine) { }

			}

			private readonly Action<decimal, decimal> callback; //Field offset: 0x10
			private readonly decimal x; //Field offset: 0x18
			private readonly decimal y; //Field offset: 0x28

			public ClickCommand(decimal x, decimal y, Action<decimal, decimal> callback = null) { }

			[AsyncStateMachine(typeof(<IBrowserCommand-Perform>d__4))]
			private Task IBrowserCommand.Perform(IPage browserPage) { }

		}

		private class MoveToCommand : IBrowserCommand
		{
			[CompilerGenerated]
			private struct <IBrowserCommand-Perform>d__4 : IAsyncStateMachine
			{
				public int <>1__state; //Field offset: 0x0
				public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
				public IPage browserPage; //Field offset: 0x20
				public MoveToCommand <>4__this; //Field offset: 0x28
				private TaskAwaiter <>u__1; //Field offset: 0x30

				private void MoveNext() { }

				[DebuggerHidden]
				private void SetStateMachine(IAsyncStateMachine stateMachine) { }

			}

			private readonly Action<decimal, decimal> callback; //Field offset: 0x10
			private readonly decimal x; //Field offset: 0x18
			private readonly decimal y; //Field offset: 0x28

			public MoveToCommand(decimal x, decimal y, Action<decimal, decimal> callback = null) { }

			[AsyncStateMachine(typeof(<IBrowserCommand-Perform>d__4))]
			private Task IBrowserCommand.Perform(IPage browserPage) { }

		}


		public Mouse() { }

		private IBrowserCommand IBrowserMouseInput.Click(decimal x, decimal y, Action<decimal, decimal> callback) { }

		private IBrowserCommand IBrowserMouseInput.MoveTo(decimal x, decimal y, Action<decimal, decimal> callback) { }

	}

	private IBrowserMouseInput mouse; //Field offset: 0x10
	private IBrowserKeyboardInput keyboard; //Field offset: 0x18

	private IBrowserKeyboardInput IBrowserInput.Keyboard
	{
		 get { } //Length: 106
	}

	private IBrowserMouseInput IBrowserInput.Mouse
	{
		 get { } //Length: 106
	}

	public InputCommands() { }

	private IBrowserKeyboardInput IBrowserInput.get_Keyboard() { }

	private IBrowserMouseInput IBrowserInput.get_Mouse() { }

}
