namespace Steamworks;

public struct InputAnalogActionHandle_t : IEquatable<InputAnalogActionHandle_t>, IComparable<InputAnalogActionHandle_t>
{
	public ulong m_InputAnalogActionHandle; //Field offset: 0x0

	public InputAnalogActionHandle_t(ulong value) { }

	public int CompareTo(InputAnalogActionHandle_t other) { }

	public override bool Equals(object other) { }

	public bool Equals(InputAnalogActionHandle_t other) { }

	public override int GetHashCode() { }

	public static bool op_Equality(InputAnalogActionHandle_t x, InputAnalogActionHandle_t y) { }

	public static InputAnalogActionHandle_t op_Explicit(ulong value) { }

	public static ulong op_Explicit(InputAnalogActionHandle_t that) { }

	public static bool op_Inequality(InputAnalogActionHandle_t x, InputAnalogActionHandle_t y) { }

	public override string ToString() { }

}
