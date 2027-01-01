namespace CubicId.Sdk.Core;

public delegate SwitchAccountDelegate
{

	public SwitchAccountDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(int accountId, string cubicIdAccessToken, AsyncCallback callback, object object) { }

	public virtual Task EndInvoke(IAsyncResult result) { }

	public virtual Task Invoke(int accountId, string cubicIdAccessToken) { }

}
