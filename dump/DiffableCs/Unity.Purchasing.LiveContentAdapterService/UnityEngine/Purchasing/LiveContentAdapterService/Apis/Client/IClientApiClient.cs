namespace UnityEngine.Purchasing.LiveContentAdapterService.Apis.Client;

internal interface IClientApiClient
{

	public Task<Response<List<ClientFileWithContent>>> GetPlayerConfigsContentAsync(GetPlayerConfigsContentRequest request, Configuration operationConfiguration = null) { }

}
