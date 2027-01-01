namespace System.Text.Json.Nodes;

[DebuggerDisplay("JsonObject[{Count}]")]
[DebuggerTypeProxy(typeof(DebugView))]
[Nullable(0)]
[NullableContext(1)]
internal sealed class JsonObject : JsonNode, IDictionary<string, JsonNode>, ICollection<KeyValuePair<string, JsonNode>>, IEnumerable<KeyValuePair<string, JsonNode>>, IEnumerable
{
	[ExcludeFromCodeCoverage]
	private sealed class DebugView
	{

	}

	private Nullable<JsonElement> _jsonElement; //Field offset: 0x20
	private JsonPropertyDictionary<JsonNode> _dictionary; //Field offset: 0x38

	public int Count
	{
		 get { } //Length: 86
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	internal JsonPropertyDictionary<JsonNode> Dictionary
	{
		 get { } //Length: 17
	}

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Text.Json.Nodes.JsonNode>>.IsReadOnly
	{
		 get { } //Length: 3
	}

	private ICollection<string> System.Collections.Generic.IDictionary<System.String,System.Text.Json.Nodes.JsonNode>.Keys
	{
		 get { } //Length: 86
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	private ICollection<JsonNode> System.Collections.Generic.IDictionary<System.String,System.Text.Json.Nodes.JsonNode>.Values
	{
		 get { } //Length: 86
	}

	public JsonObject(Nullable<JsonNodeOptions> options = null) { }

	internal JsonObject(JsonElement element, Nullable<JsonNodeOptions> options = null) { }

	public void Add(KeyValuePair<string, JsonNode> property) { }

	public void Add(string propertyName, JsonNode value) { }

	public void Clear() { }

	public bool ContainsKey(string propertyName) { }

	private void DetachParent(JsonNode item) { }

	public int get_Count() { }

	internal JsonPropertyDictionary<JsonNode> get_Dictionary() { }

	public IEnumerator<KeyValuePair<string, JsonNode>> GetEnumerator() { }

	internal JsonNode GetItem(string propertyName) { }

	private void GetUnderlyingRepresentation(out JsonPropertyDictionary<JsonNode> dictionary, out Nullable<JsonElement> jsonElement) { }

	private JsonPropertyDictionary<JsonNode> InitializeDictionary() { }

	public bool Remove(string propertyName) { }

	internal void SetItem(string propertyName, JsonNode value) { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Text.Json.Nodes.JsonNode>>.Contains(KeyValuePair<string, JsonNode> item) { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Text.Json.Nodes.JsonNode>>.CopyTo(KeyValuePair<string, JsonNode>[] array, int index) { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Text.Json.Nodes.JsonNode>>.get_IsReadOnly() { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Text.Json.Nodes.JsonNode>>.Remove(KeyValuePair<string, JsonNode> item) { }

	private ICollection<string> System.Collections.Generic.IDictionary<System.String,System.Text.Json.Nodes.JsonNode>.get_Keys() { }

	private ICollection<JsonNode> System.Collections.Generic.IDictionary<System.String,System.Text.Json.Nodes.JsonNode>.get_Values() { }

	private bool System.Collections.Generic.IDictionary<System.String,System.Text.Json.Nodes.JsonNode>.TryGetValue(string propertyName, out JsonNode jsonNode) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public bool TryGetPropertyValue(string propertyName, out JsonNode jsonNode) { }

	public override void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options = null) { }

}
