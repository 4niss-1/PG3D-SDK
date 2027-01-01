namespace BestHTTP.Futures;

public delegate FutureCallback`1
{

	public FutureCallback`1(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(IFuture<T> future, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(IFuture<T> future) { }

}
