namespace Steamworks;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
public delegate FSteamNetworkingSocketsDebugOutput
{

	public FSteamNetworkingSocketsDebugOutput(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(ESteamNetworkingSocketsDebugOutputType nType, StringBuilder pszMsg, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(ESteamNetworkingSocketsDebugOutputType nType, StringBuilder pszMsg) { }

}
