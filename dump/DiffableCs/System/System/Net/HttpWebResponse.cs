namespace System.Net;

public class HttpWebResponse : WebResponse, ISerializable, IDisposable
{
	private Uri uri; //Field offset: 0x20
	private WebHeaderCollection webHeaders; //Field offset: 0x28
	private CookieCollection cookieCollection; //Field offset: 0x30
	private string method; //Field offset: 0x38
	private Version version; //Field offset: 0x40
	private HttpStatusCode statusCode; //Field offset: 0x48
	private string statusDescription; //Field offset: 0x50
	private long contentLength; //Field offset: 0x58
	private string contentType; //Field offset: 0x60
	private CookieContainer cookie_container; //Field offset: 0x68
	private bool disposed; //Field offset: 0x70
	private Stream stream; //Field offset: 0x78

	public override long ContentLength
	{
		 get { } //Length: 5
	}

	public override WebHeaderCollection Headers
	{
		 get { } //Length: 5
	}

	public override Uri ResponseUri
	{
		 get { } //Length: 26
	}

	public virtual HttpStatusCode StatusCode
	{
		 get { } //Length: 4
	}

	public virtual string StatusDescription
	{
		 get { } //Length: 26
	}

	public HttpWebResponse() { }

	internal HttpWebResponse(Uri uri, string method, HttpStatusCode status, WebHeaderCollection headers) { }

	internal HttpWebResponse(Uri uri, string method, WebResponseStream stream, CookieContainer container) { }

	[Obsolete("Serialization is obsoleted for this type", False)]
	protected HttpWebResponse(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	private void CheckDisposed() { }

	public override void Close() { }

	protected override void Dispose(bool disposing) { }

	private void FillCookies() { }

	public override long get_ContentLength() { }

	public override WebHeaderCollection get_Headers() { }

	public override Uri get_ResponseUri() { }

	public virtual HttpStatusCode get_StatusCode() { }

	public virtual string get_StatusDescription() { }

	protected override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	public override Stream GetResponseStream() { }

	private void System.IDisposable.Dispose() { }

	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

}
