namespace com.amazon.mas.cpt.ads;

public sealed class AdResizedDelegator : IDelegator
{
	public readonly AdResizedDelegate responseDelegate; //Field offset: 0x10

	public AdResizedDelegator(AdResizedDelegate responseDelegate) { }

	public void ExecuteError(AmazonException e) { }

	public void ExecuteSuccess() { }

	public void ExecuteSuccess(Dictionary<string, object> objectDictionary) { }

}
