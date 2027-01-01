namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(2)]
internal class StoreService : IStoreService
{
	[Nullable(1)]
	private readonly IStoreConnectUseCase m_StoreConnectUseCase; //Field offset: 0x10
	[Nullable(1)]
	private readonly IStoreWrapper m_StoreWrapper; //Field offset: 0x18

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public event Action<StoreConnectionFailureDescription> OnStoreDisconnected
	{
		 add { } //Length: 88
		 remove { } //Length: 88
	}

	public IAppleStoreExtendedService Apple
	{
		 get { } //Length: 57
	}

	[NullableContext(1)]
	internal StoreService(IStoreConnectUseCase connectUseCase, IStoreWrapper storeWrapper) { }

	public void add_OnStoreDisconnected(Action<StoreConnectionFailureDescription> value) { }

	[NullableContext(1)]
	public Task Connect() { }

	public IAppleStoreExtendedService get_Apple() { }

	public ConnectionState GetConnectionState() { }

	public void remove_OnStoreDisconnected(Action<StoreConnectionFailureDescription> value) { }

}
