namespace UnityEngine.Purchasing.LiveContentAdapterService;

internal interface ILiveContentAdapterService
{

	public Task<List<ConfigContentData>> GetConfigsContent(string schema = null, string schemaVersion = null, Nullable<int> limit = null, string after = null) { }

}
