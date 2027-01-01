namespace BestHTTP;

public delegate OnUploadProgressDelegate
{

	public OnUploadProgressDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(HTTPRequest originalRequest, long uploaded, long uploadLength, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(HTTPRequest originalRequest, long uploaded, long uploadLength) { }

}
