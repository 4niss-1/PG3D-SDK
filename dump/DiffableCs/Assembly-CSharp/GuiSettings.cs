//Type is in global namespace

[CreateAssetMenu(fileName = "GuiSettings", menuName = "Rilisoft/SO/Gui Settings")]
public class GuiSettings : ScriptableObject
{
	public ColorPalette colorPalette; //Field offset: 0x18
	private Dictionary<String, Color> _colorDict; //Field offset: 0x20
	public ResoucePalette spritePalette; //Field offset: 0x28
	private Dictionary<String, String> _spriteDict; //Field offset: 0x30
	public ResoucePalette texturePalette; //Field offset: 0x38
	private Dictionary<String, String> _textureDict; //Field offset: 0x40
	public ResoucePalette shaderPalette; //Field offset: 0x48
	private Dictionary<String, String> _shaderDict; //Field offset: 0x50
	public ResoucePalette materialPalette; //Field offset: 0x58
	private Dictionary<String, String> _materialDict; //Field offset: 0x60
	public ResoucePalette prefabPalette; //Field offset: 0x68
	private Dictionary<String, String> _prefabDict; //Field offset: 0x70
	public ResoucePalette localizationKeyPalette; //Field offset: 0x78
	private Dictionary<String, String> _localizationKeyDict; //Field offset: 0x80
	public VectorPalette positionPalette; //Field offset: 0x88
	private Dictionary<String, Vector3> _positionDict; //Field offset: 0x90
	public VectorPalette scalePalette; //Field offset: 0x98
	private Dictionary<String, Vector3> _scaleDict; //Field offset: 0xA0

	internal Dictionary<String, Color> colorDict
	{
		internal get { } //Length: 111
	}

	internal Dictionary<String, String> localizationKeyDict
	{
		internal get { } //Length: 126
	}

	internal Dictionary<String, String> materialDict
	{
		internal get { } //Length: 111
	}

	internal Dictionary<String, Vector3> positionDict
	{
		internal get { } //Length: 129
	}

	internal Dictionary<String, String> prefabDict
	{
		internal get { } //Length: 111
	}

	internal Dictionary<String, Vector3> scaleDict
	{
		internal get { } //Length: 129
	}

	internal Dictionary<String, String> shaderDict
	{
		internal get { } //Length: 111
	}

	internal Dictionary<String, String> spriteDict
	{
		internal get { } //Length: 111
	}

	internal Dictionary<String, String> textureDict
	{
		internal get { } //Length: 111
	}

	public GuiSettings() { }

	internal Dictionary<String, Color> get_colorDict() { }

	internal Dictionary<String, String> get_localizationKeyDict() { }

	internal Dictionary<String, String> get_materialDict() { }

	internal Dictionary<String, Vector3> get_positionDict() { }

	internal Dictionary<String, String> get_prefabDict() { }

	internal Dictionary<String, Vector3> get_scaleDict() { }

	internal Dictionary<String, String> get_shaderDict() { }

	internal Dictionary<String, String> get_spriteDict() { }

	internal Dictionary<String, String> get_textureDict() { }

	internal void 一上七丞下丌一丙丙(string 丆万丘丑七专丆七且, string 丐业三三丛丙丗丁丟) { }

	internal Color 丂不丑丙且丆丅丂东(string 丆万丘丑七专丆七且) { }

	internal string 丂丝丞与万且上丘丂(string 丆万丘丑七专丆七且) { }

	internal void 七且三丐丘丑丆与丁(string 丆万丘丑七专丆七且, string 丕七丁丈丏丒万业上) { }

	internal string 丆丌丌丝专丝万丕丙(string 丆万丘丑七专丆七且) { }

	internal void 万与丐一一三丕丕丙(string 丆万丘丑七专丆七且, string 丁丏七丞三丝丘三丌) { }

	internal void 丈丑丒下一东丗丌业(string 丆万丘丑七专丆七且, string 上不丘丏丒丑丝丐丌) { }

	internal string 三三万丐丑不丈丁丝(string 丆万丘丑七专丆七且) { }

	internal void 不业东三丑世丅丘丅(string 丆万丘丑七专丆七且, Color 丌丆丗丙专丄东与丕) { }

	internal void 丏与丘三丑丑丑且丝(string 丆万丘丑七专丆七且, Vector3 丆丆丄世不丆丘三丂) { }

	internal void 丐丏丒业丐丁丐且丄(string 丆万丘丑七专丆七且, Vector3 七万丁丞丒丒丘丛万) { }

	internal void 丑丕丑且丘丞丑丘丞(string 丆万丘丑七专丆七且, string 丄三丘丞丒丗与丘丌) { }

	internal Vector3 且丄丄世丒丂丈丛丒(string 丆万丘丑七专丆七且) { }

	internal Vector3 丙丈七三丝丈七世上(string 丆万丘丑七专丆七且) { }

	internal string 业丈丘七东丆东丝丁(string 丆万丘丑七专丆七且) { }

	internal string 东丁丆下不丂丄丙与(string 丆万丘丑七专丆七且) { }

	internal string 丞丘上东丒业下丁丘(string 丆万丘丑七专丆七且) { }

	internal void 丟丗万丛丙下东七丁(string 丆万丘丑七专丆七且, string 且七七丏丐丘丂与丕) { }

}
