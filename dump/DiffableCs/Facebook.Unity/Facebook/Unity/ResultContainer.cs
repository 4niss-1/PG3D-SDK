namespace Facebook.Unity;

internal class ResultContainer
{
	private const string CanvasResponseKey; //Field offset: 0x0
	[CompilerGenerated]
	private string <RawResult>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private IDictionary<string, object> <ResultDictionary>k__BackingField; //Field offset: 0x18

	public string RawResult
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public IDictionary<string, object> ResultDictionary
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ResultContainer(IDictionary<string, object> dictionary) { }

	public ResultContainer(string result) { }

	[CompilerGenerated]
	public string get_RawResult() { }

	[CompilerGenerated]
	public IDictionary<string, object> get_ResultDictionary() { }

	private IDictionary<string, object> GetWebFormattedResponseDictionary(IDictionary<string, object> resultDictionary) { }

	[CompilerGenerated]
	private void set_RawResult(string value) { }

	[CompilerGenerated]
	public void set_ResultDictionary(IDictionary<string, object> value) { }

}
