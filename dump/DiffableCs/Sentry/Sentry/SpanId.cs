namespace Sentry;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
public struct SpanId : IEquatable<SpanId>, ISentryJsonSerializable
{
	private static readonly char[] HexChars; //Field offset: 0x0
	private static readonly RandomValuesFactory Random; //Field offset: 0x8
	public static readonly SpanId Empty; //Field offset: 0x10
	private readonly long _value; //Field offset: 0x0

	private static SpanId() { }

	public SpanId(string value) { }

	public SpanId(long value) { }

	public static SpanId Create() { }

	public bool Equals(SpanId other) { }

	[NullableContext(2)]
	public override bool Equals(object obj) { }

	public static SpanId FromJson(JsonElement json) { }

	public override int GetHashCode() { }

	private long GetValue() { }

	public static bool op_Equality(SpanId left, SpanId right) { }

	public static SpanId Parse(string value) { }

	public override string ToString() { }

	[NullableContext(0)]
	internal bool TryFormat(Span<char> destination) { }

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger _) { }

}
