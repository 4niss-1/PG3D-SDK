namespace UnityEngine.UIElements;

public struct Rotate : IEquatable<Rotate>
{
	internal class PropertyBag
	{
		private class AngleProperty
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			public override bool IsReadOnly
			{
				[CompilerGenerated]
				 get { } //Length: 5
			}

			public override string Name
			{
				[CompilerGenerated]
				 get { } //Length: 5
			}

			public AngleProperty() { }

			[CompilerGenerated]
			public override bool get_IsReadOnly() { }

			[CompilerGenerated]
			public override string get_Name() { }

			public override Angle GetValue(ref Rotate container) { }

			public override void SetValue(ref Rotate container, Angle value) { }

		}

		private class AxisProperty
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			private readonly string <Name>k__BackingField; //Field offset: 0x18
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
			private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x20

			public override bool IsReadOnly
			{
				[CompilerGenerated]
				 get { } //Length: 5
			}

			public override string Name
			{
				[CompilerGenerated]
				 get { } //Length: 5
			}

			public AxisProperty() { }

			[CompilerGenerated]
			public override bool get_IsReadOnly() { }

			[CompilerGenerated]
			public override string get_Name() { }

			public override Vector3 GetValue(ref Rotate container) { }

			public override void SetValue(ref Rotate container, Vector3 value) { }

		}


		public PropertyBag() { }

	}

	[SerializeField]
	private Angle m_Angle; //Field offset: 0x0
	[SerializeField]
	private Vector3 m_Axis; //Field offset: 0x8
	[SerializeField]
	private bool m_IsNone; //Field offset: 0x14

	public Angle angle
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal Vector3 axis
	{
		 get { } //Length: 19
		 set { } //Length: 16
	}

	public Rotate(Angle angle, Vector3 axis) { }

	public Rotate(Angle angle) { }

	public Rotate(Quaternion quaternion) { }

	public bool Equals(Rotate other) { }

	public override bool Equals(object obj) { }

	public Angle get_angle() { }

	internal Vector3 get_axis() { }

	public override int GetHashCode() { }

	internal static Rotate Initial() { }

	public static Rotate None() { }

	public static bool op_Equality(Rotate lhs, Rotate rhs) { }

	public static bool op_Inequality(Rotate lhs, Rotate rhs) { }

	public void set_angle(Angle value) { }

	internal void set_axis(Vector3 value) { }

	internal Quaternion ToQuaternion() { }

	public override string ToString() { }

}
