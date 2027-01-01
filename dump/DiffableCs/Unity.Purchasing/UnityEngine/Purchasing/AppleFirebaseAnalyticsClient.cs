namespace UnityEngine.Purchasing;

[Preserve]
internal class AppleFirebaseAnalyticsClient : IFirebaseAnalyticsClient, IFirebaseDefaultAppState
{

	public bool IsDefaultAppConfigured
	{
		 get { } //Length: 3
	}

	public AppleFirebaseAnalyticsClient() { }

	public Task<string> FetchAppIdAsync() { }

	public Task<string> FetchAppInstanceIdAsync() { }

	public Task<ValueTuple<string, bool>> FetchSessionIdAsync() { }

	public bool get_IsDefaultAppConfigured() { }

}
