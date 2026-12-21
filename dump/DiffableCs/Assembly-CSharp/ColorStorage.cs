//Type is in global namespace

[CreateAssetMenu(fileName = "ColorStorage", menuName = "ColorStorage", order = 4)]
public class ColorStorage : ScriptableObject
{
	internal class ColorEntry
	{
		public string name; //Field offset: 0x10
		public Color color; //Field offset: 0x18

		public ColorEntry() { }

	}

	internal class ColorEntryList
	{
		public string name; //Field offset: 0x10
		public List<ColorEntry> colorEntries; //Field offset: 0x18

		public ColorEntryList() { }

	}

	private static ColorStorage _instance; //Field offset: 0x0
	public List<ColorEntryList> colorLists; //Field offset: 0x18
	private Dictionary<String, Color> colorDictionary; //Field offset: 0x20

	public static ColorStorage Instance
	{
		 get { } //Length: 273
	}

	public ColorStorage() { }

	public static ColorStorage get_Instance() { }

	public static bool 丂丐下丁下一丞东丘(string 丆万丘丑七专丆七且) { }

	public void 丅丟丝世丒丁丙丗丒() { }

	public static Color 丘不丟丏丈业丗专丗(string 丆万丘丑七专丆七且) { }

}
