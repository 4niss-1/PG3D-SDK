namespace UnityEngine.UIElements;

internal class StyleValuePropertyBag`2
{
	private class KeywordProperty
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private readonly string <Name>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x0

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

		public KeywordProperty() { }

		[CompilerGenerated]
		public override bool get_IsReadOnly() { }

		[CompilerGenerated]
		public override string get_Name() { }

		public override StyleKeyword GetValue(ref TContainer container) { }

		public override void SetValue(ref TContainer container, StyleKeyword value) { }

	}

	private class ValueProperty
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private readonly string <Name>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x0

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

		public override TValue GetValue(ref TContainer container) { }

		public override void SetValue(ref TContainer container, TValue value) { }

	}


	public StyleValuePropertyBag`2() { }

}
