namespace Facebook.Unity;

internal class AppRequestResult : ResultBase, IAppRequestResult, IResult
{
	[CompilerGenerated]
	private string <RequestID>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private IEnumerable<string> <To>k__BackingField; //Field offset: 0x58

	public string RequestID
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public IEnumerable<string> To
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public AppRequestResult(ResultContainer resultContainer) { }

	[CompilerGenerated]
	public string get_RequestID() { }

	[CompilerGenerated]
	public IEnumerable<string> get_To() { }

	[CompilerGenerated]
	private void set_RequestID(string value) { }

	[CompilerGenerated]
	private void set_To(IEnumerable<string> value) { }

	public override string ToString() { }

}
