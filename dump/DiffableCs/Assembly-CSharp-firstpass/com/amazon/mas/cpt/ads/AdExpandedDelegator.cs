namespace com.amazon.mas.cpt.ads;

public sealed class AdExpandedDelegator : IDelegator
{
	public readonly AdExpandedDelegate responseDelegate; //Field offset: 0x10

	public AdExpandedDelegator(AdExpandedDelegate responseDelegate) { }

	public void ExecuteError(AmazonException e) { }

	public void ExecuteSuccess() { }

	public void ExecuteSuccess(Dictionary<string, object> objectDictionary) { }

}
