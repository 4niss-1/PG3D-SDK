namespace System.Text.Json.Nodes;

[DebuggerDisplay("JsonArray[{List.Count}]")]
[DebuggerTypeProxy(typeof(DebugView))]
[Nullable(0)]
[NullableContext(2)]
internal sealed class JsonArray : JsonNode, IList<JsonNode>, ICollection<JsonNode>, IEnumerable<JsonNode>, IEnumerable
{
	[ExcludeFromCodeCoverage]
	private sealed class DebugView
	{

	}

	private Nullable<JsonElement> _jsonElement; //Field offset: 0x20
	private List<JsonNode> _list; //Field offset: 0x38

	public int Count
	{
		 get { } //Length: 75
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	internal List<JsonNode> List
	{
		 get { } //Length: 17
	}

	private bool System.Collections.Generic.ICollection<System.Text.Json.Nodes.JsonNode>.IsReadOnly
	{
		 get { } //Length: 3
	}

	internal JsonArray(JsonElement element, Nullable<JsonNodeOptions> options = null) { }

	public void Add(JsonNode item) { }

	public void Clear() { }

	public bool Contains(JsonNode item) { }

	private static void DetachParent(JsonNode item) { }

	public int get_Count() { }

	internal List<JsonNode> get_List() { }

	public IEnumerator<JsonNode> GetEnumerator() { }

	internal JsonNode GetItem(int index) { }

	private void GetUnderlyingRepresentation(out List<JsonNode> list, out Nullable<JsonElement> jsonElement) { }

	public int IndexOf(JsonNode item) { }

	private List<JsonNode> InitializeList() { }

	public void Insert(int index, JsonNode item) { }

	public bool Remove(JsonNode item) { }

	public void RemoveAt(int index) { }

	internal void SetItem(int index, JsonNode value) { }

	private void System.Collections.Generic.ICollection<System.Text.Json.Nodes.JsonNode>.CopyTo(JsonNode[] array, int index) { }

	private bool System.Collections.Generic.ICollection<System.Text.Json.Nodes.JsonNode>.get_IsReadOnly() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[NullableContext(1)]
	public override void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options = null) { }

}
