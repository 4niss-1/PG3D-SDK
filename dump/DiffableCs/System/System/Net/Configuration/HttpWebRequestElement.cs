namespace System.Net.Configuration;

public sealed class HttpWebRequestElement : ConfigurationElement
{

	public int MaximumErrorResponseLength
	{
		 get { } //Length: 44
		 set { } //Length: 44
	}

	public int MaximumResponseHeadersLength
	{
		 get { } //Length: 44
		 set { } //Length: 44
	}

	public int MaximumUnauthorizedUploadLength
	{
		 get { } //Length: 44
		 set { } //Length: 44
	}

	protected override ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 44
	}

	public bool UseUnsafeHeaderParsing
	{
		 get { } //Length: 44
		 set { } //Length: 44
	}

	public HttpWebRequestElement() { }

	public int get_MaximumErrorResponseLength() { }

	public int get_MaximumResponseHeadersLength() { }

	public int get_MaximumUnauthorizedUploadLength() { }

	protected override ConfigurationPropertyCollection get_Properties() { }

	public bool get_UseUnsafeHeaderParsing() { }

	protected override void PostDeserialize() { }

	public void set_MaximumErrorResponseLength(int value) { }

	public void set_MaximumResponseHeadersLength(int value) { }

	public void set_MaximumUnauthorizedUploadLength(int value) { }

	public void set_UseUnsafeHeaderParsing(bool value) { }

}
