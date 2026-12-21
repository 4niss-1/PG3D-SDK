//Type is in global namespace

[CreateAssetMenu(fileName = "BlindSettings", menuName = "ScriptableObjects/BlindSettings", order = 0)]
internal class BlindSettings : ScriptableObject
{
	private static BlindSettings _instance; //Field offset: 0x0
	[SerializeField]
	private List<丐丆丙万专丞丕丄世> names; //Field offset: 0x18
	[SerializeField]
	private List<String> effectPaths; //Field offset: 0x20

	internal static BlindSettings Instance
	{
		internal get { } //Length: 206
	}

	public BlindSettings() { }

	internal static BlindSettings get_Instance() { }

	internal bool 丑丌东丙专丒不三丆(丐丆丙万专丞丕丄世 丛丕丏上丄丙丙三丏) { }

	internal string 丟万东丆丘上下丒丙(丐丆丙万专丞丕丄世 丙丘万业东丌丙与不) { }

}
