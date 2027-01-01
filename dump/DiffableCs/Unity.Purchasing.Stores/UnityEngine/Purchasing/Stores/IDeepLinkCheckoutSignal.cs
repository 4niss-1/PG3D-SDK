namespace UnityEngine.Purchasing.Stores;

[NullableContext(1)]
internal interface IDeepLinkCheckoutSignal : IDisposable
{

	public Task<string> Task
	{
		 get { } //Length: 0
	}

	public Task<string> get_Task() { }

}
