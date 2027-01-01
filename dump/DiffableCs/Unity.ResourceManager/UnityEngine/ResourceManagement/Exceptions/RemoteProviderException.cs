namespace UnityEngine.ResourceManagement.Exceptions;

public class RemoteProviderException : ProviderException
{
	[CompilerGenerated]
	private readonly UnityWebRequestResult <WebRequestResult>k__BackingField; //Field offset: 0x98

	public override string Message
	{
		 get { } //Length: 20
	}

	public UnityWebRequestResult WebRequestResult
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RemoteProviderException(string message, IResourceLocation location = null, UnityWebRequestResult uwrResult = null, Exception innerException = null) { }

	public override string get_Message() { }

	[CompilerGenerated]
	public UnityWebRequestResult get_WebRequestResult() { }

	public override string ToString() { }

}
