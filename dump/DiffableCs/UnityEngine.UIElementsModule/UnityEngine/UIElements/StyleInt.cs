namespace UnityEngine.UIElements;

public struct StyleInt : IStyleValue<int>, IEquatable<StyleInt>
{
	[SerializeField]
	private int m_Value; //Field offset: 0x0
	[SerializeField]
	private StyleKeyword m_Keyword; //Field offset: 0x4

	public StyleKeyword keyword
	{
		 get { } //Length: 6
		 set { } //Length: 4
	}

	public int value
	{
		 get { } //Length: 12
		 set { } //Length: 10
	}

	public StyleInt(int v) { }

	public StyleInt(StyleKeyword keyword) { }

	internal StyleInt(int v, StyleKeyword keyword) { }

	public bool Equals(StyleInt other) { }

	public override bool Equals(object obj) { }

	public StyleKeyword get_keyword() { }

	public int get_value() { }

	public override int GetHashCode() { }

	public static bool op_Equality(StyleInt lhs, StyleInt rhs) { }

	public static StyleInt op_Implicit(StyleKeyword keyword) { }

	public static StyleInt op_Implicit(int v) { }

	public void set_keyword(StyleKeyword value) { }

	public void set_value(int value) { }

	public override string ToString() { }

}
