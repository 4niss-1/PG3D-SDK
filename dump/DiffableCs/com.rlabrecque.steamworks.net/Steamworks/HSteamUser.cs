namespace Steamworks;

public struct HSteamUser : IEquatable<HSteamUser>, IComparable<HSteamUser>
{
	public int m_HSteamUser; //Field offset: 0x0

	public HSteamUser(int value) { }

	public int CompareTo(HSteamUser other) { }

	public override bool Equals(object other) { }

	public bool Equals(HSteamUser other) { }

	public override int GetHashCode() { }

	public static bool op_Equality(HSteamUser x, HSteamUser y) { }

	public static HSteamUser op_Explicit(int value) { }

	public static int op_Explicit(HSteamUser that) { }

	public static bool op_Inequality(HSteamUser x, HSteamUser y) { }

	public override string ToString() { }

}
