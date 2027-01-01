namespace UnityEngine.SubsystemsImplementation;

public abstract class SubsystemWithProvider`3 : SubsystemWithProvider
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private TSubsystemDescriptor <subsystemDescriptor>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private TProvider <provider>k__BackingField; //Field offset: 0x0

	protected internal TProvider provider
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	protected SubsystemWithProvider`3() { }

	[CompilerGenerated]
	protected internal TProvider get_provider() { }

	protected override void OnDestroy() { }

	protected override void OnStop() { }

}
