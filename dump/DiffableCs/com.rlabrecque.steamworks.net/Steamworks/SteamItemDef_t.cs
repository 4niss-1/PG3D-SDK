namespace Steamworks;

public struct SteamItemDef_t : IEquatable<SteamItemDef_t>, IComparable<SteamItemDef_t>
{
	public int m_SteamItemDef; //Field offset: 0x0

	public SteamItemDef_t(int value) { }

	public int CompareTo(SteamItemDef_t other) { }

	public override bool Equals(object other) { }

	public bool Equals(SteamItemDef_t other) { }

	public override int GetHashCode() { }

	public static bool op_Equality(SteamItemDef_t x, SteamItemDef_t y) { }

	public static SteamItemDef_t op_Explicit(int value) { }

	public static int op_Explicit(SteamItemDef_t that) { }

	public static bool op_Inequality(SteamItemDef_t x, SteamItemDef_t y) { }

	public override string ToString() { }

}
