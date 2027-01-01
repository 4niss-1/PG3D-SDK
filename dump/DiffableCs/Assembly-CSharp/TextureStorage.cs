//Type is in global namespace

[CreateAssetMenu(fileName = "TextureStorage", menuName = "TextureStorage", order = 5)]
internal sealed class TextureStorage : ScriptableObject
{
	public class TextureEntry
	{
		public string name; //Field offset: 0x10
		public Texture texture; //Field offset: 0x18

		public TextureEntry() { }

	}

	public class TextureEntryList
	{
		public string name; //Field offset: 0x10
		public List<TextureEntry> textureEntries; //Field offset: 0x18

		public TextureEntryList() { }

	}

	private static TextureStorage _instance; //Field offset: 0x0
	public List<TextureEntryList> textureLists; //Field offset: 0x18
	private Dictionary<string, Texture> textureDictionary; //Field offset: 0x20

	internal static TextureStorage Instance
	{
		 get { } //Length: 240
	}

	public TextureStorage() { }

	internal static TextureStorage get_Instance() { }

	internal static Texture 七丘丒丐丐丗丏丒丈(string 丐丆不丞丕东丂不一) { }

	public void 丘七丁丂丁与不下七() { }

	internal static bool 业丑下丟丌丕丌专且(string 丐丆不丞丕东丂不一) { }

}
