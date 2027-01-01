namespace com.amazon.mas.cpt.ads;

public sealed class AdFailedToLoadDelegator : IDelegator
{
	public readonly AdFailedToLoadDelegate responseDelegate; //Field offset: 0x10

	public AdFailedToLoadDelegator(AdFailedToLoadDelegate responseDelegate) { }

	public void ExecuteError(AmazonException e) { }

	public void ExecuteSuccess() { }

	public void ExecuteSuccess(Dictionary<string, object> objectDictionary) { }

}
