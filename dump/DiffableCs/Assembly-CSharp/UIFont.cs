//Type is in global namespace

[AddComponentMenu("NGUI/UI/NGUI Font")]
[ExecuteInEditMode]
public class UIFont : MonoBehaviour
{
	[HideInInspector]
	[SerializeField]
	private Material mMat; //Field offset: 0x20
	[HideInInspector]
	[SerializeField]
	private Rect mUVRect; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	private BMFont mFont; //Field offset: 0x38
	[HideInInspector]
	[SerializeField]
	private UIAtlas mAtlas; //Field offset: 0x40
	[HideInInspector]
	[SerializeField]
	private UIFont mReplacement; //Field offset: 0x48
	[HideInInspector]
	[SerializeField]
	private List<BMSymbol> mSymbols; //Field offset: 0x50
	[HideInInspector]
	[SerializeField]
	private Font mDynamicFont; //Field offset: 0x58
	[HideInInspector]
	[SerializeField]
	private int mDynamicFontSize; //Field offset: 0x60
	[HideInInspector]
	[SerializeField]
	private FontStyle mDynamicFontStyle; //Field offset: 0x64
	private UISpriteData 丛三丞丗与丆丒一一; //Field offset: 0x68
	private int 丟一万业丕丁与丕丝; //Field offset: 0x70
	private int 丙东丏下丙专业一丁; //Field offset: 0x74

	[Obsolete("Use UIFont.defaultSize instead")]
	public int 一业七丛东丑东丕世
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	public FontStyle 丁丏丟丈丕一且专丂
	{
		 get { } //Length: 128
		 set { } //Length: 143
	}

	public Texture2D 丁丘丛丘万东丝丙丏
	{
		 get { } //Length: 240
	}

	public bool 丄丁丛丐不丑丛一专
	{
		 get { } //Length: 127
	}

	public UISpriteData 丅且丘业且下上丘与
	{
		 get { } //Length: 587
	}

	public BMFont 万丏一丌丒不东丟丐
	{
		 get { } //Length: 129
		 set { } //Length: 141
	}

	public int 上万丝丆丈丌丁东上
	{
		 get { } //Length: 155
		 set { } //Length: 139
	}

	[Obsolete("Use UIFont.premultipliedAlphaShader instead")]
	public bool 丏上丂三丕世丅世三
	{
		 get { } //Length: 7
	}

	public int 丏东一丕业丑丙丄丈
	{
		 get { } //Length: 167
		 set { } //Length: 128
	}

	public UIAtlas 丐丗东且丅与下丐丝
	{
		 get { } //Length: 129
		 set { } //Length: 322
	}

	public Material 丗一丗世丟三丟丘业
	{
		 get { } //Length: 497
		 set { } //Length: 202
	}

	public List<BMSymbol> 丗丟三丒世丞万万与
	{
		 get { } //Length: 129
	}

	private Texture 且丞丁丅下万上且丄
	{
		 get { } //Length: 179
	}

	public UIFont 世丏下丗业丆丅丘丙
	{
		 get { } //Length: 5
		 set { } //Length: 443
	}

	public bool 丘东下丕丂丗丙丅专
	{
		 get { } //Length: 419
	}

	public bool 丙丁世丛业七专丒丈
	{
		 get { } //Length: 168
	}

	public bool 业丒丗七丄三丆丒且
	{
		 get { } //Length: 162
	}

	public bool 业丗丁丂丘丑丛丑丕
	{
		 get { } //Length: 406
	}

	public int 丛业不丝东与丒七专
	{
		 get { } //Length: 155
		 set { } //Length: 139
	}

	public Rect 东丏丛丒世丒不丄丒
	{
		 get { } //Length: 244
		 set { } //Length: 365
	}

	public string 丝下丌丒丄丏丄上丗
	{
		 get { } //Length: 138
		 set { } //Length: 189
	}

	public Font 丞上丂丂丆丑一丟丘
	{
		 get { } //Length: 129
		 set { } //Length: 254
	}

	public UIFont() { }

	public void AddSymbol(string 世丘万上丌丆丂一丁, string 丝下丌丒丄丏丄上丗) { }

	public static bool CheckIfRelated(UIFont 东丞丗下不丒丘丏不, UIFont 一万丏东丆丁七丂丑) { }

	public UIAtlas get_atlas() { }

	public BMFont get_bmFont() { }

	public int get_defaultSize() { }

	public Font get_dynamicFont() { }

	public FontStyle get_dynamicFontStyle() { }

	public bool get_hasSymbols() { }

	public bool get_isDynamic() { }

	public bool get_isValid() { }

	public Material get_material() { }

	public bool get_packedFontShader() { }

	public bool get_premultipliedAlpha() { }

	public bool get_premultipliedAlphaShader() { }

	public UIFont get_replacement() { }

	public int get_size() { }

	public UISpriteData get_sprite() { }

	public string get_spriteName() { }

	public List<BMSymbol> get_symbols() { }

	public int get_texHeight() { }

	public Texture2D get_texture() { }

	public int get_texWidth() { }

	public Rect get_uvRect() { }

	public void MarkAsChanged() { }

	public BMSymbol MatchSymbol(string 丄七丏丝万万丈三且, int 丄丛丙丐丁与丙专万, int 万丏不丂丒专万丛丘) { }

	public void RemoveSymbol(string 世丘万上丌丆丂一丁) { }

	public void RenameSymbol(string 且万丂丘丝丒丛东丁, string 不丗丈丑三专丁丏东) { }

	public void set_atlas(UIAtlas 丁丗世下七丒丑丏丒) { }

	public void set_bmFont(BMFont 丁丗世下七丒丑丏丒) { }

	public void set_defaultSize(int 丁丗世下七丒丑丏丒) { }

	public void set_dynamicFont(Font 丁丗世下七丒丑丏丒) { }

	public void set_dynamicFontStyle(FontStyle 丁丗世下七丒丑丏丒) { }

	public void set_material(Material 丁丗世下七丒丑丏丒) { }

	public void set_replacement(UIFont 丁丗世下七丒丑丏丒) { }

	public void set_size(int 丁丗世下七丒丑丏丒) { }

	public void set_spriteName(string 丁丗世下七丒丑丏丒) { }

	public void set_texHeight(int 丁丗世下七丒丑丏丒) { }

	public void set_texWidth(int 丁丗世下七丒丑丏丒) { }

	public void set_uvRect(Rect 丁丗世下七丒丑丏丒) { }

	public void UpdateUVRect() { }

	public bool UsesSprite(string 世丙丂丟丂丂丌七专) { }

	private void 一丞丑丅且丌专万业() { }

	private bool 三丟丕且丌丏丆丘丑(UIFont 丛专世上一丈下专丘) { }

	private BMSymbol 丐丁东不丐丏业丗丙(string 世丘万上丌丆丂一丁, bool 东丒下不丝丌丑丙丁) { }

	private Texture 专丄三丞丌下上七丐() { }

}
