namespace com.amazon.mas.cpt.ads;

public sealed class AdCollapsedDelegator : IDelegator
{
	public readonly AdCollapsedDelegate responseDelegate; //Field offset: 0x10

	public AdCollapsedDelegator(AdCollapsedDelegate responseDelegate) { }

	public void ExecuteError(AmazonException e) { }

	public void ExecuteSuccess() { }

	public void ExecuteSuccess(Dictionary<string, object> objectDictionary) { }

}
