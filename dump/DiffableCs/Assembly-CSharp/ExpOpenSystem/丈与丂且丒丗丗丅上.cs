namespace ExpOpenSystem;

[与丆一丟丌丑丄三丕(ConfigId::ExpOpen (116), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
[与丆一丟丌丑丄三丕(ConfigId::ExpOpenForB (176), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
public sealed class 丈与丂且丒丗丗丅上
{
	[JsonProperty("id")]
	internal 丅丂丈丄丆丟专丟万 Id; //Field offset: 0x10
	[JsonProperty("esr")]
	internal 丅丂丈丄丆丟专丟万 MaxLevelRewardExp; //Field offset: 0x18
	[JsonProperty("sr", ItemConverterType = typeof(七丐丞丒业一一三世))]
	internal List<七丗丛丁丗与三不万> SpecialRewards; //Field offset: 0x20
	[JsonProperty("ie")]
	internal bool IsEnable; //Field offset: 0x28
	[JsonProperty("lol")]
	internal 丅丂丈丄丆丟专丟万 GameLoopLevelOpen; //Field offset: 0x2C
	[JsonProperty("eos")]
	internal List<丂东丕丁七丅丝业丆> ExpOpenSettings; //Field offset: 0x38
	[JsonProperty("ms")]
	internal Dictionary<Int32, List`1<七丗丛丁丗与三不万>> MigrationSettings; //Field offset: 0x40
	[JsonProperty("cs")]
	internal Dictionary<String, 七丅丅且专七丈丗丙> ContentSettings; //Field offset: 0x48

	public 丈与丂且丒丗丗丅上() { }

	public static HashSet<String> 下且丐丌万东下丟一(string 丏不丏一丂丞丘丆丌) { }

}
