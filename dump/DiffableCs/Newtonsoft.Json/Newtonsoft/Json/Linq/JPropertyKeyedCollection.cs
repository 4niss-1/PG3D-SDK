namespace Newtonsoft.Json.Linq;

[DefaultMember("Item")]
[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal class JPropertyKeyedCollection
{
	private static readonly IEqualityComparer<string> Comparer; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<string, JToken> _dictionary; //Field offset: 0x18

	public ICollection<string> Keys
	{
		 get { } //Length: 78
	}

	private static JPropertyKeyedCollection() { }

	public JPropertyKeyedCollection() { }

	private void AddKey(string key, JToken item) { }

	protected override void ClearItems() { }

	public bool Compare(JPropertyKeyedCollection other) { }

	public bool Contains(string key) { }

	private void EnsureDictionary() { }

	public ICollection<string> get_Keys() { }

	private string GetKeyForItem(JToken item) { }

	public int IndexOfReference(JToken t) { }

	protected override void InsertItem(int index, JToken item) { }

	protected override void RemoveItem(int index) { }

	private void RemoveKey(string key) { }

	protected override void SetItem(int index, JToken item) { }

	public bool TryGetValue(string key, out JToken value) { }

}
