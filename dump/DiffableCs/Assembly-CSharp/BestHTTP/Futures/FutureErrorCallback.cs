namespace BestHTTP.Futures;

public delegate FutureErrorCallback
{

	public FutureErrorCallback(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(Exception error, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(Exception error) { }

}
