namespace Sentry;

[DebuggerDisplay("Message: {Message}, Type: {Type}")]
[Nullable(0)]
[NullableContext(2)]
public sealed class Breadcrumb : ISentryJsonSerializable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair<string, string>, string> <>9__14_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<KeyValuePair<string, string>, string> <>9__14_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <get_Data>b__14_0(KeyValuePair<string, string> x) { }

		[NullableContext(0)]
		internal string <get_Data>b__14_1(KeyValuePair<string, string> x) { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private readonly IReadOnlyDictionary<string, string> _data; //Field offset: 0x10
	private readonly string _message; //Field offset: 0x18
	private bool _sendDefaultPii; //Field offset: 0x20
	[CompilerGenerated]
	private readonly DateTimeOffset <Timestamp>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly string <Type>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <Category>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly BreadcrumbLevel <Level>k__BackingField; //Field offset: 0x48

	public string Category
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	public IReadOnlyDictionary<string, string> Data
	{
		 get { } //Length: 494
		private set { } //Length: 13
	}

	public BreadcrumbLevel Level
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public string Message
	{
		 get { } //Length: 124
		private set { } //Length: 13
	}

	public DateTimeOffset Timestamp
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public string Type
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[NullableContext(1)]
	public Breadcrumb(string message, string type, IReadOnlyDictionary<string, string> data = null, string category = null, BreadcrumbLevel level = 0) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	internal Breadcrumb(Nullable<DateTimeOffset> timestamp = null, string message = null, string type = null, IReadOnlyDictionary<string, string> data = null, string category = null, BreadcrumbLevel level = 0) { }

	[NullableContext(1)]
	public static Breadcrumb FromJson(JsonElement json) { }

	[CompilerGenerated]
	public string get_Category() { }

	public IReadOnlyDictionary<string, string> get_Data() { }

	[CompilerGenerated]
	public BreadcrumbLevel get_Level() { }

	public string get_Message() { }

	[CompilerGenerated]
	public DateTimeOffset get_Timestamp() { }

	[CompilerGenerated]
	public string get_Type() { }

	internal void Redact() { }

	private void set_Data(IReadOnlyDictionary<string, string> value) { }

	private void set_Message(string value) { }

	[NullableContext(1)]
	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}
