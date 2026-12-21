//Type is in global namespace

public class BMFont
{
	[HideInInspector]
	[SerializeField]
	private int mSize; //Field offset: 0x10
	[HideInInspector]
	[SerializeField]
	private int mBase; //Field offset: 0x14
	[HideInInspector]
	[SerializeField]
	private int mWidth; //Field offset: 0x18
	[HideInInspector]
	[SerializeField]
	private int mHeight; //Field offset: 0x1C
	[HideInInspector]
	[SerializeField]
	private string mSpriteName; //Field offset: 0x20
	[HideInInspector]
	[SerializeField]
	private List<BMGlyph> mSaved; //Field offset: 0x28
	private Dictionary<Int32, BMGlyph> mDict; //Field offset: 0x30

	public int baseOffset
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public int charSize
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public int glyphCount
	{
		 get { } //Length: 102
	}

	public List<BMGlyph> glyphs
	{
		 get { } //Length: 5
	}

	public bool isValid
	{
		 get { } //Length: 64
	}

	public string spriteName
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public int texHeight
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public int texWidth
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public BMFont() { }

	public int get_baseOffset() { }

	public int get_charSize() { }

	public int get_glyphCount() { }

	public List<BMGlyph> get_glyphs() { }

	public bool get_isValid() { }

	public string get_spriteName() { }

	public int get_texHeight() { }

	public int get_texWidth() { }

	public void set_baseOffset(int 丒丂丐丘丂三丅丐丕) { }

	public void set_charSize(int 丒丂丐丘丂三丅丐丕) { }

	public void set_spriteName(string 丒丂丐丘丂三丅丐丕) { }

	public void set_texHeight(int 丒丂丐丘丂三丅丐丕) { }

	public void set_texWidth(int 丒丂丐丘丂三丅丐丕) { }

	public void 丄丂丒丞丟丑丕不丌(int 七三丙丆丌丘丂东上, int 丙与三东丗丄丝丘丟, int 业丏万七三丄东丗专, int 丛一丆与丒丙三丙丘) { }

	public void 丌不丁丏丂丟不丌下() { }

	public BMGlyph 丙丟丟丅丄世东下丒(int 丄三东丂丘丅丅丄一, bool 七丄丌丐丄专万丂丌) { }

	public BMGlyph 丙丟丟丅丄世东下丒(int 丄三东丂丘丅丅丄一) { }

}
