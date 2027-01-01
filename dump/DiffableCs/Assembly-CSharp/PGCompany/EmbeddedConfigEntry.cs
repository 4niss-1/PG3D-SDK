namespace PGCompany;

internal class EmbeddedConfigEntry
{
	private static readonly UTF8Encoding s_utf8Encoding; //Field offset: 0x0
	[SerializeField]
	private ConfigId _configId; //Field offset: 0x10
	[SerializeField]
	private string _configJson; //Field offset: 0x18
	[HideInInspector]
	[SerializeField]
	private string _configHash; //Field offset: 0x20

	public string ConfigHash
	{
		 get { } //Length: 5
	}

	public ConfigId ConfigId
	{
		 get { } //Length: 4
	}

	public string ConfigJson
	{
		 get { } //Length: 5
	}

	private static EmbeddedConfigEntry() { }

	public EmbeddedConfigEntry(ConfigId 丂丈丄不丘丅不丏东, string 与下且不丌上丁一丆) { }

	public string get_ConfigHash() { }

	public ConfigId get_ConfigId() { }

	public string get_ConfigJson() { }

	internal static string 丆丗丄丏丐丅丟丆丟(string 丁丂丈万且丂不丟丌) { }

	internal void 丛丗丕丒丗且丑世丏() { }

}
