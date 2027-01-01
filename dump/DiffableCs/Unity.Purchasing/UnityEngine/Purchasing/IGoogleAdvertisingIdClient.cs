namespace UnityEngine.Purchasing;

internal interface IGoogleAdvertisingIdClient
{

	public Task<string> FetchGaidAsync() { }

}
