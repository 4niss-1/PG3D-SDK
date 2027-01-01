namespace UnityEngine.Purchasing.PaymentProviderService.PaymentProvider;

[Preserve]
internal class PaymentProviderApiBaseRequest
{
	private static readonly Regex JsonRegex; //Field offset: 0x0

	private static PaymentProviderApiBaseRequest() { }

	public PaymentProviderApiBaseRequest() { }

	[Preserve]
	public List<string> AddParamsToQueryParams(List<string> queryParams, string key, string value) { }

	[Preserve]
	public List<string> AddParamsToQueryParams(List<string> queryParams, string key, List<string> values, string style, bool explode) { }

	[Preserve]
	public List<string> AddParamsToQueryParams(List<string> queryParams, Dictionary<string, string> modelVars) { }

	[Preserve]
	public List<string> AddParamsToQueryParams(List<string> queryParams, string key, T value) { }

	public byte[] ConstructBody(object o) { }

	public string GenerateAcceptHeader(string[] accepts) { }

	public string GenerateContentTypeHeader(string[] contentTypes) { }

	[Preserve]
	public string GetPathParamString(List<string> pathParam) { }

}
