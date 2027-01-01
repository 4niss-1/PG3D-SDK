namespace Steamworks;

public struct HSteamNetPollGroup : IEquatable<HSteamNetPollGroup>, IComparable<HSteamNetPollGroup>
{
	public static readonly HSteamNetPollGroup Invalid; //Field offset: 0x0
	public uint m_HSteamNetPollGroup; //Field offset: 0x0

	private static HSteamNetPollGroup() { }

	public HSteamNetPollGroup(uint value) { }

	public int CompareTo(HSteamNetPollGroup other) { }

	public override bool Equals(object other) { }

	public bool Equals(HSteamNetPollGroup other) { }

	public override int GetHashCode() { }

	public static bool op_Equality(HSteamNetPollGroup x, HSteamNetPollGroup y) { }

	public static HSteamNetPollGroup op_Explicit(uint value) { }

	public static uint op_Explicit(HSteamNetPollGroup that) { }

	public static bool op_Inequality(HSteamNetPollGroup x, HSteamNetPollGroup y) { }

	public override string ToString() { }

}
