namespace CubicId.Sdk.Core;

public delegate GetLinkUrlDelegate
{

	public GetLinkUrlDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(string linkId, AsyncCallback callback, object object) { }

	public virtual string EndInvoke(IAsyncResult result) { }

	public virtual string Invoke(string linkId) { }

}
