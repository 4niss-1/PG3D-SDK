//Type is in global namespace

[CreateAssetMenu(fileName = "GuiSettings", menuName = "Rilisoft/SO/Gui Settings")]
public class GuiSettings : ScriptableObject
{
	public ColorPalette colorPalette; //Field offset: 0x18
	private Dictionary<string, Color> _colorDict; //Field offset: 0x20
	public ResoucePalette spritePalette; //Field offset: 0x28
	private Dictionary<string, string> _spriteDict; //Field offset: 0x30
	public ResoucePalette texturePalette; //Field offset: 0x38
	private Dictionary<string, string> _textureDict; //Field offset: 0x40
	public ResoucePalette shaderPalette; //Field offset: 0x48
	private Dictionary<string, string> _shaderDict; //Field offset: 0x50
	public ResoucePalette materialPalette; //Field offset: 0x58
	private Dictionary<string, string> _materialDict; //Field offset: 0x60
	public ResoucePalette prefabPalette; //Field offset: 0x68
	private Dictionary<string, string> _prefabDict; //Field offset: 0x70
	public ResoucePalette localizationKeyPalette; //Field offset: 0x78
	private Dictionary<string, string> _localizationKeyDict; //Field offset: 0x80
	public VectorPalette positionPalette; //Field offset: 0x88
	private Dictionary<string, Vector3> _positionDict; //Field offset: 0x90
	public VectorPalette scalePalette; //Field offset: 0x98
	private Dictionary<string, Vector3> _scaleDict; //Field offset: 0xA0

	internal Dictionary<string, Color> colorDict
	{
		 get { } //Length: 111
	}

	internal Dictionary<string, string> localizationKeyDict
	{
		 get { } //Length: 126
	}

	internal Dictionary<string, string> materialDict
	{
		 get { } //Length: 111
	}

	internal Dictionary<string, Vector3> positionDict
	{
		 get { } //Length: 129
	}

	internal Dictionary<string, string> prefabDict
	{
		 get { } //Length: 111
	}

	internal Dictionary<string, Vector3> scaleDict
	{
		 get { } //Length: 129
	}

	internal Dictionary<string, string> shaderDict
	{
		 get { } //Length: 111
	}

	internal Dictionary<string, string> spriteDict
	{
		 get { } //Length: 111
	}

	internal Dictionary<string, string> textureDict
	{
		 get { } //Length: 111
	}

	public GuiSettings() { }

	internal Dictionary<string, Color> get_colorDict() { }

	internal Dictionary<string, string> get_localizationKeyDict() { }

	internal Dictionary<string, string> get_materialDict() { }

	internal Dictionary<string, Vector3> get_positionDict() { }

	internal Dictionary<string, string> get_prefabDict() { }

	internal Dictionary<string, Vector3> get_scaleDict() { }

	internal Dictionary<string, string> get_shaderDict() { }

	internal Dictionary<string, string> get_spriteDict() { }

	internal Dictionary<string, string> get_textureDict() { }

	internal void 丁丏丑不丆且与丌丌(string 丐丆不丞丕东丂不一, string 专且与专不丘丐上下) { }

	internal string 丅不万丂丆且丅丑丝(string 丐丆不丞丕东丂不一) { }

	internal void 丈上丝专丞丄丑不丙(string 丐丆不丞丕东丂不一, Vector3 丘丘丒下且七下丄丁) { }

	internal string 丈专丒专专专丒丗上(string 丐丆不丞丕东丂不一) { }

	internal void 上丏丁丞丅丅丐一丒(string 丐丆不丞丕东丂不一, string 业一丐丒丕世丗世一) { }

	internal void 下世丞下且上丟上下(string 丐丆不丞丕东丂不一, Color 一丁专丄丑专丄七丐) { }

	internal void 丌丙丑东丂丞丐丒丝(string 丐丆不丞丕东丂不一, string 丛丌东丟丟丙丌丕七) { }

	internal string 与与丒业丗且与丝一(string 丐丆不丞丕东丂不一) { }

	internal void 丐丁丐万丛丌丆丘上(string 丐丆不丞丕东丂不一, string 丝下丌丒丄丏丄上丗) { }

	internal string 丐丅丕丙下丛不丁丟(string 丐丆不丞丕东丂不一) { }

	internal Vector3 丑丅丂丐下丌丛丐下(string 丐丆不丞丕东丂不一) { }

	internal Color 丒丗下万丌不上上丘(string 丐丆不丞丕东丂不一) { }

	internal Vector3 丒业三丕丏丈且丑七(string 丐丆不丞丕东丂不一) { }

	internal void 丕东丅丈丄与丘丙专(string 丐丆不丞丕东丂不一, Vector3 一丑丛丒丁丗丛丝丏) { }

	internal string 世丒且专丈丕丏丂丅(string 丐丆不丞丕东丂不一) { }

	internal void 丘上丏且三丏丗丘丛(string 丐丆不丞丕东丂不一, string 丂专世丗上丗丌丝丗) { }

	internal string 业丝与专不专七七丏(string 丐丆不丞丕东丂不一) { }

	internal void 东丂丗丌丑丑丘丒丄(string 丐丆不丞丕东丂不一, string 一丆下三万丒世世且) { }

}
