namespace Steamworks;

public class ISteamMatchmakingPlayersResponse
{
	public delegate AddPlayerToList
	{

		public AddPlayerToList(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(string pchName, int nScore, float flTimePlayed, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(string pchName, int nScore, float flTimePlayed) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::ThisCall (4))]
	public delegate InternalAddPlayerToList
	{

		public InternalAddPlayerToList(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(nint thisptr, nint pchName, int nScore, float flTimePlayed, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(nint thisptr, nint pchName, int nScore, float flTimePlayed) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::ThisCall (4))]
	public delegate InternalPlayersFailedToRespond
	{

		public InternalPlayersFailedToRespond(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(nint thisptr, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(nint thisptr) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::ThisCall (4))]
	public delegate InternalPlayersRefreshComplete
	{

		public InternalPlayersRefreshComplete(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(nint thisptr, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(nint thisptr) { }

	}

	public delegate PlayersFailedToRespond
	{

		public PlayersFailedToRespond(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke() { }

	}

	public delegate PlayersRefreshComplete
	{

		public PlayersRefreshComplete(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke() { }

	}

	private class VTable
	{
		public InternalAddPlayerToList m_VTAddPlayerToList; //Field offset: 0x10
		public InternalPlayersFailedToRespond m_VTPlayersFailedToRespond; //Field offset: 0x18
		public InternalPlayersRefreshComplete m_VTPlayersRefreshComplete; //Field offset: 0x20

		public VTable() { }

	}

	private VTable m_VTable; //Field offset: 0x10
	private nint m_pVTable; //Field offset: 0x18
	private GCHandle m_pGCHandle; //Field offset: 0x20
	private AddPlayerToList m_AddPlayerToList; //Field offset: 0x28
	private PlayersFailedToRespond m_PlayersFailedToRespond; //Field offset: 0x30
	private PlayersRefreshComplete m_PlayersRefreshComplete; //Field offset: 0x38

	public ISteamMatchmakingPlayersResponse(AddPlayerToList onAddPlayerToList, PlayersFailedToRespond onPlayersFailedToRespond, PlayersRefreshComplete onPlayersRefreshComplete) { }

	protected override void Finalize() { }

	private void InternalOnAddPlayerToList(nint thisptr, nint pchName, int nScore, float flTimePlayed) { }

	private void InternalOnPlayersFailedToRespond(nint thisptr) { }

	private void InternalOnPlayersRefreshComplete(nint thisptr) { }

	public static nint op_Explicit(ISteamMatchmakingPlayersResponse that) { }

}
