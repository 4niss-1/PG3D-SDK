namespace Purchasing.Extension;

internal abstract class InternalStore : Store, IInternalStore, IStore
{
	internal IStoreConnectionStateService StoreConnectionStateService; //Field offset: 0x58

	protected InternalStore() { }

	public ConnectionState GetStoreConnectionState() { }

	public void SetStoreConnectionState(ConnectionState connectionState) { }

}
