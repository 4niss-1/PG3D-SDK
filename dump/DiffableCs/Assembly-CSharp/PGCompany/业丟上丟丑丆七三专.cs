namespace PGCompany;

[世丞下丛不且专三丕(ConfigId::LackBuy (137), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 业丟上丟丑丆七三专
{
	internal sealed class 丆丌业且不丟丒丑业
	{
		[JsonProperty("g")]
		internal 丂丝世丂丑丕丒丄丙 Group; //Field offset: 0x10
		[JsonProperty("r")]
		internal ItemRarity Rarity; //Field offset: 0x14
		[JsonProperty("a")]
		internal 丝且世丝丐业丏丂丟 LackAmount; //Field offset: 0x18
		[JsonProperty("pi")]
		internal 丝且世丝丐业丏丂丟 PriceItemIndex; //Field offset: 0x20
		[JsonProperty("pv")]
		internal 丏三一丌丞下丝丘且 PriceValue; //Field offset: 0x28
		[JsonProperty("pmi")]
		internal 丏三一丌丞下丝丘且 PriceModifyMin; //Field offset: 0x3C
		[JsonProperty("pma")]
		internal 丏三一丌丞下丝丘且 PriceModifyMax; //Field offset: 0x50

		public 丆丌业且不丟丒丑业() { }

		public override string ToString() { }

	}

	internal sealed class 万丐丗一业七丁丕丈
	{
		[JsonProperty("i")]
		internal 丝且世丝丐业丏丂丟 Index; //Field offset: 0x10
		[JsonProperty("g")]
		internal 丂丝世丂丑丕丒丄丙 Group; //Field offset: 0x18
		[JsonProperty("r")]
		internal ItemRarity Rarity; //Field offset: 0x1C
		[JsonProperty("an")]
		internal 丝且世丝丐业丏丂丟 LackAmountMin; //Field offset: 0x20
		[JsonProperty("ax")]
		internal 丝且世丝丐业丏丂丟 LackAmountMax; //Field offset: 0x28

		public 万丐丗一业七丁丕丈() { }

	}

	internal sealed class 丕万丞与七丟丆丛丞
	{
		[JsonProperty("i")]
		internal 丝且世丝丐业丏丂丟 Index; //Field offset: 0x10
		[JsonProperty("c")]
		internal 丏三一丌丞下丝丘且 Chance; //Field offset: 0x18
		[JsonProperty("mc")]
		internal 丝且世丝丐业丏丂丟 MinCount; //Field offset: 0x2C
		[JsonProperty("g")]
		internal 丂丝世丂丑丕丒丄丙 Group; //Field offset: 0x34

		public 丕万丞与七丟丆丛丞() { }

		public override string ToString() { }

	}

	[JsonProperty("go")]
	internal List<万丐丗一业七丁丕丈> GameOffersSettings; //Field offset: 0x10
	[JsonProperty("pr")]
	internal List<丆丌业且不丟丒丑业> PricesSettings; //Field offset: 0x18
	[JsonProperty("ai")]
	internal List<丕万丞与七丟丆丛丞> AllowedItems; //Field offset: 0x20

	public 业丟上丟丑丆七三专() { }

}
