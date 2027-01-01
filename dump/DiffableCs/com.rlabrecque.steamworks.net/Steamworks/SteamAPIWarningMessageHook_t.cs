namespace Steamworks;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
public delegate SteamAPIWarningMessageHook_t
{

	public SteamAPIWarningMessageHook_t(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(int nSeverity, StringBuilder pchDebugText, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(int nSeverity, StringBuilder pchDebugText) { }

}
