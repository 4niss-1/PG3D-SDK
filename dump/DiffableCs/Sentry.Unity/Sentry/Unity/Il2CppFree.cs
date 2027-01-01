namespace Sentry.Unity;

public delegate Il2CppFree
{

	public Il2CppFree(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(nint ptr, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(nint ptr) { }

}
