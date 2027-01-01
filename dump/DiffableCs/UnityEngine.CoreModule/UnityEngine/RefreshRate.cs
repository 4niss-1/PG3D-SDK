namespace UnityEngine;

[NativeType("Runtime/Graphics/RefreshRate.h")]
public struct RefreshRate : IEquatable<RefreshRate>, IComparable<RefreshRate>
{
	public uint numerator; //Field offset: 0x0
	public uint denominator; //Field offset: 0x4

	public double value
	{
		 get { } //Length: 26
	}

	public int CompareTo(RefreshRate other) { }

	public bool Equals(RefreshRate other) { }

	public double get_value() { }

	public override string ToString() { }

}
