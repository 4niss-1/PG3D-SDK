namespace PuppeteerSharp;

internal class Request : IRequest
{
	private readonly CDPSession _client; //Field offset: 0x10
	private readonly bool _allowInterception; //Field offset: 0x18
	private readonly ILogger _logger; //Field offset: 0x20
	private bool _interceptionHandled; //Field offset: 0x28
	[CompilerGenerated]
	private Response <Response>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <Failure>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <RequestId>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private string <InterceptionId>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private ResourceType <ResourceType>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IFrame <Frame>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly bool <IsNavigationRequest>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private HttpMethod <Method>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private object <PostData>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private Dictionary<string, string> <Headers>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private string <Url>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private bool <FromMemoryCache>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly List<IRequest> <RedirectChainList>k__BackingField; //Field offset: 0x90

	internal string Failure
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IFrame Frame
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal bool FromMemoryCache
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public Dictionary<string, string> Headers
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public string InterceptionId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public bool IsNavigationRequest
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	internal HttpMethod Method
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	internal object PostData
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	private IResponse PuppeteerSharp.IRequest.Response
	{
		 get { } //Length: 5
	}

	internal List<IRequest> RedirectChainList
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string RequestId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	internal ResourceType ResourceType
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Response Response
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public string Url
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 16
	}

	internal Request(CDPSession client, Frame frame, string interceptionId, bool allowInterception, RequestWillBeSentPayload e, List<IRequest> redirectChain) { }

	[CompilerGenerated]
	public IFrame get_Frame() { }

	[CompilerGenerated]
	internal bool get_FromMemoryCache() { }

	[CompilerGenerated]
	public Dictionary<string, string> get_Headers() { }

	[CompilerGenerated]
	public string get_InterceptionId() { }

	[CompilerGenerated]
	public bool get_IsNavigationRequest() { }

	[CompilerGenerated]
	internal List<IRequest> get_RedirectChainList() { }

	[CompilerGenerated]
	public string get_RequestId() { }

	[CompilerGenerated]
	public Response get_Response() { }

	[CompilerGenerated]
	public string get_Url() { }

	private IResponse PuppeteerSharp.IRequest.get_Response() { }

	[CompilerGenerated]
	internal void set_Failure(string value) { }

	[CompilerGenerated]
	internal void set_FromMemoryCache(bool value) { }

	[CompilerGenerated]
	internal void set_Headers(Dictionary<string, string> value) { }

	[CompilerGenerated]
	internal void set_InterceptionId(string value) { }

	[CompilerGenerated]
	internal void set_Method(HttpMethod value) { }

	[CompilerGenerated]
	internal void set_PostData(object value) { }

	[CompilerGenerated]
	internal void set_RequestId(string value) { }

	[CompilerGenerated]
	internal void set_ResourceType(ResourceType value) { }

	[CompilerGenerated]
	internal void set_Response(Response value) { }

	[CompilerGenerated]
	internal void set_Url(string value) { }

}
