//Type is in global namespace

[CreateAssetMenu(fileName = "BlindSettings", menuName = "ScriptableObjects/BlindSettings", order = 0)]
internal class BlindSettings : ScriptableObject
{
	private static BlindSettings _instance; //Field offset: 0x0
	[SerializeField]
	private List<丆丏丙与业上专与丒> names; //Field offset: 0x18
	[SerializeField]
	private List<string> effectPaths; //Field offset: 0x20

	internal static BlindSettings Instance
	{
		 get { } //Length: 206
	}

	public BlindSettings() { }

	internal static BlindSettings get_Instance() { }

	internal bool 丈下丂丈不丁丅丆七(丆丏丙与业上专与丒 丛丂七东且丏丐世丞) { }

	internal string 丘丟丘丛世丄丄三丁(丆丏丙与业上专与丒 东一丆东东丈上七丂) { }

}
