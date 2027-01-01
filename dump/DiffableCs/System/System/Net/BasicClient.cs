namespace System.Net;

internal class BasicClient : IAuthenticationModule
{

	public string AuthenticationType
	{
		 get { } //Length: 44
	}

	public BasicClient() { }

	public Authorization Authenticate(string challenge, WebRequest webRequest, ICredentials credentials) { }

	public string get_AuthenticationType() { }

	private static byte[] GetBytes(string str) { }

	private static Authorization InternalAuthenticate(WebRequest webRequest, ICredentials credentials) { }

	public Authorization PreAuthenticate(WebRequest webRequest, ICredentials credentials) { }

}
