namespace UnityEngine.Networking;

[NativeHeader("Modules/UnityWebRequest/Public/CertificateHandler/CertificateHandlerScript.h")]
public class CertificateHandler : IDisposable
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(CertificateHandler handler) { }

	}

	internal nint m_Ptr; //Field offset: 0x10

	protected CertificateHandler() { }

	private static nint Create(CertificateHandler obj) { }

	public void Dispose() { }

	protected override void Finalize() { }

	[NativeMethod(IsThreadSafe = True)]
	private void ReleaseFromScripting() { }

	private static void ReleaseFromScripting_Injected(nint _unity_self) { }

	protected virtual bool ValidateCertificate(byte[] certificateData) { }

	[RequiredByNativeCode]
	internal bool ValidateCertificateNative(byte[] certificateData) { }

}
