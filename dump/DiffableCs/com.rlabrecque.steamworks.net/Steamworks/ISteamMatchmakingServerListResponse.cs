namespace Steamworks;

public class ISteamMatchmakingServerListResponse
{
	[UnmanagedFunctionPointer(CallingConvention::ThisCall (4))]
	private delegate InternalRefreshComplete
	{

		public InternalRefreshComplete(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(nint thisptr, HServerListRequest hRequest, EMatchMakingServerResponse response, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(nint thisptr, HServerListRequest hRequest, EMatchMakingServerResponse response) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::ThisCall (4))]
	private delegate InternalServerFailedToRespond
	{

		public InternalServerFailedToRespond(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(nint thisptr, HServerListRequest hRequest, int iServer, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(nint thisptr, HServerListRequest hRequest, int iServer) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::ThisCall (4))]
	private delegate InternalServerResponded
	{

		public InternalServerResponded(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(nint thisptr, HServerListRequest hRequest, int iServer, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(nint thisptr, HServerListRequest hRequest, int iServer) { }

	}

	public delegate RefreshComplete
	{

		public RefreshComplete(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(HServerListRequest hRequest, EMatchMakingServerResponse response, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(HServerListRequest hRequest, EMatchMakingServerResponse response) { }

	}

	public delegate ServerFailedToRespond
	{

		public ServerFailedToRespond(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(HServerListRequest hRequest, int iServer, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(HServerListRequest hRequest, int iServer) { }

	}

	public delegate ServerResponded
	{

		public ServerResponded(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(HServerListRequest hRequest, int iServer, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(HServerListRequest hRequest, int iServer) { }

	}

	private class VTable
	{
		public InternalServerResponded m_VTServerResponded; //Field offset: 0x10
		public InternalServerFailedToRespond m_VTServerFailedToRespond; //Field offset: 0x18
		public InternalRefreshComplete m_VTRefreshComplete; //Field offset: 0x20

		public VTable() { }

	}

	private VTable m_VTable; //Field offset: 0x10
	private nint m_pVTable; //Field offset: 0x18
	private GCHandle m_pGCHandle; //Field offset: 0x20
	private ServerResponded m_ServerResponded; //Field offset: 0x28
	private ServerFailedToRespond m_ServerFailedToRespond; //Field offset: 0x30
	private RefreshComplete m_RefreshComplete; //Field offset: 0x38

	public ISteamMatchmakingServerListResponse(ServerResponded onServerResponded, ServerFailedToRespond onServerFailedToRespond, RefreshComplete onRefreshComplete) { }

	protected override void Finalize() { }

	private void InternalOnRefreshComplete(nint thisptr, HServerListRequest hRequest, EMatchMakingServerResponse response) { }

	private void InternalOnServerFailedToRespond(nint thisptr, HServerListRequest hRequest, int iServer) { }

	private void InternalOnServerResponded(nint thisptr, HServerListRequest hRequest, int iServer) { }

	public static nint op_Explicit(ISteamMatchmakingServerListResponse that) { }

}
