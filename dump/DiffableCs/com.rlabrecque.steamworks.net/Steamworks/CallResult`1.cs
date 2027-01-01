namespace Steamworks;

public sealed class CallResult`1 : CallResult, IDisposable
{
	public delegate APIDispatchDelegate
	{

		public APIDispatchDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(T param, bool bIOFailure, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(T param, bool bIOFailure) { }

	}

	[CompilerGenerated]
	private APIDispatchDelegate<T> m_Func; //Field offset: 0x0
	private SteamAPICall_t m_hAPICall; //Field offset: 0x0
	private bool m_bDisposed; //Field offset: 0x0

	private event APIDispatchDelegate<T> m_Func
	{
		[CompilerGenerated]
		 add { } //Length: 192
		[CompilerGenerated]
		 remove { } //Length: 192
	}

	public SteamAPICall_t Handle
	{
		 get { } //Length: 5
	}

	public CallResult`1(APIDispatchDelegate<T> func = null) { }

	[CompilerGenerated]
	private void add_m_Func(APIDispatchDelegate<T> value) { }

	public void Cancel() { }

	public static CallResult<T> Create(APIDispatchDelegate<T> func = null) { }

	public void Dispose() { }

	protected override void Finalize() { }

	public SteamAPICall_t get_Handle() { }

	internal override Type GetCallbackType() { }

	public bool IsActive() { }

	internal override void OnRunCallResult(nint pvParam, bool bFailed, ulong hSteamAPICall_) { }

	[CompilerGenerated]
	private void remove_m_Func(APIDispatchDelegate<T> value) { }

	public void Set(SteamAPICall_t hAPICall, APIDispatchDelegate<T> func = null) { }

	internal override void SetUnregistered() { }

}
