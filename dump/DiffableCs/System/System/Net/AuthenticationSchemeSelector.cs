namespace System.Net;

public delegate AuthenticationSchemeSelector
{

	public AuthenticationSchemeSelector(object object, nint method) { }

	public virtual AuthenticationSchemes Invoke(HttpListenerRequest httpRequest) { }

}
