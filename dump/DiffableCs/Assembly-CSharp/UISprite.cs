//Type is in global namespace

[AddComponentMenu("NGUI/UI/NGUI Sprite")]
[ExecuteInEditMode]
public class UISprite : UIBasicSprite
{
	[HideInInspector]
	[SerializeField]
	private UIAtlas mAtlas; //Field offset: 0x1C8
	[HideInInspector]
	[SerializeField]
	private string mSpriteName; //Field offset: 0x1D0
	[HideInInspector]
	[SerializeField]
	private bool mFillCenter; //Field offset: 0x1D8
	protected UISpriteData 丗丗丄丈丝丄与专且; //Field offset: 0x1E0
	private bool 不丒丘丁万丘丄丘业; //Field offset: 0x1E8

	public virtual Vector4 丂丛上上丘丂专万丆
	{
		 get { } //Length: 1245
	}

	public virtual int 七七丂丅丙且上下业
	{
		 get { } //Length: 287
	}

	public virtual float 丆丟丏丑丅丈丏丏丑
	{
		 get { } //Length: 139
	}

	public UIAtlas 丏丌丆丈专丑世专与
	{
		 get { } //Length: 8
		 set { } //Length: 685
	}

	public virtual Material 丏与丆丁世一丅丂丌
	{
		 get { } //Length: 133
	}

	public virtual int 丑业丞不一世丅丅丐
	{
		 get { } //Length: 291
	}

	public virtual bool 丗三丙上丟万丝万丝
	{
		 get { } //Length: 131
	}

	public string 且七七丏丐丘丂与丕
	{
		 get { } //Length: 8
		 set { } //Length: 183
	}

	public bool 业丝丝丟丏丄三丒丞
	{
		 get { } //Length: 22
	}

	[Obsolete("Use 'centerType' instead")]
	public bool 丛丘丈东丒丂丁丆丙
	{
		 get { } //Length: 11
		 set { } //Length: 52
	}

	public virtual Vector4 丝且丞七丆丐一丄丅
	{
		 get { } //Length: 132
	}

	public UISprite() { }

	public UIAtlas get_atlas() { }

	public virtual Vector4 get_border() { }

	public virtual Vector4 get_drawingDimensions() { }

	public bool get_fillCenter() { }

	public bool get_isValid() { }

	public virtual Material get_material() { }

	public virtual int get_minHeight() { }

	public virtual int get_minWidth() { }

	public virtual float get_pixelSize() { }

	public virtual bool get_premultipliedAlpha() { }

	public string get_spriteName() { }

	public UISpriteData GetAtlasSprite() { }

	public virtual void MakePixelPerfect() { }

	public virtual void OnFill(丆不丆丐丈世丕东丏<Vector3> 丈丝丒丑丈丙丒丅丝, 丆不丆丐丈世丕东丏<Vector2> 丅丝丌丐东业与丛专, 丆不丆丐丈世丕东丏<Color32> 丅丘三丑一七丑丌一) { }

	public void set_atlas(UIAtlas 丒丂丐丘丂三丅丐丕) { }

	public void set_fillCenter(bool 丒丂丐丘丂三丅丐丕) { }

	public void set_spriteName(string 丒丂丐丘丂三丅丐丕) { }

	protected virtual void 上下丞东丆丒丒丄三() { }

	protected void 与丛丆且丁万丈丐丂(UISpriteData 丙丟丂万丌三丐不丘) { }

	protected virtual void 东丙专丕业丆丟丑万() { }

}
