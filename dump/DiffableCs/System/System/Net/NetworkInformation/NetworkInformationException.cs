namespace System.Net.NetworkInformation;

public class NetworkInformationException : Win32Exception
{

	public override int ErrorCode
	{
		 get { } //Length: 7
	}

	public NetworkInformationException() { }

	public NetworkInformationException(int errorCode) { }

	protected NetworkInformationException(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	public override int get_ErrorCode() { }

}
