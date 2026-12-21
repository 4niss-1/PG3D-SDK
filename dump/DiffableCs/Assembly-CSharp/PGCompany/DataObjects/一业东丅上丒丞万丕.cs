namespace PGCompany.DataObjects;

internal sealed class 一业东丅上丒丞万丕
{
	[JsonProperty("tr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string TimeRefresh; //Field offset: 0x10
	[JsonProperty("l", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 Level; //Field offset: 0x18
	[JsonProperty("ip", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<七丗丛丁丗与三不万> ItemParams; //Field offset: 0x20

	public 一业东丅上丒丞万丕() { }

}
