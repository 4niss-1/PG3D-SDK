namespace BestHTTP.Forms;

public sealed class HTTPMultiPartForm : HTTPFormBase
{
	private string Boundary; //Field offset: 0x20
	private byte[] CachedData; //Field offset: 0x28

	public HTTPMultiPartForm() { }

	public override byte[] GetData() { }

	public override void PrepareRequest(HTTPRequest request) { }

}
