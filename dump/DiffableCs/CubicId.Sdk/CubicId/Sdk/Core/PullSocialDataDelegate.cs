namespace CubicId.Sdk.Core;

public delegate PullSocialDataDelegate
{

	public PullSocialDataDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(int uid, AsyncCallback callback, object object) { }

	public virtual Task<SocialData> EndInvoke(IAsyncResult result) { }

	public virtual Task<SocialData> Invoke(int uid) { }

}
