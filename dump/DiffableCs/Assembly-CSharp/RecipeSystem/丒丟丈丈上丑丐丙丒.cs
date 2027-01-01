namespace RecipeSystem;

internal sealed class 丒丟丈丈上丑丐丙丒
{
	[JsonProperty("i")]
	internal 丝且世丝丐业丏丂丟 Id; //Field offset: 0x10
	[JsonProperty("ii", ItemConverterType = typeof(丘丞万且丆丌丘且丟))]
	internal List<丅万丟丂丆丙且一丂> ItemInput; //Field offset: 0x18
	[JsonProperty("t")]
	internal 丝且世丝丐业丏丂丟 Time; //Field offset: 0x20
	[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
	[JsonProperty("ir")]
	internal 丅万丟丂丆丙且一丂 ItemReward; //Field offset: 0x28

	public 丒丟丈丈上丑丐丙丒() { }

}
