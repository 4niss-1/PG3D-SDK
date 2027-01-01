//Type is in global namespace

[CreateAssetMenu(fileName = "EventGuiSettings", menuName = "Rilisoft/SO/Event Gui Settings")]
public class EventGuiSettings : ScriptableObject
{
	public class ColorElement
	{
		public string name; //Field offset: 0x10
		public Color color; //Field offset: 0x18

		public ColorElement() { }

	}

	public class ColorPalette
	{
		public List<ColorElement> colors; //Field offset: 0x10

		public ColorPalette() { }

		public Dictionary<string, Color> 丙不且一丂丙七三东() { }

	}

	public class ResouceElement
	{
		public string name; //Field offset: 0x10
		public string resouceName; //Field offset: 0x18

		public ResouceElement() { }

	}

	public class ResoucePalette
	{
		public List<ResouceElement> resouces; //Field offset: 0x10

		public ResoucePalette() { }

		public Dictionary<string, string> 且世不丈丁专丘丞且() { }

	}

	public class VectorElement
	{
		public string name; //Field offset: 0x10
		public Vector3 vector; //Field offset: 0x18

		public VectorElement() { }

	}

	public class VectorPalette
	{
		public List<VectorElement> vectors; //Field offset: 0x10

		public VectorPalette() { }

		public Dictionary<string, Vector3> 东丘丁与且七且丄丌() { }

	}

	public FogSettings fogSettings; //Field offset: 0x18
	public Color ambientCollor; //Field offset: 0x20
	public ColorPalette colorPalette; //Field offset: 0x30
	private Dictionary<string, Color> _colorDict; //Field offset: 0x38
	public ResoucePalette spritePalette; //Field offset: 0x40
	private Dictionary<string, string> _spriteDict; //Field offset: 0x48
	public ResoucePalette texturePalette; //Field offset: 0x50
	private Dictionary<string, string> _textureDict; //Field offset: 0x58
	public ResoucePalette materialPalette; //Field offset: 0x60
	private Dictionary<string, string> _materialDict; //Field offset: 0x68

	internal Dictionary<string, Color> colorDict
	{
		 get { } //Length: 111
	}

	public Dictionary<string, string> materialDict
	{
		 get { } //Length: 111
	}

	internal Dictionary<string, string> spriteDict
	{
		 get { } //Length: 111
	}

	public Dictionary<string, string> textureDict
	{
		 get { } //Length: 111
	}

	public EventGuiSettings() { }

	internal Dictionary<string, Color> get_colorDict() { }

	public Dictionary<string, string> get_materialDict() { }

	internal Dictionary<string, string> get_spriteDict() { }

	public Dictionary<string, string> get_textureDict() { }

	internal void 上丏丁丞丅丅丐一丒(string 丐丆不丞丕东丂不一, string 业一丐丒丕世丗世一) { }

	internal string 下丒且丗丄丞专丁且(string 丐丆不丞丕东丂不一) { }

	internal void 下世丞下且上丟上下(string 丐丆不丞丕东丂不一, Color 一丁专丄丑专丄七丐) { }

	internal void 丐丁丐万丛丌丆丘上(string 丐丆不丞丕东丂不一, string 丝下丌丒丄丏丄上丗) { }

	internal string 丑上丑丁万世世丞丙(string 丐丆不丞丕东丂不一) { }

	internal Color 丒丗下万丌不上上丘(string 丐丆不丞丕东丂不一) { }

	internal string 世丒且专丈丕丏丂丅(string 丐丆不丞丕东丂不一) { }

	internal void 丘上丏且三丏丗丘丛(string 丐丆不丞丕东丂不一, string 丂专世丗上丗丌丝丗) { }

}
