namespace UnityEngine.Purchasing.WebshopService;

[NullableContext(2)]
internal interface IWebshopService
{

	public Task<WebshopLinkData> GetWebshopLink(string catalogListingId, string impressionId, string locale, string currencyCode, string country, IReadOnlyList<WebshopExternalToken> externalTokens, string customReferenceId, IReadOnlyDictionary<string, string> customMetadata, string linkOutSessionId) { }

	public bool RestrictedTokensAvailable() { }

}
