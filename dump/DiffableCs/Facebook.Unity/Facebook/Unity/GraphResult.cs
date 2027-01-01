namespace Facebook.Unity;

internal class GraphResult : ResultBase, IGraphResult, IResult
{
	[CompilerGenerated]
	private IList<object> <ResultList>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private Texture2D <Texture>k__BackingField; //Field offset: 0x58

	private IList<object> ResultList
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Texture2D Texture
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal GraphResult(UnityWebRequestAsyncOperation result) { }

	[CompilerGenerated]
	public Texture2D get_Texture() { }

	private void Init(string rawResult) { }

	[CompilerGenerated]
	private void set_ResultList(IList<object> value) { }

	[CompilerGenerated]
	private void set_Texture(Texture2D value) { }

}
