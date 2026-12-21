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

	public EmbeddedConfigEntry(ConfigId 丅丈丘上一上丄万上, string 丝上下世业与业丏丛) { }

	public string get_ConfigHash() { }

	public ConfigId get_ConfigId() { }

	public string get_ConfigJson() { }

	internal static string 丒丒一三丟丛丛业七(string 专丂业七三万东三且) { }

	internal void 丘丝下七丞七丄丂丂() { }

}
