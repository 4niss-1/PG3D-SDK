namespace BestHTTP;

public delegate OnBeforeHeaderSendDelegate
{

	public OnBeforeHeaderSendDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(HTTPRequest req, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(HTTPRequest req) { }

}
