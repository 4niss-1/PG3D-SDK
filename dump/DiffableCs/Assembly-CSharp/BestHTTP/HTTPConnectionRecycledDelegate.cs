namespace BestHTTP;

internal delegate HTTPConnectionRecycledDelegate
{

	public HTTPConnectionRecycledDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(ConnectionBase conn, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(ConnectionBase conn) { }

}
