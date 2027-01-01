namespace Prime31;

public class LifecycleHelper : MonoBehaviour
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Action<bool> onApplicationPausedEvent; //Field offset: 0x20

	public event Action<bool> onApplicationPausedEvent
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public LifecycleHelper() { }

	[CompilerGenerated]
	public void add_onApplicationPausedEvent(Action<bool> value) { }

	private void OnApplicationPause(bool paused) { }

	[CompilerGenerated]
	public void remove_onApplicationPausedEvent(Action<bool> value) { }

}
