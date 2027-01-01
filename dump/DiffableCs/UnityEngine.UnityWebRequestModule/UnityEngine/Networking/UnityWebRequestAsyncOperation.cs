namespace UnityEngine.Networking;

[NativeHeader("Modules/UnityWebRequest/Public/UnityWebRequestAsyncOperation.h")]
[NativeHeader("UnityWebRequestScriptingClasses.h")]
[UsedByNativeCode]
public class UnityWebRequestAsyncOperation : AsyncOperation
{
	internal static class BindingsMarshaller
	{

		public static UnityWebRequestAsyncOperation ConvertToManaged(nint ptr) { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private UnityWebRequest <webRequest>k__BackingField; //Field offset: 0x20

	public UnityWebRequest webRequest
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	private UnityWebRequestAsyncOperation(nint ptr) { }

	[CompilerGenerated]
	public UnityWebRequest get_webRequest() { }

	[CompilerGenerated]
	internal void set_webRequest(UnityWebRequest value) { }

}
