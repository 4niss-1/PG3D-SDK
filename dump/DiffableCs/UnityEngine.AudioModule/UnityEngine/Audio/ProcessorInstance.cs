namespace UnityEngine.Audio;

[IsReadOnly]
public struct ProcessorInstance : IEquatable<ProcessorInstance>
{
	public struct CreationParameters
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private UpdateSetting <controlUpdateSetting>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private UpdateSetting <realtimeUpdateSetting>k__BackingField; //Field offset: 0x4

	}

	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
	public struct Message
	{
		internal long TypeHash; //Field offset: 0x0
		internal void* Data; //Field offset: 0x8
		internal nint ManagedHandle; //Field offset: 0x10

	}

	public enum UpdateSetting
	{
		Default = 0,
		NeverUpdate = 1,
		UpdateIfDataIsAvailable = 2,
		UpdateAlways = 3,
	}

	internal readonly Handle Handle; //Field offset: 0x0
	internal readonly ProcessorHeader* Header; //Field offset: 0x10

	internal ProcessorInstance(Handle handle, ProcessorHeader* header) { }

	public bool Equals(ProcessorInstance other) { }

	public override bool Equals(object obj) { }

	public override int GetHashCode() { }

}
