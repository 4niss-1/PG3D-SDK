namespace BestHTTP;

public delegate OnDownloadProgressDelegate
{

	public OnDownloadProgressDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(HTTPRequest originalRequest, long downloaded, long downloadLength, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(HTTPRequest originalRequest, long downloaded, long downloadLength) { }

}
