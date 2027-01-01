namespace Steamworks;

public struct HTTPRequestHandle : IEquatable<HTTPRequestHandle>, IComparable<HTTPRequestHandle>
{
	public static readonly HTTPRequestHandle Invalid; //Field offset: 0x0
	public uint m_HTTPRequestHandle; //Field offset: 0x0

	private static HTTPRequestHandle() { }

	public HTTPRequestHandle(uint value) { }

	public int CompareTo(HTTPRequestHandle other) { }

	public override bool Equals(object other) { }

	public bool Equals(HTTPRequestHandle other) { }

	public override int GetHashCode() { }

	public static bool op_Equality(HTTPRequestHandle x, HTTPRequestHandle y) { }

	public static HTTPRequestHandle op_Explicit(uint value) { }

	public static uint op_Explicit(HTTPRequestHandle that) { }

	public static bool op_Inequality(HTTPRequestHandle x, HTTPRequestHandle y) { }

	public override string ToString() { }

}
