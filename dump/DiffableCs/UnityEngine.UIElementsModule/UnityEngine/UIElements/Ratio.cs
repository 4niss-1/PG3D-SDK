namespace UnityEngine.UIElements;

[IsReadOnly]
public struct Ratio : IEquatable<Ratio>
{
	internal class PropertyBag
	{
		private class AutoProperty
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

			public AutoProperty() { }

			[CompilerGenerated]
			public override bool get_IsReadOnly() { }

			[CompilerGenerated]
			public override string get_Name() { }

			public override bool GetValue(ref Ratio container) { }

			public override void SetValue(ref Ratio container, bool value) { }

		}

		private class ValueProperty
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

			public ValueProperty() { }

			[CompilerGenerated]
			public override bool get_IsReadOnly() { }

			[CompilerGenerated]
			public override string get_Name() { }

			public override float GetValue(ref Ratio container) { }

			public override void SetValue(ref Ratio container, float value) { }

		}


		public PropertyBag() { }

	}

	private readonly float m_Value; //Field offset: 0x0

	public float value
	{
		 get { } //Length: 5
	}

	public Ratio(float value) { }

	public bool Equals(Ratio other) { }

	public override bool Equals(object obj) { }

	public float get_value() { }

	public override int GetHashCode() { }

	public bool IsAuto() { }

	public static bool op_Equality(Ratio lhs, Ratio rhs) { }

	public static Ratio op_Implicit(float value) { }

	public static float op_Implicit(Ratio value) { }

	public static bool op_Inequality(Ratio lhs, Ratio rhs) { }

	public override string ToString() { }

}
