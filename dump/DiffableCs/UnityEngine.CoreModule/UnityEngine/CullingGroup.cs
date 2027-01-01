namespace UnityEngine;

[NativeHeader("Runtime/Export/Camera/CullingGroup.bindings.h")]
public class CullingGroup
{
	public delegate StateChanged
	{

		public StateChanged(object object, nint method) { }

		public virtual void Invoke(CullingGroupEvent sphere) { }

	}

	internal nint m_Ptr; //Field offset: 0x10
	private StateChanged m_OnStateChanged; //Field offset: 0x18

	[RequiredByNativeCode]
	private static void SendEvents(CullingGroup cullingGroup, nint eventsPtr, int count) { }

}
