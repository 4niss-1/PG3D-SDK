namespace UnityEngine.UIElements;

public struct BackgroundSize : IEquatable<BackgroundSize>
{
	internal class PropertyBag
	{
		private class SizeTypeProperty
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

			public SizeTypeProperty() { }

			[CompilerGenerated]
			public override bool get_IsReadOnly() { }

			[CompilerGenerated]
			public override string get_Name() { }

			public override BackgroundSizeType GetValue(ref BackgroundSize container) { }

			public override void SetValue(ref BackgroundSize container, BackgroundSizeType value) { }

		}

		private class XProperty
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

			public XProperty() { }

			[CompilerGenerated]
			public override bool get_IsReadOnly() { }

			[CompilerGenerated]
			public override string get_Name() { }

			public override Length GetValue(ref BackgroundSize container) { }

			public override void SetValue(ref BackgroundSize container, Length value) { }

		}

		private class YProperty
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

			public YProperty() { }

			[CompilerGenerated]
			public override bool get_IsReadOnly() { }

			[CompilerGenerated]
			public override string get_Name() { }

			public override Length GetValue(ref BackgroundSize container) { }

			public override void SetValue(ref BackgroundSize container, Length value) { }

		}


		public PropertyBag() { }

	}

	[SerializeField]
	private BackgroundSizeType m_SizeType; //Field offset: 0x0
	[SerializeField]
	private Length m_X; //Field offset: 0x4
	[SerializeField]
	private Length m_Y; //Field offset: 0xC

	public BackgroundSizeType sizeType
	{
		 get { } //Length: 5
		 set { } //Length: 85
	}

	public Length x
	{
		 get { } //Length: 7
		 set { } //Length: 11
	}

	public Length y
	{
		 get { } //Length: 7
		 set { } //Length: 11
	}

	public BackgroundSize(Length sizeX, Length sizeY) { }

	public BackgroundSize(BackgroundSizeType sizeType) { }

	public override bool Equals(object obj) { }

	public bool Equals(BackgroundSize other) { }

	public BackgroundSizeType get_sizeType() { }

	public Length get_x() { }

	public Length get_y() { }

	public override int GetHashCode() { }

	internal static BackgroundSize Initial() { }

	public static bool op_Equality(BackgroundSize style1, BackgroundSize style2) { }

	public static bool op_Inequality(BackgroundSize style1, BackgroundSize style2) { }

	public void set_sizeType(BackgroundSizeType value) { }

	public void set_x(Length value) { }

	public void set_y(Length value) { }

	public override string ToString() { }

}
