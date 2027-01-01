namespace UnityEngine.Purchasing.LiveContentAdapterService.Http;

internal class HttpClientResponse
{
	[CompilerGenerated]
	private readonly Dictionary<string, string> <Headers>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <StatusCode>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <IsHttpError>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly bool <IsNetworkError>k__BackingField; //Field offset: 0x21
	[CompilerGenerated]
	private readonly byte[] <Data>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly string <ErrorMessage>k__BackingField; //Field offset: 0x30

	public byte[] Data
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string ErrorMessage
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<string, string> Headers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsHttpError
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsNetworkError
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long StatusCode
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HttpClientResponse(Dictionary<string, string> headers, long statusCode, bool isHttpError, bool isNetworkError, byte[] data, string errorMessage) { }

	[CompilerGenerated]
	public byte[] get_Data() { }

	[CompilerGenerated]
	public string get_ErrorMessage() { }

	[CompilerGenerated]
	public Dictionary<string, string> get_Headers() { }

	[CompilerGenerated]
	public bool get_IsHttpError() { }

	[CompilerGenerated]
	public bool get_IsNetworkError() { }

	[CompilerGenerated]
	public long get_StatusCode() { }

}
