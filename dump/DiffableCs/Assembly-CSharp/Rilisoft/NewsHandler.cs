namespace Rilisoft;

public class NewsHandler : ScriptableObject
{
	private static NewsHandler _instance; //Field offset: 0x0
	public List<string> ExistsIds; //Field offset: 0x18

	internal static List<string> News
	{
		 get { } //Length: 316
	}

	public NewsHandler() { }

	internal static List<string> get_News() { }

}
