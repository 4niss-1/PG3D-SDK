namespace Facebook.Unity;

internal class PayResult : ResultBase, IPayResult, IResult
{

	public long ErrorCode
	{
		 get { } //Length: 47
	}

	internal PayResult(ResultContainer resultContainer) { }

	public long get_ErrorCode() { }

	public override string ToString() { }

}
