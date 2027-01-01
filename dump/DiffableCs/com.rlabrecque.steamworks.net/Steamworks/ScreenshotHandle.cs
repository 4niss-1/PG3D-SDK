namespace Steamworks;

public struct ScreenshotHandle : IEquatable<ScreenshotHandle>, IComparable<ScreenshotHandle>
{
	public static readonly ScreenshotHandle Invalid; //Field offset: 0x0
	public uint m_ScreenshotHandle; //Field offset: 0x0

	private static ScreenshotHandle() { }

	public ScreenshotHandle(uint value) { }

	public int CompareTo(ScreenshotHandle other) { }

	public override bool Equals(object other) { }

	public bool Equals(ScreenshotHandle other) { }

	public override int GetHashCode() { }

	public static bool op_Equality(ScreenshotHandle x, ScreenshotHandle y) { }

	public static ScreenshotHandle op_Explicit(uint value) { }

	public static uint op_Explicit(ScreenshotHandle that) { }

	public static bool op_Inequality(ScreenshotHandle x, ScreenshotHandle y) { }

	public override string ToString() { }

}
