namespace BestHTTP.Futures;

public delegate FutureValueCallback`1
{

	public FutureValueCallback`1(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(T value, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(T value) { }

}
