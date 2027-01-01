namespace BestHTTP;

public delegate OnHeaderEnumerationDelegate
{

	public OnHeaderEnumerationDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(string header, List<string> values, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(string header, List<string> values) { }

}
