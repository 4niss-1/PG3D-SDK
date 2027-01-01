namespace Steamworks;

public struct HServerListRequest : IEquatable<HServerListRequest>
{
	public static readonly HServerListRequest Invalid; //Field offset: 0x0
	public nint m_HServerListRequest; //Field offset: 0x0

	private static HServerListRequest() { }

	public HServerListRequest(nint value) { }

	public override bool Equals(object other) { }

	public bool Equals(HServerListRequest other) { }

	public override int GetHashCode() { }

	public static bool op_Equality(HServerListRequest x, HServerListRequest y) { }

	public static HServerListRequest op_Explicit(nint value) { }

	public static nint op_Explicit(HServerListRequest that) { }

	public static bool op_Inequality(HServerListRequest x, HServerListRequest y) { }

	public override string ToString() { }

}
