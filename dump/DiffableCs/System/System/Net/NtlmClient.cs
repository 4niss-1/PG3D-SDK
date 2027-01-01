namespace System.Net;

internal class NtlmClient : IAuthenticationModule
{
	private IAuthenticationModule authObject; //Field offset: 0x10

	public string AuthenticationType
	{
		 get { } //Length: 44
	}

	public NtlmClient() { }

	public Authorization Authenticate(string challenge, WebRequest webRequest, ICredentials credentials) { }

	public string get_AuthenticationType() { }

	public Authorization PreAuthenticate(WebRequest webRequest, ICredentials credentials) { }

}
