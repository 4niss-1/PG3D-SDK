namespace UnityEngine.UIElements;

public struct Cursor : IEquatable<Cursor>
{
	internal class PropertyBag
	{
		private class DefaultCursorIdProperty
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

			public DefaultCursorIdProperty() { }

			[CompilerGenerated]
			public override bool get_IsReadOnly() { }

			[CompilerGenerated]
			public override string get_Name() { }

			public override int GetValue(ref Cursor container) { }

			public override void SetValue(ref Cursor container, int value) { }

		}

		private class HotspotProperty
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

			public HotspotProperty() { }

			[CompilerGenerated]
			public override bool get_IsReadOnly() { }

			[CompilerGenerated]
			public override string get_Name() { }

			public override Vector2 GetValue(ref Cursor container) { }

			public override void SetValue(ref Cursor container, Vector2 value) { }

		}

		private class TextureProperty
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

			public TextureProperty() { }

			[CompilerGenerated]
			public override bool get_IsReadOnly() { }

			[CompilerGenerated]
			public override string get_Name() { }

			public override Texture2D GetValue(ref Cursor container) { }

			public override void SetValue(ref Cursor container, Texture2D value) { }

		}


		public PropertyBag() { }

	}

	[SerializeField]
	private Texture2D m_Texture; //Field offset: 0x0
	[SerializeField]
	private Vector2 m_Hotspot; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <defaultCursorId>k__BackingField; //Field offset: 0x10

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal int defaultCursorId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Vector2 hotspot
	{
		 get { } //Length: 19
		 set { } //Length: 5
	}

	public Texture2D texture
	{
		 get { } //Length: 4
		 set { } //Length: 8
	}

	public override bool Equals(object obj) { }

	public bool Equals(Cursor other) { }

	[CompilerGenerated]
	[IsReadOnly]
	internal int get_defaultCursorId() { }

	public Vector2 get_hotspot() { }

	public Texture2D get_texture() { }

	public override int GetHashCode() { }

	public static bool op_Equality(Cursor style1, Cursor style2) { }

	[CompilerGenerated]
	internal void set_defaultCursorId(int value) { }

	public void set_hotspot(Vector2 value) { }

	public void set_texture(Texture2D value) { }

	public override string ToString() { }

}
