namespace UnityEngine.UIElements;

public struct BackgroundRepeat : IEquatable<BackgroundRepeat>
{
	internal class PropertyBag
	{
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

			public override Repeat GetValue(ref BackgroundRepeat container) { }

			public override void SetValue(ref BackgroundRepeat container, Repeat value) { }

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

			public override Repeat GetValue(ref BackgroundRepeat container) { }

			public override void SetValue(ref BackgroundRepeat container, Repeat value) { }

		}


		public PropertyBag() { }

	}

	public Repeat x; //Field offset: 0x0
	public Repeat y; //Field offset: 0x4

	public BackgroundRepeat(Repeat repeatX, Repeat repeatY) { }

	public override bool Equals(object obj) { }

	public bool Equals(BackgroundRepeat other) { }

	public override int GetHashCode() { }

	internal static BackgroundRepeat Initial() { }

	public static bool op_Equality(BackgroundRepeat style1, BackgroundRepeat style2) { }

	public static bool op_Inequality(BackgroundRepeat style1, BackgroundRepeat style2) { }

	public override string ToString() { }

}
