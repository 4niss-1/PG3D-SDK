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
	private Dictionary<int, BMGlyph> mDict; //Field offset: 0x30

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

	public void set_baseOffset(int 丁丗世下七丒丑丏丒) { }

	public void set_charSize(int 丁丗世下七丒丑丏丒) { }

	public void set_spriteName(string 丁丗世下七丒丑丏丒) { }

	public void set_texHeight(int 丁丗世下七丒丑丏丒) { }

	public void set_texWidth(int 丁丗世下七丒丑丏丒) { }

	public void 一丞丑丅且丌专万业(int 上上丟七一三一一三, int 丞上丈丄丛丘丕不丏, int 丂万世不丙三东丄与, int 丒丝丕下丂七丏三一) { }

	public void 丆业丆丛且丄东丛丑() { }

	public BMGlyph 三丝丞丌七丆丏丗与(int 丒丐丑万丝丗七丕丑, bool 东丒下不丝丌丑丙丁) { }

	public BMGlyph 三丝丞丌七丆丏丗与(int 丒丐丑万丝丗七丕丑) { }

}
