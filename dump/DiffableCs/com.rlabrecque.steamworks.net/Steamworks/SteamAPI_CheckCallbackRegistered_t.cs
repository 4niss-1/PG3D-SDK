namespace Steamworks;

[UnmanagedFunctionPointer(CallingConvention::StdCall (3))]
public delegate SteamAPI_CheckCallbackRegistered_t
{

	public SteamAPI_CheckCallbackRegistered_t(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(int iCallbackNum, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(int iCallbackNum) { }

}
