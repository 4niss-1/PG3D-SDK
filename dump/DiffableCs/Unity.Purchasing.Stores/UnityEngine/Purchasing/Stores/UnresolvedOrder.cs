namespace UnityEngine.Purchasing.Stores;

[Nullable(0)]
[NullableContext(1)]
internal class UnresolvedOrder : IEquatable<UnresolvedOrder>
{
	internal OrderData orderData; //Field offset: 0x10
	internal int retryCount; //Field offset: 0xB8
	[CompilerGenerated]
	private bool <shouldTryCancel>k__BackingField; //Field offset: 0xBC

	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	internal Guid orderId
	{
		 get { } //Length: 11
	}

	internal bool shouldTryCancel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal UnresolvedOrder(OrderData orderData, int retryCount) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(UnresolvedOrder other) { }

	[CompilerGenerated]
	protected virtual Type get_EqualityContract() { }

	internal Guid get_orderId() { }

	[CompilerGenerated]
	internal bool get_shouldTryCancel() { }

	[CompilerGenerated]
	public override int GetHashCode() { }

	internal void MarkShouldNotTryCancel() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(UnresolvedOrder left, UnresolvedOrder right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(UnresolvedOrder left, UnresolvedOrder right) { }

	[CompilerGenerated]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	private void set_shouldTryCancel(bool value) { }

	[CompilerGenerated]
	public override string ToString() { }

}
