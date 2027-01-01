namespace System.Net.Http;

public class StringContent : ByteArrayContent
{

	public StringContent(string content) { }

	public StringContent(string content, Encoding encoding, string mediaType) { }

	private static byte[] GetByteArray(string content, Encoding encoding) { }

}
