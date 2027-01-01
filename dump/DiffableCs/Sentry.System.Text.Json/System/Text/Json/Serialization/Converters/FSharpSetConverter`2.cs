namespace System.Text.Json.Serialization.Converters;

internal sealed class FSharpSetConverter`2
{
	private readonly Func<IEnumerable<TElement>, TSet> _setConstructor; //Field offset: 0x0

	internal override bool SupportsCreateObjectDelegate
	{
		 get { } //Length: 3
	}

	[RequiresDynamicCode("Uses Reflection to access FSharp.Core components at runtime.")]
	[RequiresUnreferencedCode("Uses Reflection to access FSharp.Core components at runtime.")]
	public FSharpSetConverter`2() { }

	internal override bool get_SupportsCreateObjectDelegate() { }

}
