namespace Steamworks;

public class ISteamMatchmakingPingResponse
{
	[UnmanagedFunctionPointer(CallingConvention::ThisCall (4))]
	private delegate InternalServerFailedToRespond
	{

		public InternalServerFailedToRespond(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(nint thisptr, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(nint thisptr) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::ThisCall (4))]
	private delegate InternalServerResponded
	{

		public InternalServerResponded(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(nint thisptr, gameserveritem_t server, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(nint thisptr, gameserveritem_t server) { }

	}

	public delegate ServerFailedToRespond
	{

		public ServerFailedToRespond(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke() { }

	}

	public delegate ServerResponded
	{

		public ServerResponded(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(gameserveritem_t server, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(gameserveritem_t server) { }

	}

	private class VTable
	{
		public InternalServerResponded m_VTServerResponded; //Field offset: 0x10
		public InternalServerFailedToRespond m_VTServerFailedToRespond; //Field offset: 0x18

		public VTable() { }

	}

	private VTable m_VTable; //Field offset: 0x10
	private nint m_pVTable; //Field offset: 0x18
	private GCHandle m_pGCHandle; //Field offset: 0x20
	private ServerResponded m_ServerResponded; //Field offset: 0x28
	private ServerFailedToRespond m_ServerFailedToRespond; //Field offset: 0x30

	public ISteamMatchmakingPingResponse(ServerResponded onServerResponded, ServerFailedToRespond onServerFailedToRespond) { }

	protected override void Finalize() { }

	private void InternalOnServerFailedToRespond(nint thisptr) { }

	private void InternalOnServerResponded(nint thisptr, gameserveritem_t server) { }

	public static nint op_Explicit(ISteamMatchmakingPingResponse that) { }

}
