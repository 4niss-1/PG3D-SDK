namespace FluentValidation.Resources;

public class LazyStringSource : IStringSource
{
	private readonly Func<ICommonContext, string> _stringProvider; //Field offset: 0x10

	public LazyStringSource(Func<ICommonContext, string> stringProvider) { }

	public string GetString(ICommonContext context) { }

}
