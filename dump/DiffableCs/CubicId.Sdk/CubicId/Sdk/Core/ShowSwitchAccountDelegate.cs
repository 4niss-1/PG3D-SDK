namespace CubicId.Sdk.Core;

public delegate ShowSwitchAccountDelegate
{

	public ShowSwitchAccountDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(UserData localUser, UserData cloudUser, string cloudUserAccessToken, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(UserData localUser, UserData cloudUser, string cloudUserAccessToken) { }

}
