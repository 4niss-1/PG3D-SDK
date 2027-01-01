namespace WearSkins;

internal sealed class 丝东丏且专丟世丐丑
{
	[JsonProperty("t")]
	internal string Tag; //Field offset: 0x10
	[JsonProperty("i")]
	internal 丝且世丝丐业丏丂丟 Index; //Field offset: 0x18
	[JsonProperty("ie")]
	internal bool IsEnable; //Field offset: 0x20
	[JsonProperty("pi")]
	internal 丝且世丝丐业丏丂丟 ParentItemIndex; //Field offset: 0x24
	[JsonProperty("ni")]
	internal 丝且世丝丐业丏丂丟 NotificationIndex; //Field offset: 0x2C
	[JsonProperty("c")]
	internal CategoryNames Category; //Field offset: 0x34
	[JsonProperty("r")]
	internal ItemRarity Rarity; //Field offset: 0x38
	[JsonProperty("l")]
	internal 丝且世丝丐业丏丂丟 Level; //Field offset: 0x3C
	[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
	[JsonProperty("p")]
	internal 丅万丟丂丆丙且一丂 Price; //Field offset: 0x48
	[JsonProperty("tt")]
	internal string TextTitle; //Field offset: 0x88
	[JsonProperty("ti")]
	internal string TextInfo; //Field offset: 0x90

	public 丝东丏且专丟世丐丑() { }

}
