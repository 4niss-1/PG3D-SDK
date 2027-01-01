namespace UnityEngine.Purchasing;

internal interface IFirebaseAnalyticsClient
{

	public Task<string> FetchAppIdAsync() { }

	public Task<string> FetchAppInstanceIdAsync() { }

	public Task<ValueTuple<string, bool>> FetchSessionIdAsync() { }

}
