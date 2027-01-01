namespace Sentry.Internal;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
internal class RedactedHeaders : IDictionary<string, string>, ICollection<KeyValuePair<string, string>>, IEnumerable<KeyValuePair<string, string>>, IEnumerable
{
	private static readonly string[] SensitiveKeys; //Field offset: 0x0
	private readonly Dictionary<string, string> _inner; //Field offset: 0x10

	public int Count
	{
		 get { } //Length: 68
	}

	public bool IsReadOnly
	{
		 get { } //Length: 3
	}

	public string Item
	{
		 get { } //Length: 83
		 set { } //Length: 149
	}

	public ICollection<string> Keys
	{
		 get { } //Length: 68
	}

	public ICollection<string> Values
	{
		 get { } //Length: 68
	}

	private static RedactedHeaders() { }

	public RedactedHeaders() { }

	public void Add(string key, string value) { }

	public void Add(KeyValuePair<string, string> item) { }

	public void Clear() { }

	public bool Contains(KeyValuePair<string, string> item) { }

	public bool ContainsKey(string key) { }

	public void CopyTo(KeyValuePair<string, string>[] array, int arrayIndex) { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public string get_Item(string key) { }

	public ICollection<string> get_Keys() { }

	public ICollection<string> get_Values() { }

	public IEnumerator<KeyValuePair<string, string>> GetEnumerator() { }

	public static RedactedHeaders op_Implicit(Dictionary<string, string> source) { }

	private static string Redact(string key, string value) { }

	public bool Remove(string key) { }

	public bool Remove(KeyValuePair<string, string> item) { }

	public void set_Item(string key, string value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public bool TryGetValue(string key, out string value) { }

}
