namespace Facebook.Unity;

internal class LoginStatusResult : LoginResult, ILoginStatusResult, ILoginResult, IResult
{
	public static readonly string FailedKey; //Field offset: 0x0
	[CompilerGenerated]
	private bool <Failed>k__BackingField; //Field offset: 0x60

	public bool Failed
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private static LoginStatusResult() { }

	internal LoginStatusResult(ResultContainer resultContainer) { }

	[CompilerGenerated]
	public bool get_Failed() { }

	[CompilerGenerated]
	private void set_Failed(bool value) { }

	public override string ToString() { }

}
