namespace BestHTTP.Forms;

public sealed class HTTPUrlEncodedForm : HTTPFormBase
{
	private const int EscapeTreshold; //Field offset: 0x0
	private byte[] CachedData; //Field offset: 0x20

	public HTTPUrlEncodedForm() { }

	public static string EscapeString(string originalString) { }

	public override byte[] GetData() { }

	public override void PrepareRequest(HTTPRequest request) { }

}
