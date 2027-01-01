namespace CubicId.Sdk.Core;

public delegate SupportEmailDelegate
{

	public SupportEmailDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

	public virtual string EndInvoke(IAsyncResult result) { }

	public virtual string Invoke() { }

}
