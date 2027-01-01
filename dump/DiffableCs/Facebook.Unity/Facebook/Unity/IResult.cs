namespace Facebook.Unity;

public interface IResult
{

	public string Error
	{
		 get { } //Length: 0
	}

	public IDictionary<string, object> ResultDictionary
	{
		 get { } //Length: 0
	}

	public string get_Error() { }

	public IDictionary<string, object> get_ResultDictionary() { }

}
