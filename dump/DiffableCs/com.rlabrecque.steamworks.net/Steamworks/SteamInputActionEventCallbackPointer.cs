namespace Steamworks;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
public delegate SteamInputActionEventCallbackPointer
{

	public SteamInputActionEventCallbackPointer(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(nint SteamInputActionEvent, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(nint SteamInputActionEvent) { }

}
