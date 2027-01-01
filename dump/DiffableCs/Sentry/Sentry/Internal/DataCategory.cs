namespace Sentry.Internal;

[IsReadOnly]
internal struct DataCategory : IEquatable<DataCategory>, IComparable<DataCategory>, IEnumeration, IComparable
{
	public static DataCategory Attachment; //Field offset: 0x0
	public static DataCategory Default; //Field offset: 0x8
	public static DataCategory Error; //Field offset: 0x10
	public static DataCategory Feedback; //Field offset: 0x18
	public static DataCategory Internal; //Field offset: 0x20
	public static DataCategory Security; //Field offset: 0x28
	public static DataCategory Session; //Field offset: 0x30
	public static DataCategory Span; //Field offset: 0x38
	public static DataCategory Transaction; //Field offset: 0x40
	public static DataCategory Profile; //Field offset: 0x48
	[Nullable(1)]
	private readonly string _value; //Field offset: 0x0

	[Nullable(1)]
	private string Sentry.Internal.IEnumeration.Value
	{
		[NullableContext(1)]
		 get { } //Length: 4
	}

	private static DataCategory() { }

	[NullableContext(1)]
	public DataCategory(string value) { }

	public int CompareTo(DataCategory other) { }

	[NullableContext(2)]
	public int CompareTo(object obj) { }

	public bool Equals(DataCategory other) { }

	[NullableContext(2)]
	public override bool Equals(object obj) { }

	public override int GetHashCode() { }

	[NullableContext(1)]
	private string Sentry.Internal.IEnumeration.get_Value() { }

	[NullableContext(1)]
	public override string ToString() { }

}
