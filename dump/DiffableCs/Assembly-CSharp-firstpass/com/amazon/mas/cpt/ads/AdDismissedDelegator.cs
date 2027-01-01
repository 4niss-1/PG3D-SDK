namespace com.amazon.mas.cpt.ads;

public sealed class AdDismissedDelegator : IDelegator
{
	public readonly AdDismissedDelegate responseDelegate; //Field offset: 0x10

	public AdDismissedDelegator(AdDismissedDelegate responseDelegate) { }

	public void ExecuteError(AmazonException e) { }

	public void ExecuteSuccess() { }

	public void ExecuteSuccess(Dictionary<string, object> objectDictionary) { }

}
