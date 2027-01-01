namespace System.Text.Json.Serialization.Metadata;

internal class JsonTypeInfoResolverChain : IJsonTypeInfoResolver, IBuiltInJsonTypeInfoResolver
{

	public override bool IsReadOnly
	{
		 get { } //Length: 3
	}

	public JsonTypeInfoResolverChain() { }

	internal void AddFlattened(IJsonTypeInfoResolver resolver) { }

	public override bool get_IsReadOnly() { }

	public JsonTypeInfo GetTypeInfo(Type type, JsonSerializerOptions options) { }

	protected override void OnCollectionModifying() { }

	private bool System.Text.Json.Serialization.Metadata.IBuiltInJsonTypeInfoResolver.IsCompatibleWithOptions(JsonSerializerOptions options) { }

	public override string ToString() { }

}
