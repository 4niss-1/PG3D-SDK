namespace Steamworks;

public struct SNetSocket_t : IEquatable<SNetSocket_t>, IComparable<SNetSocket_t>
{
	public uint m_SNetSocket; //Field offset: 0x0

	public SNetSocket_t(uint value) { }

	public int CompareTo(SNetSocket_t other) { }

	public override bool Equals(object other) { }

	public bool Equals(SNetSocket_t other) { }

	public override int GetHashCode() { }

	public static bool op_Equality(SNetSocket_t x, SNetSocket_t y) { }

	public static SNetSocket_t op_Explicit(uint value) { }

	public static uint op_Explicit(SNetSocket_t that) { }

	public static bool op_Inequality(SNetSocket_t x, SNetSocket_t y) { }

	public override string ToString() { }

}
