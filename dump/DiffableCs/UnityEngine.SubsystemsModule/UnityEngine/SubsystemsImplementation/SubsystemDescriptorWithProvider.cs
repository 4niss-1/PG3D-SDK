namespace UnityEngine.SubsystemsImplementation;

public abstract class SubsystemDescriptorWithProvider : ISubsystemDescriptor
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string <id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Type <providerType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Type <subsystemTypeOverride>k__BackingField; //Field offset: 0x20

	public string id
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	protected internal Type providerType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	protected internal Type subsystemTypeOverride
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	protected SubsystemDescriptorWithProvider() { }

	[CompilerGenerated]
	public string get_id() { }

	[CompilerGenerated]
	protected internal Type get_providerType() { }

	[CompilerGenerated]
	protected internal Type get_subsystemTypeOverride() { }

	[CompilerGenerated]
	public void set_id(string value) { }

	[CompilerGenerated]
	protected internal void set_providerType(Type value) { }

	[CompilerGenerated]
	protected internal void set_subsystemTypeOverride(Type value) { }

	internal abstract void ThrowIfInvalid() { }

}
