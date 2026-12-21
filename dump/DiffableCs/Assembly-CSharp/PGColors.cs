//Type is in global namespace

[CreateAssetMenu(fileName = "PGColors", menuName = "PGColors", order = 4)]
public class PGColors : ScriptableObject
{
	private static PGColors _instance; //Field offset: 0x0
	[SerializeField]
	public List<ColorPreset> colorsList; //Field offset: 0x18
	private Dictionary<String, Color> colorsDictionary; //Field offset: 0x20

	public static PGColors instance
	{
		 get { } //Length: 246
	}

	public PGColors() { }

	public static PGColors get_instance() { }

	public static bool 丂丐下丁下一丞东丘(string 丆万丘丑七专丆七且) { }

	private static void 丄丑万丈丐丗丂万且() { }

	public static Color 丘不丟丏丈业丗专丗(string 丆万丘丑七专丆七且) { }

}
