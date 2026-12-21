//Type is in global namespace

[CreateAssetMenu(fileName = "EventGuiSettings", menuName = "Rilisoft/SO/Event Gui Settings")]
public class EventGuiSettings : ScriptableObject
{
	internal class ColorElement
	{
		public string name; //Field offset: 0x10
		public Color color; //Field offset: 0x18

		public ColorElement() { }

	}

	internal class ColorPalette
	{
		public List<ColorElement> colors; //Field offset: 0x10

		public ColorPalette() { }

		public Dictionary<String, Color> 上业丗丅万丟一下世() { }

	}

	internal class ResouceElement
	{
		public string name; //Field offset: 0x10
		public string resouceName; //Field offset: 0x18

		public ResouceElement() { }

	}

	internal class ResoucePalette
	{
		public List<ResouceElement> resouces; //Field offset: 0x10

		public ResoucePalette() { }

		public Dictionary<String, String> 不丝与丐丙丟七丁丝() { }

	}

	internal class VectorElement
	{
		public string name; //Field offset: 0x10
		public Vector3 vector; //Field offset: 0x18

		public VectorElement() { }

	}

	internal class VectorPalette
	{
		public List<VectorElement> vectors; //Field offset: 0x10

		public VectorPalette() { }

		public Dictionary<String, Vector3> 丕业丞丄三丕不丗丄() { }

	}

	public FogSettings fogSettings; //Field offset: 0x18
	public Color ambientCollor; //Field offset: 0x20
	public ColorPalette colorPalette; //Field offset: 0x30
	private Dictionary<String, Color> _colorDict; //Field offset: 0x38
	public ResoucePalette spritePalette; //Field offset: 0x40
	private Dictionary<String, String> _spriteDict; //Field offset: 0x48
	public ResoucePalette texturePalette; //Field offset: 0x50
	private Dictionary<String, String> _textureDict; //Field offset: 0x58
	public ResoucePalette materialPalette; //Field offset: 0x60
	private Dictionary<String, String> _materialDict; //Field offset: 0x68

	internal Dictionary<String, Color> colorDict
	{
		internal get { } //Length: 111
	}

	public Dictionary<String, String> materialDict
	{
		 get { } //Length: 111
	}

	internal Dictionary<String, String> spriteDict
	{
		internal get { } //Length: 111
	}

	public Dictionary<String, String> textureDict
	{
		 get { } //Length: 111
	}

	public EventGuiSettings() { }

	internal Dictionary<String, Color> get_colorDict() { }

	public Dictionary<String, String> get_materialDict() { }

	internal Dictionary<String, String> get_spriteDict() { }

	public Dictionary<String, String> get_textureDict() { }

	internal Color 丂不丑丙且丆丅丂东(string 丆万丘丑七专丆七且) { }

	internal void 七且三丐丘丑丆与丁(string 丆万丘丑七专丆七且, string 丕七丁丈丏丒万业上) { }

	internal string 三三万丐丑不丈丁丝(string 丆万丘丑七专丆七且) { }

	internal string 下丄丙丗丈业丗丅丝(string 丆万丘丑七专丆七且) { }

	internal void 不业东三丑世丅丘丅(string 丆万丘丑七专丆七且, Color 丌丆丗丙专丄东与丕) { }

	internal void 丑丕丑且丘丞丑丘丞(string 丆万丘丑七专丆七且, string 丄三丘丞丒丗与丘丌) { }

	internal string 且且下丌丙万丕丂丈(string 丆万丘丑七专丆七且) { }

	internal void 丟丗万丛丙下东七丁(string 丆万丘丑七专丆七且, string 且七七丏丐丘丂与丕) { }

}
