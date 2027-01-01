namespace System.Net.Http.Headers;

public sealed class HttpContentHeaders : HttpHeaders
{
	private readonly HttpContent content; //Field offset: 0x20

	public ContentDispositionHeaderValue ContentDisposition
	{
		 get { } //Length: 76
		 set { } //Length: 100
	}

	public ICollection<string> ContentEncoding
	{
		 get { } //Length: 76
	}

	public Nullable<long> ContentLength
	{
		 get { } //Length: 441
	}

	public MediaTypeHeaderValue ContentType
	{
		 get { } //Length: 76
		 set { } //Length: 100
	}

	internal HttpContentHeaders(HttpContent content) { }

	public ContentDispositionHeaderValue get_ContentDisposition() { }

	public ICollection<string> get_ContentEncoding() { }

	public Nullable<long> get_ContentLength() { }

	public MediaTypeHeaderValue get_ContentType() { }

	public void set_ContentDisposition(ContentDispositionHeaderValue value) { }

	public void set_ContentType(MediaTypeHeaderValue value) { }

}
