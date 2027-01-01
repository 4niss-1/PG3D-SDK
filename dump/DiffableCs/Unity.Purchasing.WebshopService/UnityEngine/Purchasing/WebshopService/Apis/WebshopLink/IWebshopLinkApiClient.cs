namespace UnityEngine.Purchasing.WebshopService.Apis.WebshopLink;

internal interface IWebshopLinkApiClient
{

	public Task<Response<WebshopLink>> CreateWebshopLinkAsync(CreateWebshopLinkRequest request, Configuration operationConfiguration = null) { }

}
