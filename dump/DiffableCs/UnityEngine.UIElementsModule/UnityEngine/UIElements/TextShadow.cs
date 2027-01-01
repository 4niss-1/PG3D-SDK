namespace UnityEngine.UIElements;

public struct TextShadow : IEquatable<TextShadow>
{
	internal class PropertyBag
	{
		private class BlurRadiusProperty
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

			public BlurRadiusProperty() { }

			[CompilerGenerated]
			public override bool get_IsReadOnly() { }

			[CompilerGenerated]
			public override string get_Name() { }

			public override float GetValue(ref TextShadow container) { }

			public override void SetValue(ref TextShadow container, float value) { }

		}

		private class ColorProperty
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

			public ColorProperty() { }

			[CompilerGenerated]
			public override bool get_IsReadOnly() { }

			[CompilerGenerated]
			public override string get_Name() { }

			public override Color GetValue(ref TextShadow container) { }

			public override void SetValue(ref TextShadow container, Color value) { }

		}

		private class OffsetProperty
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

			public OffsetProperty() { }

			[CompilerGenerated]
			public override bool get_IsReadOnly() { }

			[CompilerGenerated]
			public override string get_Name() { }

			public override Vector2 GetValue(ref TextShadow container) { }

			public override void SetValue(ref TextShadow container, Vector2 value) { }

		}


		public PropertyBag() { }

	}

	public Vector2 offset; //Field offset: 0x0
	public float blurRadius; //Field offset: 0x8
	public Color color; //Field offset: 0xC

	public override bool Equals(object obj) { }

	public bool Equals(TextShadow other) { }

	public override int GetHashCode() { }

	internal static TextShadow LerpUnclamped(TextShadow a, TextShadow b, float t) { }

	public static bool op_Equality(TextShadow style1, TextShadow style2) { }

	public static bool op_Inequality(TextShadow style1, TextShadow style2) { }

	public override string ToString() { }

}
