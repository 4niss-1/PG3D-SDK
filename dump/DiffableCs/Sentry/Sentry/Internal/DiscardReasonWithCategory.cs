namespace Sentry.Internal;

[IsReadOnly]
internal struct DiscardReasonWithCategory : IEquatable<DiscardReasonWithCategory>, IComparable<DiscardReasonWithCategory>, IComparable
{
	[CompilerGenerated]
	private readonly DiscardReason <Reason>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly DataCategory <Category>k__BackingField; //Field offset: 0x8

	public DataCategory Category
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DiscardReason Reason
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	[NullableContext(1)]
	public DiscardReasonWithCategory(string reason, string category) { }

	public DiscardReasonWithCategory(DiscardReason reason, DataCategory category) { }

	public int CompareTo(DiscardReasonWithCategory other) { }

	[NullableContext(2)]
	public int CompareTo(object obj) { }

	public bool Equals(DiscardReasonWithCategory other) { }

	[NullableContext(2)]
	public override bool Equals(object obj) { }

	[CompilerGenerated]
	public DataCategory get_Category() { }

	[CompilerGenerated]
	public DiscardReason get_Reason() { }

	public override int GetHashCode() { }

	[NullableContext(1)]
	public override string ToString() { }

}
