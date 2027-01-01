namespace Steamworks;

public struct SteamNetworkingMicroseconds : IEquatable<SteamNetworkingMicroseconds>, IComparable<SteamNetworkingMicroseconds>
{
	public long m_SteamNetworkingMicroseconds; //Field offset: 0x0

	public SteamNetworkingMicroseconds(long value) { }

	public int CompareTo(SteamNetworkingMicroseconds other) { }

	public override bool Equals(object other) { }

	public bool Equals(SteamNetworkingMicroseconds other) { }

	public override int GetHashCode() { }

	public static bool op_Equality(SteamNetworkingMicroseconds x, SteamNetworkingMicroseconds y) { }

	public static SteamNetworkingMicroseconds op_Explicit(long value) { }

	public static long op_Explicit(SteamNetworkingMicroseconds that) { }

	public static bool op_Inequality(SteamNetworkingMicroseconds x, SteamNetworkingMicroseconds y) { }

	public override string ToString() { }

}
