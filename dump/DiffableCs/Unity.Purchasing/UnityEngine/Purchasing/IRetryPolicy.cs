namespace UnityEngine.Purchasing;

[NullableContext(1)]
public interface IRetryPolicy
{

	public Task<bool> ShouldRetry(IRetryPolicyInformation info) { }

}
