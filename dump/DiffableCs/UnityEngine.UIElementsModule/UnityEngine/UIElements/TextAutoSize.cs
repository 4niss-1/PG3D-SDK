namespace UnityEngine.UIElements;

public struct TextAutoSize : IEquatable<TextAutoSize>
{
	internal class PropertyBag
	{
		private class MaxSizeProperty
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

			public MaxSizeProperty() { }

			[CompilerGenerated]
			public override bool get_IsReadOnly() { }

			[CompilerGenerated]
			public override string get_Name() { }

			public override Length GetValue(ref TextAutoSize container) { }

			public override void SetValue(ref TextAutoSize container, Length value) { }

		}

		private class MinSizeProperty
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

			public MinSizeProperty() { }

			[CompilerGenerated]
			public override bool get_IsReadOnly() { }

			[CompilerGenerated]
			public override string get_Name() { }

			public override Length GetValue(ref TextAutoSize container) { }

			public override void SetValue(ref TextAutoSize container, Length value) { }

		}

		private class ModeProperty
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

			public ModeProperty() { }

			[CompilerGenerated]
			public override bool get_IsReadOnly() { }

			[CompilerGenerated]
			public override string get_Name() { }

			public override TextAutoSizeMode GetValue(ref TextAutoSize container) { }

			public override void SetValue(ref TextAutoSize container, TextAutoSizeMode value) { }

		}


		public PropertyBag() { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private TextAutoSizeMode <mode>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Length <minSize>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Length <maxSize>k__BackingField; //Field offset: 0xC

	public Length maxSize
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Length minSize
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public TextAutoSizeMode mode
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
		[CompilerGenerated]
		 set { } //Length: 3
	}

	public bool Equals(TextAutoSize other) { }

	public override bool Equals(object obj) { }

	[CompilerGenerated]
	[IsReadOnly]
	public Length get_maxSize() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Length get_minSize() { }

	[CompilerGenerated]
	[IsReadOnly]
	public TextAutoSizeMode get_mode() { }

	public override int GetHashCode() { }

	public static TextAutoSize None() { }

	public static bool op_Equality(TextAutoSize left, TextAutoSize right) { }

	public static bool op_Inequality(TextAutoSize left, TextAutoSize right) { }

	[CompilerGenerated]
	public void set_maxSize(Length value) { }

	[CompilerGenerated]
	public void set_minSize(Length value) { }

	[CompilerGenerated]
	public void set_mode(TextAutoSizeMode value) { }

}
