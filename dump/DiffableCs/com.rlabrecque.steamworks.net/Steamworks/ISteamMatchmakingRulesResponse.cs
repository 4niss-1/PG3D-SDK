namespace Steamworks;

public class ISteamMatchmakingRulesResponse
{
	[UnmanagedFunctionPointer(CallingConvention::ThisCall (4))]
	public delegate InternalRulesFailedToRespond
	{

		public InternalRulesFailedToRespond(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(nint thisptr, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(nint thisptr) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::ThisCall (4))]
	public delegate InternalRulesRefreshComplete
	{

		public InternalRulesRefreshComplete(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(nint thisptr, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(nint thisptr) { }

	}

	[UnmanagedFunctionPointer(CallingConvention::ThisCall (4))]
	public delegate InternalRulesResponded
	{

		public InternalRulesResponded(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(nint thisptr, nint pchRule, nint pchValue, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(nint thisptr, nint pchRule, nint pchValue) { }

	}

	public delegate RulesFailedToRespond
	{

		public RulesFailedToRespond(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke() { }

	}

	public delegate RulesRefreshComplete
	{

		public RulesRefreshComplete(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke() { }

	}

	public delegate RulesResponded
	{

		public RulesResponded(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(string pchRule, string pchValue, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(string pchRule, string pchValue) { }

	}

	private class VTable
	{
		public InternalRulesResponded m_VTRulesResponded; //Field offset: 0x10
		public InternalRulesFailedToRespond m_VTRulesFailedToRespond; //Field offset: 0x18
		public InternalRulesRefreshComplete m_VTRulesRefreshComplete; //Field offset: 0x20

		public VTable() { }

	}

	private VTable m_VTable; //Field offset: 0x10
	private nint m_pVTable; //Field offset: 0x18
	private GCHandle m_pGCHandle; //Field offset: 0x20
	private RulesResponded m_RulesResponded; //Field offset: 0x28
	private RulesFailedToRespond m_RulesFailedToRespond; //Field offset: 0x30
	private RulesRefreshComplete m_RulesRefreshComplete; //Field offset: 0x38

	public ISteamMatchmakingRulesResponse(RulesResponded onRulesResponded, RulesFailedToRespond onRulesFailedToRespond, RulesRefreshComplete onRulesRefreshComplete) { }

	protected override void Finalize() { }

	private void InternalOnRulesFailedToRespond(nint thisptr) { }

	private void InternalOnRulesRefreshComplete(nint thisptr) { }

	private void InternalOnRulesResponded(nint thisptr, nint pchRule, nint pchValue) { }

	public static nint op_Explicit(ISteamMatchmakingRulesResponse that) { }

}
