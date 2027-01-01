namespace WebSocketSharp.Net;

public class CookieException : FormatException, ISerializable
{

	internal CookieException(string message) { }

	protected CookieException(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	public CookieException() { }

	public override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

}
