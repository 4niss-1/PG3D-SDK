namespace UnityEngine.Purchasing.Stores;

[NullableContext(1)]
internal interface IStoreOverrideLookupClient
{

	public Task<Dictionary<string, StoreOverrideMatch>> Lookup(string store) { }

}
