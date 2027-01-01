namespace Steamworks;

public struct AppId_t : IEquatable<AppId_t>, IComparable<AppId_t>
{
	public static readonly AppId_t Invalid; //Field offset: 0x0
	public uint m_AppId; //Field offset: 0x0

	private static AppId_t() { }

	public AppId_t(uint value) { }

	public int CompareTo(AppId_t other) { }

	public override bool Equals(object other) { }

	public bool Equals(AppId_t other) { }

	public override int GetHashCode() { }

	public static bool op_Equality(AppId_t x, AppId_t y) { }

	public static AppId_t op_Explicit(uint value) { }

	public static uint op_Explicit(AppId_t that) { }

	public static bool op_Inequality(AppId_t x, AppId_t y) { }

	public override string ToString() { }

}
