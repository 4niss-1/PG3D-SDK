namespace UnityEngine.UIElements;

public struct StyleFloat : IStyleValue<float>, IEquatable<StyleFloat>
{
	[SerializeField]
	private float m_Value; //Field offset: 0x0
	[SerializeField]
	private StyleKeyword m_Keyword; //Field offset: 0x4

	public StyleKeyword keyword
	{
		 get { } //Length: 6
		 set { } //Length: 4
	}

	public float value
	{
		 get { } //Length: 15
		 set { } //Length: 12
	}

	public StyleFloat(float v) { }

	public StyleFloat(StyleKeyword keyword) { }

	internal StyleFloat(float v, StyleKeyword keyword) { }

	public bool Equals(StyleFloat other) { }

	public override bool Equals(object obj) { }

	public StyleKeyword get_keyword() { }

	public float get_value() { }

	public override int GetHashCode() { }

	public static bool op_Equality(StyleFloat lhs, StyleFloat rhs) { }

	public static StyleFloat op_Implicit(StyleKeyword keyword) { }

	public static StyleFloat op_Implicit(float v) { }

	public void set_keyword(StyleKeyword value) { }

	public void set_value(float value) { }

	public override string ToString() { }

}
