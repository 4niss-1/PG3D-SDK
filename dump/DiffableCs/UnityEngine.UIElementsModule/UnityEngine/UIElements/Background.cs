namespace UnityEngine.UIElements;

public struct Background : IEquatable<Background>
{
	internal class PropertyBag
	{
		private class RenderTextureProperty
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

			public RenderTextureProperty() { }

			[CompilerGenerated]
			public override bool get_IsReadOnly() { }

			[CompilerGenerated]
			public override string get_Name() { }

			public override RenderTexture GetValue(ref Background container) { }

			public override void SetValue(ref Background container, RenderTexture value) { }

		}

		private class SpriteProperty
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

			public SpriteProperty() { }

			[CompilerGenerated]
			public override bool get_IsReadOnly() { }

			[CompilerGenerated]
			public override string get_Name() { }

			public override Sprite GetValue(ref Background container) { }

			public override void SetValue(ref Background container, Sprite value) { }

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

			public override Texture2D GetValue(ref Background container) { }

			public override void SetValue(ref Background container, Texture2D value) { }

		}

		private class VectorImageProperty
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

			public VectorImageProperty() { }

			[CompilerGenerated]
			public override bool get_IsReadOnly() { }

			[CompilerGenerated]
			public override string get_Name() { }

			public override VectorImage GetValue(ref Background container) { }

			public override void SetValue(ref Background container, VectorImage value) { }

		}


		public PropertyBag() { }

	}

	[SerializeField]
	private Texture2D m_Texture; //Field offset: 0x0
	[SerializeField]
	private Sprite m_Sprite; //Field offset: 0x8
	[SerializeField]
	private RenderTexture m_RenderTexture; //Field offset: 0x10
	[SerializeField]
	private VectorImage m_VectorImage; //Field offset: 0x18

	public RenderTexture renderTexture
	{
		 get { } //Length: 7
		 set { } //Length: 169
	}

	public Sprite sprite
	{
		 get { } //Length: 7
		 set { } //Length: 169
	}

	public Texture2D texture
	{
		 get { } //Length: 6
		 set { } //Length: 168
	}

	public VectorImage vectorImage
	{
		 get { } //Length: 7
		 set { } //Length: 169
	}

	public override bool Equals(object obj) { }

	public bool Equals(Background other) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIToolkitAuthoringModule"})]
	internal static Background FromObject(object obj) { }

	public static Background FromRenderTexture(RenderTexture rt) { }

	public static Background FromSprite(Sprite s) { }

	public static Background FromTexture2D(Texture2D t) { }

	public static Background FromVectorImage(VectorImage vi) { }

	public RenderTexture get_renderTexture() { }

	public Sprite get_sprite() { }

	public Texture2D get_texture() { }

	public VectorImage get_vectorImage() { }

	public override int GetHashCode() { }

	public bool IsEmpty() { }

	public static bool op_Equality(Background lhs, Background rhs) { }

	public static Background op_Implicit(Texture2D v) { }

	public static bool op_Inequality(Background lhs, Background rhs) { }

	public void set_renderTexture(RenderTexture value) { }

	public void set_sprite(Sprite value) { }

	public void set_texture(Texture2D value) { }

	public void set_vectorImage(VectorImage value) { }

	public override string ToString() { }

}
