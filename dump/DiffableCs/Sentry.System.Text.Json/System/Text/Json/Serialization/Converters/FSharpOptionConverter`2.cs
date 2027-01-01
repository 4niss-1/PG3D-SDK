namespace System.Text.Json.Serialization.Converters;

internal sealed class FSharpOptionConverter`2
{
	private readonly JsonConverter<TElement> _elementConverter; //Field offset: 0x0
	private readonly Func<TOption, TElement> _optionValueGetter; //Field offset: 0x0
	private readonly Func<TElement, TOption> _optionConstructor; //Field offset: 0x0

	internal override Type ElementType
	{
		 get { } //Length: 56
	}

	public override bool HandleNull
	{
		 get { } //Length: 3
	}

	[RequiresDynamicCode("Uses Reflection to access FSharp.Core components at runtime.")]
	[RequiresUnreferencedCode("Uses Reflection to access FSharp.Core components at runtime.")]
	public FSharpOptionConverter`2(JsonConverter<TElement> elementConverter) { }

	internal override Type get_ElementType() { }

	public override bool get_HandleNull() { }

	internal override bool OnTryWrite(Utf8JsonWriter writer, TOption value, JsonSerializerOptions options, ref WriteStack state) { }

	public override void Write(Utf8JsonWriter writer, TOption value, JsonSerializerOptions options) { }

}
