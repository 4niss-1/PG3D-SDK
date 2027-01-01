namespace System.Net.Http.Headers;

public sealed class HttpRequestHeaders : HttpHeaders
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<string> <>9__19_0; //Field offset: 0x8
		public static Predicate<TransferCodingHeaderValue> <>9__29_0; //Field offset: 0x10
		public static Predicate<TransferCodingHeaderValue> <>9__71_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool <get_ConnectionClose>b__19_0(string l) { }

		internal bool <get_ExpectContinue>b__29_0(TransferCodingHeaderValue l) { }

		internal bool <get_TransferEncodingChunked>b__71_0(TransferCodingHeaderValue l) { }

	}

	private Nullable<bool> expectContinue; //Field offset: 0x20

	public HttpHeaderValueCollection<string> Connection
	{
		 get { } //Length: 76
	}

	public Nullable<bool> ConnectionClose
	{
		 get { } //Length: 488
	}

	public Nullable<bool> ExpectContinue
	{
		 get { } //Length: 448
	}

	public string Host
	{
		 get { } //Length: 76
	}

	public HttpHeaderValueCollection<TransferCodingHeaderValue> TransferEncoding
	{
		 get { } //Length: 76
	}

	public Nullable<bool> TransferEncodingChunked
	{
		 get { } //Length: 448
	}

	internal HttpRequestHeaders() { }

	internal void AddHeaders(HttpRequestHeaders headers) { }

	public HttpHeaderValueCollection<string> get_Connection() { }

	public Nullable<bool> get_ConnectionClose() { }

	public Nullable<bool> get_ExpectContinue() { }

	public string get_Host() { }

	public HttpHeaderValueCollection<TransferCodingHeaderValue> get_TransferEncoding() { }

	public Nullable<bool> get_TransferEncodingChunked() { }

}
