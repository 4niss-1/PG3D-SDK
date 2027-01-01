namespace UnityEngine;

[NativeHeader("Runtime/Export/Networking/Ping.bindings.h")]
public sealed class Ping
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(Ping ping) { }

	}

	internal nint m_Ptr; //Field offset: 0x10

	public string ip
	{
		[NativeName("GetIP")]
		 get { } //Length: 206
	}

	public bool isDone
	{
		 get { } //Length: 73
	}

	public int time
	{
		 get { } //Length: 81
	}

	public Ping(string address) { }

	[ThreadAndSerializationSafe]
	public void DestroyPing() { }

	protected override void Finalize() { }

	[NativeName("GetIP")]
	public string get_ip() { }

	private static void get_ip_Injected(nint _unity_self, out ManagedSpanWrapper ret) { }

	public bool get_isDone() { }

	public int get_time() { }

	private static int get_time_Injected(nint _unity_self) { }

	[FreeFunction("CreatePing")]
	private static nint Internal_Create(string address) { }

	private static nint Internal_Create_Injected(ref ManagedSpanWrapper address) { }

	[FreeFunction("DestroyPing", IsThreadSafe = True)]
	private static void Internal_Destroy(nint ptr) { }

	[NativeName("GetIsDone")]
	private bool Internal_IsDone() { }

	private static bool Internal_IsDone_Injected(nint _unity_self) { }

}
