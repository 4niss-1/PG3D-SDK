namespace PGCompany.DataObjects;

internal sealed class 丛丆上丒丅不与丐丝
{
	public sealed class 世下丑丛下丛丑丙丑
	{
		[JsonConverter(typeof(七丐丞丒业一一三世))]
		[JsonProperty("i")]
		internal 七丗丛丁丗与三不万 ItemParams; //Field offset: 0x10
		[JsonProperty("c")]
		internal 丅专丆丄丏丌丈丑丅 Category; //Field offset: 0x50
		[JsonProperty(PropertyName = "p", ItemConverterType = typeof(七丐丞丒业一一三世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<七丗丛丁丗与三不万> Prices; //Field offset: 0x58
		[JsonProperty("r")]
		internal ItemRarity Rarity; //Field offset: 0x60

		public 世下丑丛下丛丑丙丑() { }

	}

	[JsonProperty("m")]
	internal 丅丐不丈丐下丒丝丈 GameMode; //Field offset: 0x10
	[JsonProperty("id")]
	internal List<世下丑丛下丛丑丙丑> ShopItemDatas; //Field offset: 0x18

	public 丛丆上丒丅不与丐丝() { }

}
