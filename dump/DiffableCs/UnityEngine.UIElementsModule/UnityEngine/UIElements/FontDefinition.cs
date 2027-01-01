namespace UnityEngine.UIElements;

public struct FontDefinition : IEquatable<FontDefinition>
{
	internal class PropertyBag
	{
		private class FontAssetProperty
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

			public FontAssetProperty() { }

			[CompilerGenerated]
			public override bool get_IsReadOnly() { }

			[CompilerGenerated]
			public override string get_Name() { }

			public override FontAsset GetValue(ref FontDefinition container) { }

			public override void SetValue(ref FontDefinition container, FontAsset value) { }

		}

		private class FontProperty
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

			public FontProperty() { }

			[CompilerGenerated]
			public override bool get_IsReadOnly() { }

			[CompilerGenerated]
			public override string get_Name() { }

			public override Font GetValue(ref FontDefinition container) { }

			public override void SetValue(ref FontDefinition container, Font value) { }

		}


		public PropertyBag() { }

	}

	[SerializeField]
	private Font m_Font; //Field offset: 0x0
	[SerializeField]
	private FontAsset m_FontAsset; //Field offset: 0x8

	public Font font
	{
		 get { } //Length: 6
		 set { } //Length: 230
	}

	public FontAsset fontAsset
	{
		 get { } //Length: 7
		 set { } //Length: 231
	}

	public bool Equals(FontDefinition other) { }

	public override bool Equals(object obj) { }

	public static FontDefinition FromFont(Font f) { }

	internal static FontDefinition FromObject(object obj) { }

	public static FontDefinition FromSDFFont(FontAsset f) { }

	public Font get_font() { }

	public FontAsset get_fontAsset() { }

	public override int GetHashCode() { }

	internal bool IsEmpty() { }

	public static bool op_Equality(FontDefinition left, FontDefinition right) { }

	public static bool op_Inequality(FontDefinition left, FontDefinition right) { }

	public void set_font(Font value) { }

	public void set_fontAsset(FontAsset value) { }

	public override string ToString() { }

}
