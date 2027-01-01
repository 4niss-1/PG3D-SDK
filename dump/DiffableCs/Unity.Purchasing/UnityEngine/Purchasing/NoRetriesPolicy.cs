namespace UnityEngine.Purchasing;

public class NoRetriesPolicy : IRetryPolicy
{

	public NoRetriesPolicy() { }

	public virtual Task<bool> ShouldRetry(IRetryPolicyInformation info) { }

}
