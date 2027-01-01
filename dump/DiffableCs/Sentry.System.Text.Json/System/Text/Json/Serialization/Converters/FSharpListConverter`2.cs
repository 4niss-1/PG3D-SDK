namespace System.Text.Json.Serialization.Converters;

internal sealed class FSharpListConverter`2
{
	private readonly Func<IEnumerable<TElement>, TList> _listConstructor; //Field offset: 0x0

	internal override bool SupportsCreateObjectDelegate
	{
		 get { } //Length: 3
	}

	[RequiresDynamicCode("Uses Reflection to access FSharp.Core components at runtime.")]
	[RequiresUnreferencedCode("Uses Reflection to access FSharp.Core components at runtime.")]
	public FSharpListConverter`2() { }

	internal override bool get_SupportsCreateObjectDelegate() { }

}
