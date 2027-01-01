//Type is in global namespace

[CreateAssetMenu(fileName = "PGColors", menuName = "PGColors", order = 4)]
public class PGColors : ScriptableObject
{
	private static PGColors _instance; //Field offset: 0x0
	[SerializeField]
	public List<ColorPreset> colorsList; //Field offset: 0x18
	private Dictionary<string, Color> colorsDictionary; //Field offset: 0x20

	public static PGColors instance
	{
		 get { } //Length: 246
	}

	public PGColors() { }

	public static PGColors get_instance() { }

	public static Color 七丘丒丐丐丗丏丒丈(string 丐丆不丞丕东丂不一) { }

	private static void 丅丂丛丁丕丟丘丐丒() { }

	public static bool 业丑下丟丌丕丌专且(string 丐丆不丞丕东丂不一) { }

}
