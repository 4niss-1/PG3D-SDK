namespace WebSocketSharp.Net;

internal class AuthenticationChallenge : AuthenticationBase
{

	private AuthenticationChallenge(AuthenticationSchemes scheme, NameValueCollection parameters) { }

	internal static AuthenticationChallenge Parse(string value) { }

	internal override string ToBasicString() { }

	internal override string ToDigestString() { }

}
