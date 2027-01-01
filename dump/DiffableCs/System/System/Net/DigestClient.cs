namespace System.Net;

internal class DigestClient : IAuthenticationModule
{
	private static readonly Hashtable cache; //Field offset: 0x0

	public string AuthenticationType
	{
		 get { } //Length: 44
	}

	private static Hashtable Cache
	{
		 get { } //Length: 364
	}

	private static DigestClient() { }

	public DigestClient() { }

	public Authorization Authenticate(string challenge, WebRequest webRequest, ICredentials credentials) { }

	private static void CheckExpired(int count) { }

	public string get_AuthenticationType() { }

	private static Hashtable get_Cache() { }

	public Authorization PreAuthenticate(WebRequest webRequest, ICredentials credentials) { }

}
