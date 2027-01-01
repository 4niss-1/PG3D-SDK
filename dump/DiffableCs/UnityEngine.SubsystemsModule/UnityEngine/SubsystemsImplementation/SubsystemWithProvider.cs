namespace UnityEngine.SubsystemsImplementation;

public abstract class SubsystemWithProvider : ISubsystem
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <running>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private SubsystemProvider <providerBase>k__BackingField; //Field offset: 0x18

	internal SubsystemProvider providerBase
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool running
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	protected SubsystemWithProvider() { }

	public void Destroy() { }

	[CompilerGenerated]
	internal SubsystemProvider get_providerBase() { }

	[CompilerGenerated]
	public bool get_running() { }

	protected abstract void OnDestroy() { }

	protected abstract void OnStop() { }

	[CompilerGenerated]
	private void set_running(bool value) { }

	public void Stop() { }

}
