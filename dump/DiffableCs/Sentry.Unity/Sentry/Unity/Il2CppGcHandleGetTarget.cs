namespace Sentry.Unity;

public delegate Il2CppGcHandleGetTarget
{

	public Il2CppGcHandleGetTarget(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(nint gchandle, AsyncCallback callback, object object) { }

	public virtual nint EndInvoke(IAsyncResult result) { }

	public virtual nint Invoke(nint gchandle) { }

}
