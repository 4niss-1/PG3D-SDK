//Type is in global namespace

[AddComponentMenu("NGUI/UI/NGUI Texture Alphamasked")]
[ExecuteInEditMode]
public class UITextureMasked : UIBasicSprite
{
	[HideInInspector]
	[SerializeField]
	private Rect mRect; //Field offset: 0x1C8
	[HideInInspector]
	[SerializeField]
	private Texture mTexture; //Field offset: 0x1D8
	[HideInInspector]
	[SerializeField]
	private Texture mTextureAlpha; //Field offset: 0x1E0
	[HideInInspector]
	[SerializeField]
	private Material mMat; //Field offset: 0x1E8
	[HideInInspector]
	[SerializeField]
	private Shader mShader; //Field offset: 0x1F0
	[HideInInspector]
	[SerializeField]
	private Vector4 mBorder; //Field offset: 0x1F8
	[HideInInspector]
	[SerializeField]
	private bool mFixedAspect; //Field offset: 0x208
	private int 万丘丕不且东丕丅丈; //Field offset: 0x20C
	public bool isOfferTexture; //Field offset: 0x210

	public bool 丁专一丅丅与丂丁三
	{
		 get { } //Length: 8
		 set { } //Length: 50
	}

	public virtual Vector4 丂丛上上丘丂专万丆
	{
		 get { } //Length: 896
	}

	public virtual Texture 丆丆丌与上丌丙丘丆
	{
		 get { } //Length: 196
		 set { } //Length: 356
	}

	public virtual Texture 万三丘上丘丙七丙丟
	{
		 get { } //Length: 196
		 set { } //Length: 376
	}

	public virtual Shader 下丛东丂上丑丟丝丅
	{
		 get { } //Length: 231
		 set { } //Length: 389
	}

	public virtual Material 丏与丆丁世一丅丂丌
	{
		 get { } //Length: 8
		 set { } //Length: 200
	}

	public virtual bool 丗三丙上丟万丝万丝
	{
		 get { } //Length: 297
	}

	public virtual Vector4 丝且丞七丆丐一丄丅
	{
		 get { } //Length: 14
		 set { } //Length: 144
	}

	public Rect 丟丏丌与丄丟丘丂世
	{
		 get { } //Length: 14
		 set { } //Length: 251
	}

	public UITextureMasked() { }

	public virtual Vector4 get_border() { }

	public virtual Vector4 get_drawingDimensions() { }

	public bool get_fixedAspect() { }

	public virtual Texture get_mainTexture() { }

	public virtual Material get_material() { }

	public virtual bool get_premultipliedAlpha() { }

	public virtual Shader get_shader() { }

	public virtual Texture get_textureAlpha() { }

	public Rect get_uvRect() { }

	public virtual void MakePixelPerfect() { }

	public virtual void OnFill(丆不丆丐丈世丕东丏<Vector3> 丈丝丒丑丈丙丒丅丝, 丆不丆丐丈世丕东丏<Vector2> 丅丝丌丐东业与丛专, 丆不丆丐丈世丕东丏<Color32> 丅丘三丑一七丑丌一) { }

	public virtual void set_border(Vector4 丒丂丐丘丂三丅丐丕) { }

	public void set_fixedAspect(bool 丒丂丐丘丂三丅丐丕) { }

	public virtual void set_mainTexture(Texture 丒丂丐丘丂三丅丐丕) { }

	public virtual void set_material(Material 丒丂丐丘丂三丅丐丕) { }

	public virtual void set_shader(Shader 丒丂丐丘丂三丅丐丕) { }

	public virtual void set_textureAlpha(Texture 丒丂丐丘丂三丅丐丕) { }

	public void set_uvRect(Rect 丒丂丐丘丂三丅丐丕) { }

	protected virtual void 上下丞东丆丒丒丄三() { }

	protected virtual void 东丗一丑丒丘丟丞丌() { }

}
