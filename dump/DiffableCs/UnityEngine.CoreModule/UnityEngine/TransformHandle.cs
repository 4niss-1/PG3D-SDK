namespace UnityEngine;

[NativeClass("TransformHandle")]
[UsedByNativeCode]
public struct TransformHandle : IEquatable<TransformHandle>, IComparable<TransformHandle>
{
	internal nint pTransformData; //Field offset: 0x0
	[SerializeField]
	internal EntityId id; //Field offset: 0x8

	public int CompareTo(TransformHandle other) { }

	public override bool Equals(object obj) { }

	public bool Equals(TransformHandle other) { }

	public override int GetHashCode() { }

}
