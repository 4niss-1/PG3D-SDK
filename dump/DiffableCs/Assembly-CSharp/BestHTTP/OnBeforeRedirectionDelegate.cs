namespace BestHTTP;

public delegate OnBeforeRedirectionDelegate
{

	public OnBeforeRedirectionDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(HTTPRequest originalRequest, HTTPResponse response, Uri redirectUri, AsyncCallback callback, object object) { }

	public virtual bool EndInvoke(IAsyncResult result) { }

	public virtual bool Invoke(HTTPRequest originalRequest, HTTPResponse response, Uri redirectUri) { }

}
