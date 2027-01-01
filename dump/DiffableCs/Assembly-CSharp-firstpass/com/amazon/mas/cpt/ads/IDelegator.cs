namespace com.amazon.mas.cpt.ads;

public interface IDelegator
{

	public void ExecuteError(AmazonException e) { }

	public void ExecuteSuccess(Dictionary<string, object> objDict) { }

	public void ExecuteSuccess() { }

}
