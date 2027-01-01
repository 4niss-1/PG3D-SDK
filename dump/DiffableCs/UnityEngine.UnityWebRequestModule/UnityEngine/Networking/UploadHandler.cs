namespace UnityEngine.Networking;

[NativeHeader("Modules/UnityWebRequest/Public/UploadHandler/UploadHandler.h")]
public class UploadHandler : IDisposable
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(UploadHandler uploadHandler) { }

	}

	internal nint m_Ptr; //Field offset: 0x10

	public string contentType
	{
		 set { } //Length: 20
	}

	public byte[] data
	{
		 get { } //Length: 20
	}

	internal UploadHandler() { }

	public virtual void Dispose() { }

	protected override void Finalize() { }

	public byte[] get_data() { }

	internal virtual byte[] GetData() { }

	[NativeMethod("SetContentType")]
	private void InternalSetContentType(string newContentType) { }

	private static void InternalSetContentType_Injected(nint _unity_self, ref ManagedSpanWrapper newContentType) { }

	[NativeMethod(IsThreadSafe = True)]
	private void ReleaseFromScripting() { }

	private static void ReleaseFromScripting_Injected(nint _unity_self) { }

	public void set_contentType(string value) { }

	internal virtual void SetContentType(string newContentType) { }

}
