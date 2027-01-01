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
	protected UISpriteData 丛三丞丗与丆丒一一; //Field offset: 0x1E0
	private bool 万三丙不丕上丗与丈; //Field offset: 0x1E8

	public bool 丄丁丛丐不丑丛一专
	{
		 get { } //Length: 22
	}

	public override float 丄丟丂丅丙万三丛东
	{
		 get { } //Length: 139
	}

	public override bool 丏上丂三丕世丅世三
	{
		 get { } //Length: 131
	}

	public override int 丐丌与丄与丞丟东丕
	{
		 get { } //Length: 287
	}

	public UIAtlas 丐丗东且丅与下丐丝
	{
		 get { } //Length: 8
		 set { } //Length: 685
	}

	public override Vector4 丐东下丄丏丑丞丌专
	{
		 get { } //Length: 1245
	}

	[Obsolete("Use 'centerType' instead")]
	public bool 丒丑丑丗东且丏丑丞
	{
		 get { } //Length: 11
		 set { } //Length: 52
	}

	public override Material 丗一丗世丟三丟丘业
	{
		 get { } //Length: 133
	}

	public override Vector4 丗且不丆丐丁世丁丐
	{
		 get { } //Length: 132
	}

	public override int 丝丂下且丅丆丁丛且
	{
		 get { } //Length: 291
	}

	public string 丝下丌丒丄丏丄上丗
	{
		 get { } //Length: 8
		 set { } //Length: 183
	}

	public UISprite() { }

	public UIAtlas get_atlas() { }

	public override Vector4 get_border() { }

	public override Vector4 get_drawingDimensions() { }

	public bool get_fillCenter() { }

	public bool get_isValid() { }

	public override Material get_material() { }

	public override int get_minHeight() { }

	public override int get_minWidth() { }

	public override float get_pixelSize() { }

	public override bool get_premultipliedAlpha() { }

	public string get_spriteName() { }

	public UISpriteData GetAtlasSprite() { }

	public override void MakePixelPerfect() { }

	public override void OnFill(与丂一丂丄且下丂一<Vector3> 丝一丞下一丈丛丁丈, 与丂一丂丄且下丂一<Vector2> 丛丘丅丙丑万不东丙, 与丂一丂丄且下丂一<Color32> 丘丌与丗丐丝上丞东) { }

	public void set_atlas(UIAtlas 丁丗世下七丒丑丏丒) { }

	public void set_fillCenter(bool 丁丗世下七丒丑丏丒) { }

	public void set_spriteName(string 丁丗世下七丒丑丏丒) { }

	protected override void 一丈丘一丛丆且下丄() { }

	protected override void 上丐丁与丗七与与且() { }

	protected void 丟丙与三专丕丌专丂(UISpriteData 世万丕专丅丄专丐不) { }

}
