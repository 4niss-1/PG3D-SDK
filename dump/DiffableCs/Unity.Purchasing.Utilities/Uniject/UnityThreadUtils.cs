namespace Uniject;

[Preserve]
internal class UnityThreadUtils : IThreadUtils
{
	private static int s_UnityThreadId; //Field offset: 0x0
	private static TaskScheduler UnityThreadScheduler; //Field offset: 0x8

	public bool IsRunningOnMainThread
	{
		 get { } //Length: 83
	}

	public UnityThreadUtils() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void CaptureUnityThreadInfo() { }

	public bool get_IsRunningOnMainThread() { }

	public Task PostAsync(Action action) { }

}
