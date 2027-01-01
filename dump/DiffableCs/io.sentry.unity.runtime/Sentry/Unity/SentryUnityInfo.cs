namespace Sentry.Unity;

public class SentryUnityInfo : ISentryUnityInfo
{
	private Il2CppMethods _il2CppMethods; //Field offset: 0x10

	public bool IL2CPP
	{
		 get { } //Length: 3
	}

	public Il2CppMethods Il2CppMethods
	{
		 get { } //Length: 5
	}

	public SentryUnityInfo() { }

	public bool get_IL2CPP() { }

	public Il2CppMethods get_Il2CppMethods() { }

	private static void il2cpp_free(nint ptr) { }

	private static nint il2cpp_gchandle_get_target(nint gchandle) { }

	private static void il2cpp_native_stack_trace(nint exc, out nint addresses, out int numFrames, out nint imageUUID, out nint imageName) { }

	private static nint Il2CppGcHandleGetTargetShim(nint gchandle) { }

	[NullableContext(2)]
	private static void Il2CppNativeStackTraceShim(nint exc, out nint addresses, out int numFrames, out string imageUUID, out string imageName) { }

	[NullableContext(2)]
	private static string SanitizeDebugId(nint debugIdPtr) { }

}
