namespace FluentValidation.Resources;

public class LanguageStringSource : IStringSource
{
	private readonly string _key; //Field offset: 0x10
	[CompilerGenerated]
	private Func<ICommonContext, string> <ErrorCodeFunc>k__BackingField; //Field offset: 0x18

	internal Func<ICommonContext, string> ErrorCodeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public LanguageStringSource(string key) { }

	[CompilerGenerated]
	internal Func<ICommonContext, string> get_ErrorCodeFunc() { }

	public virtual string GetString(ICommonContext context) { }

	[CompilerGenerated]
	internal void set_ErrorCodeFunc(Func<ICommonContext, string> value) { }

}
