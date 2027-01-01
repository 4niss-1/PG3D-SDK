namespace System.Text.Json.Serialization.Converters;

internal sealed class FSharpMapConverter`3
{
	private readonly Func<IEnumerable<Tuple<TKey, TValue>>, TMap> _mapConstructor; //Field offset: 0x0

	internal override bool CanHaveMetadata
	{
		 get { } //Length: 3
	}

	internal override bool SupportsCreateObjectDelegate
	{
		 get { } //Length: 3
	}

	[RequiresDynamicCode("Uses Reflection to access FSharp.Core components at runtime.")]
	[RequiresUnreferencedCode("Uses Reflection to access FSharp.Core components at runtime.")]
	public FSharpMapConverter`3() { }

	internal override bool get_CanHaveMetadata() { }

	internal override bool get_SupportsCreateObjectDelegate() { }

}
