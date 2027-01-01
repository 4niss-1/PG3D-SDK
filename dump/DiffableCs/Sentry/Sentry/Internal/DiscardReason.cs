namespace Sentry.Internal;

[IsReadOnly]
internal struct DiscardReason : IEquatable<DiscardReason>, IComparable<DiscardReason>, IEnumeration, IComparable
{
	public static DiscardReason BeforeSend; //Field offset: 0x0
	public static DiscardReason BufferOverflow; //Field offset: 0x8
	public static DiscardReason CacheOverflow; //Field offset: 0x10
	public static DiscardReason EventProcessor; //Field offset: 0x18
	public static DiscardReason NetworkError; //Field offset: 0x20
	public static DiscardReason QueueOverflow; //Field offset: 0x28
	public static DiscardReason SendError; //Field offset: 0x30
	public static DiscardReason RateLimitBackoff; //Field offset: 0x38
	public static DiscardReason SampleRate; //Field offset: 0x40
	public static DiscardReason Backpressure; //Field offset: 0x48
	[Nullable(1)]
	private readonly string _value; //Field offset: 0x0

	[Nullable(1)]
	private string Sentry.Internal.IEnumeration.Value
	{
		[NullableContext(1)]
		 get { } //Length: 4
	}

	private static DiscardReason() { }

	[NullableContext(1)]
	public DiscardReason(string value) { }

	public int CompareTo(DiscardReason other) { }

	[NullableContext(2)]
	public int CompareTo(object obj) { }

	public bool Equals(DiscardReason other) { }

	[NullableContext(2)]
	public override bool Equals(object obj) { }

	public override int GetHashCode() { }

	[NullableContext(1)]
	private string Sentry.Internal.IEnumeration.get_Value() { }

	[NullableContext(1)]
	public override string ToString() { }

	public DiscardReasonWithCategory WithCategory(DataCategory category) { }

}
