namespace WebSocketSharp.Net;

internal class HttpHeaderInfo
{
	private string _name; //Field offset: 0x10
	private HttpHeaderType _type; //Field offset: 0x18

	internal bool IsMultiValueInRequest
	{
		 get { } //Length: 11
	}

	internal bool IsMultiValueInResponse
	{
		 get { } //Length: 11
	}

	public bool IsRequest
	{
		 get { } //Length: 9
	}

	public bool IsResponse
	{
		 get { } //Length: 10
	}

	public string Name
	{
		 get { } //Length: 7
	}

	internal HttpHeaderInfo(string name, HttpHeaderType type) { }

	internal bool get_IsMultiValueInRequest() { }

	internal bool get_IsMultiValueInResponse() { }

	public bool get_IsRequest() { }

	public bool get_IsResponse() { }

	public string get_Name() { }

	public bool IsMultiValue(bool response) { }

	public bool IsRestricted(bool response) { }

}
