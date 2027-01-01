namespace UnityEngine.Purchasing.LiveContentAdapterService.Http;

internal interface IHttpClient
{

	public Task<HttpClientResponse> MakeRequestAsync(string method, string url, byte[] body, Dictionary<string, string> headers, int requestTimeout) { }

}
