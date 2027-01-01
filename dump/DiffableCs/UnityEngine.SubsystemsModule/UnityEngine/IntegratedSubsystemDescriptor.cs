namespace UnityEngine;

[UsedByNativeCode("SubsystemDescriptorBase")]
public abstract class IntegratedSubsystemDescriptor : ISubsystemDescriptor
{
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.XRModule"})]
	internal nint m_Ptr; //Field offset: 0x10

	public string id
	{
		 get { } //Length: 11
	}

	protected IntegratedSubsystemDescriptor() { }

	public string get_id() { }

}
