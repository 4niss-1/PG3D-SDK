namespace Steamworks;

public struct AccountID_t : IEquatable<AccountID_t>, IComparable<AccountID_t>
{
	public uint m_AccountID; //Field offset: 0x0

	public AccountID_t(uint value) { }

	public int CompareTo(AccountID_t other) { }

	public override bool Equals(object other) { }

	public bool Equals(AccountID_t other) { }

	public override int GetHashCode() { }

	public static bool op_Equality(AccountID_t x, AccountID_t y) { }

	public static AccountID_t op_Explicit(uint value) { }

	public static uint op_Explicit(AccountID_t that) { }

	public static bool op_Inequality(AccountID_t x, AccountID_t y) { }

	public override string ToString() { }

}
