namespace Sentry.Protocol;

[Nullable(0)]
[NullableContext(2)]
public sealed class Response : ISentryJsonSerializable, ICloneable<Response>, IUpdatable<Response>, IUpdatable
{
	[CompilerGenerated]
	private RedactedHeaders <InternalHeaders>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<long> <BodySize>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Cookies>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private object <Data>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Nullable<short> <StatusCode>k__BackingField; //Field offset: 0x38

	public Nullable<long> BodySize
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Cookies
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public object Data
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[Nullable(1)]
	public IDictionary<string, string> Headers
	{
		[NullableContext(1)]
		 get { } //Length: 106
	}

	internal RedactedHeaders InternalHeaders
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public Nullable<short> StatusCode
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Response() { }

	[NullableContext(1)]
	public Response Clone() { }

	[NullableContext(1)]
	public static Response FromJson(JsonElement json) { }

	[CompilerGenerated]
	public Nullable<long> get_BodySize() { }

	[CompilerGenerated]
	public string get_Cookies() { }

	[CompilerGenerated]
	public object get_Data() { }

	[NullableContext(1)]
	public IDictionary<string, string> get_Headers() { }

	[CompilerGenerated]
	internal RedactedHeaders get_InternalHeaders() { }

	[CompilerGenerated]
	public Nullable<short> get_StatusCode() { }

	[CompilerGenerated]
	public void set_BodySize(Nullable<long> value) { }

	[CompilerGenerated]
	public void set_Cookies(string value) { }

	[CompilerGenerated]
	public void set_Data(object value) { }

	[CompilerGenerated]
	private void set_InternalHeaders(RedactedHeaders value) { }

	[CompilerGenerated]
	public void set_StatusCode(Nullable<short> value) { }

	[NullableContext(1)]
	public void UpdateFrom(Response source) { }

	[NullableContext(1)]
	public void UpdateFrom(object source) { }

	[NullableContext(1)]
	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}
