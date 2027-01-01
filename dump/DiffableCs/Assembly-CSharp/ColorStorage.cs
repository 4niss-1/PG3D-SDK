//Type is in global namespace

[CreateAssetMenu(fileName = "ColorStorage", menuName = "ColorStorage", order = 4)]
public class ColorStorage : ScriptableObject
{
	public class ColorEntry
	{
		public string name; //Field offset: 0x10
		public Color color; //Field offset: 0x18

		public ColorEntry() { }

	}

	public class ColorEntryList
	{
		public string name; //Field offset: 0x10
		public List<ColorEntry> colorEntries; //Field offset: 0x18

		public ColorEntryList() { }

	}

	private static ColorStorage _instance; //Field offset: 0x0
	public List<ColorEntryList> colorLists; //Field offset: 0x18
	private Dictionary<string, Color> colorDictionary; //Field offset: 0x20

	public static ColorStorage Instance
	{
		 get { } //Length: 273
	}

	public ColorStorage() { }

	public static ColorStorage get_Instance() { }

	public static Color 七丘丒丐丐丗丏丒丈(string 丐丆不丞丕东丂不一) { }

	public void 丑丈一丙丈万丙万丘() { }

	public static bool 业丑下丟丌丕丌专且(string 丐丆不丞丕东丂不一) { }

}
