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
	private UISpriteData 丗丗丄丈丝丄与专且; //Field offset: 0x68
	private int 万丘丕不且东丕丅丈; //Field offset: 0x70
	private int 三丂丗丐且丏下丅丒; //Field offset: 0x74

	public bool 一丁丂丅丏丙丐丝世
	{
		 get { } //Length: 406
	}

	public int 一丅一下且丕丑万一
	{
		 get { } //Length: 155
		 set { } //Length: 139
	}

	public List<BMSymbol> 丆丝下丙东万且丑丐
	{
		 get { } //Length: 129
	}

	public Texture2D 三不世丛丟丄丘专丙
	{
		 get { } //Length: 240
	}

	private Texture 三丕丁丞上丐丏不丈
	{
		private get { } //Length: 179
	}

	[Obsolete("Use UIFont.defaultSize instead")]
	public int 上丟下丈丑丛丂下丁
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	public BMFont 不业且七丘丙丅且一
	{
		 get { } //Length: 129
		 set { } //Length: 141
	}

	public bool 与丈丗丈不丏万丗丞
	{
		 get { } //Length: 168
	}

	public int 与丑丝丙万专丁不丗
	{
		 get { } //Length: 155
		 set { } //Length: 139
	}

	public UIAtlas 丏丌丆丈专丑世专与
	{
		 get { } //Length: 129
		 set { } //Length: 322
	}

	public Material 丏与丆丁世一丅丂丌
	{
		 get { } //Length: 497
		 set { } //Length: 202
	}

	public UIFont 专丗丒三丟丏丐三七
	{
		 get { } //Length: 5
		 set { } //Length: 443
	}

	[Obsolete("Use UIFont.premultipliedAlphaShader instead")]
	public bool 丗三丙上丟万丝万丝
	{
		 get { } //Length: 7
	}

	public string 且七七丏丐丘丂与丕
	{
		 get { } //Length: 138
		 set { } //Length: 189
	}

	public bool 且世上下丄丛丝丑一
	{
		 get { } //Length: 162
	}

	public FontStyle 丕丂丈丟丏丕丑世丌
	{
		 get { } //Length: 128
		 set { } //Length: 143
	}

	public Font 丕下业丈下丂世东丘
	{
		 get { } //Length: 129
		 set { } //Length: 254
	}

	public UISpriteData 丕丞丁东丝丂丌下丆
	{
		 get { } //Length: 587
	}

	public bool 业丝丝丟丏丄三丒丞
	{
		 get { } //Length: 127
	}

	public int 丝东丗且丄丐丝一丕
	{
		 get { } //Length: 167
		 set { } //Length: 128
	}

	public bool 丟丈业七下丈与丒丈
	{
		 get { } //Length: 419
	}

	public Rect 丟丏丌与丄丟丘丂世
	{
		 get { } //Length: 244
		 set { } //Length: 365
	}

	public UIFont() { }

	public void AddSymbol(string 丙丂与业丗上丄丗专, string 且七七丏丐丘丂与丕) { }

	public static bool CheckIfRelated(UIFont 丒丄丈丌丘七丐丈丙, UIFont 丈不丝下丈与业丏丒) { }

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

	public BMSymbol MatchSymbol(string 丁业丞万丌丄丘丕上, int 丅丑丌专丙专丞下丈, int 东丁下三丝丗丗万丕) { }

	public void RemoveSymbol(string 丙丂与业丗上丄丗专) { }

	public void RenameSymbol(string 丙丂东丈丑丒七万七, string 丅丂业丕业丟丞东三) { }

	public void set_atlas(UIAtlas 丒丂丐丘丂三丅丐丕) { }

	public void set_bmFont(BMFont 丒丂丐丘丂三丅丐丕) { }

	public void set_defaultSize(int 丒丂丐丘丂三丅丐丕) { }

	public void set_dynamicFont(Font 丒丂丐丘丂三丅丐丕) { }

	public void set_dynamicFontStyle(FontStyle 丒丂丐丘丂三丅丐丕) { }

	public void set_material(Material 丒丂丐丘丂三丅丐丕) { }

	public void set_replacement(UIFont 丒丂丐丘丂三丅丐丕) { }

	public void set_size(int 丒丂丐丘丂三丅丐丕) { }

	public void set_spriteName(string 丒丂丐丘丂三丅丐丕) { }

	public void set_texHeight(int 丒丂丐丘丂三丅丐丕) { }

	public void set_texWidth(int 丒丂丐丘丂三丅丐丕) { }

	public void set_uvRect(Rect 丒丂丐丘丂三丅丐丕) { }

	public void UpdateUVRect() { }

	public bool UsesSprite(string 丛万下三丐且专丂丆) { }

	private BMSymbol 丂丒业丄世专下丛丞(string 丙丂与业丗上丄丗专, bool 七丄丌丐丄专万丂丌) { }

	private bool 丂丛不专丄世三世不(UIFont 且丈丄丆三丕丌且丁) { }

	private void 丄丂丒丞丟丑丕不丌() { }

	private Texture 万丙不丑丑丕丏与丈() { }

}
