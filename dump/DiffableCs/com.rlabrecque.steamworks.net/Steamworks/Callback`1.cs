namespace Steamworks;

public sealed class Callback`1 : Callback, IDisposable
{
	public delegate DispatchDelegate
	{

		public DispatchDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(T param, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(T param) { }

	}

	[CompilerGenerated]
	private DispatchDelegate<T> m_Func; //Field offset: 0x0
	private bool m_bGameServer; //Field offset: 0x0
	private bool m_bIsRegistered; //Field offset: 0x0
	private bool m_bDisposed; //Field offset: 0x0

	private event DispatchDelegate<T> m_Func
	{
		[CompilerGenerated]
		 add { } //Length: 192
		[CompilerGenerated]
		 remove { } //Length: 192
	}

	public override bool IsGameServer
	{
		 get { } //Length: 5
	}

	public Callback`1(DispatchDelegate<T> func, bool bGameServer = false) { }

	[CompilerGenerated]
	private void add_m_Func(DispatchDelegate<T> value) { }

	public static Callback<T> Create(DispatchDelegate<T> func) { }

	public static Callback<T> CreateGameServer(DispatchDelegate<T> func) { }

	public void Dispose() { }

	protected override void Finalize() { }

	public override bool get_IsGameServer() { }

	internal override Type GetCallbackType() { }

	internal override void OnRunCallback(nint pvParam) { }

	public void Register(DispatchDelegate<T> func) { }

	[CompilerGenerated]
	private void remove_m_Func(DispatchDelegate<T> value) { }

	internal override void SetUnregistered() { }

	public void Unregister() { }

}
