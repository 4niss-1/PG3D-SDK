namespace com.amazon.mas.cpt.ads;

public sealed class AdLoadedDelegator : IDelegator
{
	public readonly AdLoadedDelegate responseDelegate; //Field offset: 0x10

	public AdLoadedDelegator(AdLoadedDelegate responseDelegate) { }

	public void ExecuteError(AmazonException e) { }

	public void ExecuteSuccess() { }

	public void ExecuteSuccess(Dictionary<string, object> objectDictionary) { }

}
