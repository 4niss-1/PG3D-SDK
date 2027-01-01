namespace PGCompany.DataObjects;

internal sealed class 丌万且与万丒丕丄与
{
	internal sealed class 丁丛下丁东丆一丕下
	{
		[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
		[JsonProperty("i")]
		internal 丅万丟丂丆丙且一丂 ItemParams; //Field offset: 0x10
		[JsonProperty("c")]
		internal 丝上丂丁丟三丁丅丅 Category; //Field offset: 0x50
		[JsonProperty(PropertyName = "p", ItemConverterType = typeof(丘丞万且丆丌丘且丟), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅万丟丂丆丙且一丂> Prices; //Field offset: 0x58
		[JsonProperty("r")]
		internal ItemRarity Rarity; //Field offset: 0x60

		public 丁丛下丁东丆一丕下() { }

	}

	[JsonProperty("m")]
	internal 三丌业丏专七丘三丕 GameMode; //Field offset: 0x10
	[JsonProperty("id")]
	internal List<丁丛下丁东丆一丕下> ShopItemDatas; //Field offset: 0x18

	public 丌万且与万丒丕丄与() { }

}
