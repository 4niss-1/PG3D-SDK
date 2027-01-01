namespace UnityEngine;

[NativeHeader("Modules/Subsystems/Subsystem.h")]
[UsedByNativeCode]
public class IntegratedSubsystem : ISubsystem
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(IntegratedSubsystem integratedSubsystem) { }

	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.XRModule"})]
	internal nint m_Ptr; //Field offset: 0x10
	internal ISubsystemDescriptor m_SubsystemDescriptor; //Field offset: 0x18

	public bool running
	{
		 get { } //Length: 86
	}

	internal bool valid
	{
		 get { } //Length: 9
	}

	public IntegratedSubsystem() { }

	public bool get_running() { }

	internal bool get_valid() { }

	internal bool IsRunning() { }

	private static bool IsRunning_Injected(nint _unity_self) { }

	internal void SetHandle(IntegratedSubsystem subsystem) { }

	private static void SetHandle_Injected(nint _unity_self, IntegratedSubsystem subsystem) { }

}
