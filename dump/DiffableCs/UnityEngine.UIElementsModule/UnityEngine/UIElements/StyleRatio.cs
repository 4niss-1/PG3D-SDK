namespace UnityEngine.UIElements;

public struct StyleRatio : IStyleValue<Ratio>, IEquatable<StyleRatio>
{
	private Ratio m_Value; //Field offset: 0x0
	private StyleKeyword m_Keyword; //Field offset: 0x4

	public StyleKeyword keyword
	{
		 get { } //Length: 6
		 set { } //Length: 16
	}

	public Ratio value
	{
		 get { } //Length: 16
		 set { } //Length: 10
	}

	public StyleRatio(Ratio value) { }

	public StyleRatio(StyleKeyword keyword) { }

	internal StyleRatio(Ratio value, StyleKeyword keyword) { }

	public static StyleRatio Auto() { }

	public override bool Equals(object obj) { }

	public bool Equals(StyleRatio other) { }

	public StyleKeyword get_keyword() { }

	public Ratio get_value() { }

	public override int GetHashCode() { }

	internal bool IsAuto() { }

	public static bool op_Equality(StyleRatio lhs, StyleRatio rhs) { }

	public static StyleRatio op_Implicit(Ratio value) { }

	public static Ratio op_Implicit(StyleRatio value) { }

	public static StyleRatio op_Implicit(StyleKeyword value) { }

	public static StyleRatio op_Implicit(float value) { }

	public void set_keyword(StyleKeyword value) { }

	public void set_value(Ratio value) { }

	public override string ToString() { }

}
