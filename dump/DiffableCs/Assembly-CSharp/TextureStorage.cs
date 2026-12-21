//Type is in global namespace

[CreateAssetMenu(fileName = "TextureStorage", menuName = "TextureStorage", order = 5)]
internal sealed class TextureStorage : ScriptableObject
{
	internal class TextureEntry
	{
		public string name; //Field offset: 0x10
		public Texture texture; //Field offset: 0x18

		public TextureEntry() { }

	}

	internal class TextureEntryList
	{
		public string name; //Field offset: 0x10
		public List<TextureEntry> textureEntries; //Field offset: 0x18

		public TextureEntryList() { }

	}

	private static TextureStorage _instance; //Field offset: 0x0
	public List<TextureEntryList> textureLists; //Field offset: 0x18
	private Dictionary<String, Texture> textureDictionary; //Field offset: 0x20

	internal static TextureStorage Instance
	{
		internal get { } //Length: 240
	}

	public TextureStorage() { }

	internal static TextureStorage get_Instance() { }

	internal static bool 丂丐下丁下一丞东丘(string 丆万丘丑七专丆七且) { }

	public void 上丗丛丛一与丂丏三() { }

	internal static Texture 丘不丟丏丈业丗专丗(string 丆万丘丑七专丆七且) { }

}
