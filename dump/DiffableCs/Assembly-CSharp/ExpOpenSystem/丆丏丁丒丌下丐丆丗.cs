namespace ExpOpenSystem;

public sealed class 丆丏丁丒丌下丐丆丗
{
	[JsonProperty("e")]
	internal 丝且世丝丐业丏丂丟 Progress; //Field offset: 0x10
	[JsonProperty("t")]
	internal string Tag; //Field offset: 0x18
	[JsonProperty("vpr")]
	internal bool ViewInProgressRoad; //Field offset: 0x20
	[JsonProperty("r", ItemConverterType = typeof(丘丞万且丆丌丘且丟))]
	internal List<丅万丟丂丆丙且一丂> Rewards; //Field offset: 0x28

	public 丆丏丁丒丌下丐丆丗() { }

}
