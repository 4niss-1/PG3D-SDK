namespace Sentry;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public sealed class SentryContexts : IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable, ISentryJsonSerializable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair<string, object>, string> <>9__23_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <WriteTo>b__23_0(KeyValuePair<string, object> x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public KeyValuePair<string, object> kv; //Field offset: 0x10

		public <>c__DisplayClass22_0() { }

		internal object <CopyTo>b__0(string _) { }

		internal object <CopyTo>b__1(string _, object existing) { }

	}

	private readonly ConcurrentDictionary<string, object> _innerDictionary; //Field offset: 0x10

	public App App
	{
		 get { } //Length: 77
	}

	public int Count
	{
		 get { } //Length: 68
	}

	public Device Device
	{
		 get { } //Length: 77
	}

	[Nullable(2)]
	public SentryFeedback Feedback
	{
		[NullableContext(2)]
		 get { } //Length: 77
		[NullableContext(2)]
		 set { } //Length: 157
	}

	public Gpu Gpu
	{
		 get { } //Length: 77
	}

	public bool IsReadOnly
	{
		 get { } //Length: 73
	}

	public object Item
	{
		 get { } //Length: 83
		 set { } //Length: 99
	}

	public ICollection<string> Keys
	{
		 get { } //Length: 68
	}

	public OperatingSystem OperatingSystem
	{
		 get { } //Length: 77
	}

	public Trace Trace
	{
		 get { } //Length: 77
	}

	public ICollection<object> Values
	{
		 get { } //Length: 68
	}

	public SentryContexts() { }

	public void Add(KeyValuePair<string, object> item) { }

	public void Add(string key, object value) { }

	public void Clear() { }

	public bool Contains(KeyValuePair<string, object> item) { }

	public bool ContainsKey(string key) { }

	internal void CopyTo(SentryContexts to) { }

	public void CopyTo(KeyValuePair<string, object>[] array, int arrayIndex) { }

	public static SentryContexts FromJson(JsonElement json) { }

	public App get_App() { }

	public int get_Count() { }

	public Device get_Device() { }

	[NullableContext(2)]
	public SentryFeedback get_Feedback() { }

	public Gpu get_Gpu() { }

	public bool get_IsReadOnly() { }

	public object get_Item(string key) { }

	public ICollection<string> get_Keys() { }

	public OperatingSystem get_OperatingSystem() { }

	public Trace get_Trace() { }

	public ICollection<object> get_Values() { }

	public IEnumerator<KeyValuePair<string, object>> GetEnumerator() { }

	[NullableContext(2)]
	internal SentryContexts NullIfEmpty() { }

	public bool Remove(string key) { }

	public bool Remove(KeyValuePair<string, object> item) { }

	[NullableContext(2)]
	internal void ReplaceWith(SentryContexts contexts) { }

	[NullableContext(2)]
	public void set_Feedback(SentryFeedback value) { }

	public void set_Item(string key, object value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public bool TryGetValue(string key, out object value) { }

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}
