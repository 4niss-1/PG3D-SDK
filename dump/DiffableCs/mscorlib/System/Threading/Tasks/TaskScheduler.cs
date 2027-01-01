namespace System.Threading.Tasks;

[DebuggerDisplay("Id={Id}")]
[DebuggerTypeProxy(typeof(SystemThreadingTasks_TaskSchedulerDebugView))]
public abstract class TaskScheduler
{
	internal sealed class SystemThreadingTasks_TaskSchedulerDebugView
	{

	}

	private static readonly TaskScheduler s_defaultTaskScheduler; //Field offset: 0x0
	internal static int s_taskSchedulerIdCounter; //Field offset: 0x8
	private static EventHandler<UnobservedTaskExceptionEventArgs> _unobservedTaskException; //Field offset: 0x10
	private static readonly Lock _unobservedTaskExceptionLockObject; //Field offset: 0x18
	private int m_taskSchedulerId; //Field offset: 0x10

	public static event EventHandler<UnobservedTaskExceptionEventArgs> UnobservedTaskException
	{
		 add { } //Length: 466
		 remove { } //Length: 457
	}

	public static TaskScheduler Current
	{
		 get { } //Length: 156
	}

	public static TaskScheduler Default
	{
		 get { } //Length: 78
	}

	public int Id
	{
		 get { } //Length: 157
	}

	internal static TaskScheduler InternalCurrent
	{
		 get { } //Length: 215
	}

	internal virtual bool RequiresAtomicStartTransition
	{
		 get { } //Length: 3
	}

	private static TaskScheduler() { }

	protected TaskScheduler() { }

	public static void add_UnobservedTaskException(EventHandler<UnobservedTaskExceptionEventArgs> value) { }

	public static TaskScheduler FromCurrentSynchronizationContext() { }

	public static TaskScheduler get_Current() { }

	public static TaskScheduler get_Default() { }

	public int get_Id() { }

	internal static TaskScheduler get_InternalCurrent() { }

	internal virtual bool get_RequiresAtomicStartTransition() { }

	internal virtual void NotifyWorkItemProgress() { }

	internal static void PublishUnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs ueea) { }

	protected internal abstract void QueueTask(Task task) { }

	public static void remove_UnobservedTaskException(EventHandler<UnobservedTaskExceptionEventArgs> value) { }

	protected internal virtual bool TryDequeue(Task task) { }

	protected bool TryExecuteTask(Task task) { }

	protected abstract bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued) { }

	internal bool TryRunInline(Task task, bool taskWasPreviouslyQueued) { }

}
