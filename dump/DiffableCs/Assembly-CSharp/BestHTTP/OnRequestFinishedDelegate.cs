namespace BestHTTP;

public delegate OnRequestFinishedDelegate
{

	public OnRequestFinishedDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(HTTPRequest originalRequest, HTTPResponse response, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(HTTPRequest originalRequest, HTTPResponse response) { }

}
