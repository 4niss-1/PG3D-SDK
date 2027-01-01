namespace System.Threading.Tasks;

internal sealed class ThreadPoolTaskScheduler : TaskScheduler
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__10_0(object s) { }

	}

	private static readonly ParameterizedThreadStart s_longRunningThreadWork; //Field offset: 0x0

	internal override bool RequiresAtomicStartTransition
	{
		 get { } //Length: 3
	}

	private static ThreadPoolTaskScheduler() { }

	internal ThreadPoolTaskScheduler() { }

	internal override bool get_RequiresAtomicStartTransition() { }

	internal override void NotifyWorkItemProgress() { }

	protected internal override void QueueTask(Task task) { }

	protected internal override bool TryDequeue(Task task) { }

	protected override bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued) { }

}
