namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
[TypeConverter(typeof(StringOrRegexTypeConverter))]
public class StringOrRegex
{
	[Nullable(2)]
	internal readonly Regex _regex; //Field offset: 0x10
	[Nullable(2)]
	internal readonly string _string; //Field offset: 0x18

	public StringOrRegex(string stringOrRegex) { }

	public StringOrRegex(Regex regex) { }

	[NullableContext(2)]
	public override bool Equals(object obj) { }

	public override int GetHashCode() { }

	public static StringOrRegex op_Implicit(string stringOrRegex) { }

	public static StringOrRegex op_Implicit(Regex regex) { }

	public override string ToString() { }

}
