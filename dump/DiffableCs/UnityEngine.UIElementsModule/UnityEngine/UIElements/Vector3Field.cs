namespace UnityEngine.UIElements;

[MovedFrom(True, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
public class Vector3Field
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Vector3, float> <>9__0_0; //Field offset: 0x8
		public static WriteDelegate<Vector3, FloatField, float> <>9__0_1; //Field offset: 0x10
		public static Func<Vector3, float> <>9__0_2; //Field offset: 0x18
		public static WriteDelegate<Vector3, FloatField, float> <>9__0_3; //Field offset: 0x20
		public static Func<Vector3, float> <>9__0_4; //Field offset: 0x28
		public static WriteDelegate<Vector3, FloatField, float> <>9__0_5; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal float <DescribeFields>b__0_0(Vector3 r) { }

		internal void <DescribeFields>b__0_1(ref Vector3 r, float v) { }

		internal float <DescribeFields>b__0_2(Vector3 r) { }

		internal void <DescribeFields>b__0_3(ref Vector3 r, float v) { }

		internal float <DescribeFields>b__0_4(Vector3 r) { }

		internal void <DescribeFields>b__0_5(ref Vector3 r, float v) { }

	}

	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	public class UxmlFactory
	{

		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	public class UxmlTraits
	{
		private UxmlFloatAttributeDescription m_XValue; //Field offset: 0x98
		private UxmlFloatAttributeDescription m_YValue; //Field offset: 0xA0
		private UxmlFloatAttributeDescription m_ZValue; //Field offset: 0xA8

		public UxmlTraits() { }

		public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	public static readonly string ussClassName; //Field offset: 0x0
	public static readonly string labelUssClassName; //Field offset: 0x8
	public static readonly string inputUssClassName; //Field offset: 0x10

	private static Vector3Field() { }

	public Vector3Field() { }

	public Vector3Field(string label) { }

	internal override FieldDescription<Vector3, FloatField, float>[] DescribeFields() { }

}
