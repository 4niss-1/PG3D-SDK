namespace UnityEngine.Purchasing;

internal class StoreConnectionStateService : IStoreConnectionStateService
{
	private Nullable<ConnectionState> m_StoreConnectionState; //Field offset: 0x10

	public StoreConnectionStateService() { }

	public ConnectionState GetConnectionState() { }

	public void SetConnectionState(ConnectionState connectionState) { }

}
