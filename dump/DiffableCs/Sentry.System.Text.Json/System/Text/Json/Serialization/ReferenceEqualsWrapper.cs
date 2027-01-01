namespace System.Text.Json.Serialization;

[IsReadOnly]
internal struct ReferenceEqualsWrapper : IEquatable<ReferenceEqualsWrapper>
{
	private readonly object _object; //Field offset: 0x0

	public ReferenceEqualsWrapper(object obj) { }

	public override bool Equals(object obj) { }

	public bool Equals(ReferenceEqualsWrapper obj) { }

	public override int GetHashCode() { }

}
