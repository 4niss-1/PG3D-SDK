namespace CubicId.Sdk.Core;

public delegate GetAvatarIconDelegate`1
{

	public GetAvatarIconDelegate`1(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(string iconIdentifier, AsyncCallback callback, object object) { }

	public virtual T EndInvoke(IAsyncResult result) { }

	public virtual T Invoke(string iconIdentifier) { }

}
