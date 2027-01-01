namespace ExpOpenSystem;

[世丞下丛不且专三丕(ConfigId::ExpOpen (116), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
[世丞下丛不且专三丕(ConfigId::ExpOpenForB (176), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
public sealed class 丑且东且七业丏不丐
{
	[JsonProperty("id")]
	internal 丝且世丝丐业丏丂丟 Id; //Field offset: 0x10
	[JsonProperty("esr")]
	internal 丝且世丝丐业丏丂丟 MaxLevelRewardExp; //Field offset: 0x18
	[JsonProperty("sr", ItemConverterType = typeof(丘丞万且丆丌丘且丟))]
	internal List<丅万丟丂丆丙且一丂> SpecialRewards; //Field offset: 0x20
	[JsonProperty("ie")]
	internal bool IsEnable; //Field offset: 0x28
	[JsonProperty("lol")]
	internal 丝且世丝丐业丏丂丟 GameLoopLevelOpen; //Field offset: 0x2C
	[JsonProperty("eos")]
	internal List<丆丏丁丒丌下丐丆丗> ExpOpenSettings; //Field offset: 0x38
	[JsonProperty("ms")]
	internal Dictionary<int, List<丅万丟丂丆丙且一丂>> MigrationSettings; //Field offset: 0x40
	[JsonProperty("cs")]
	internal Dictionary<string, 丁丌丁不丟专丅丞丏> ContentSettings; //Field offset: 0x48

	public 丑且东且七业丏不丐() { }

	public static HashSet<string> 丁丆丆丁业丗丅丄三(string 万丘丛万丏世东丂业) { }

}
