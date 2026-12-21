namespace PGCompany;

[与丆一丟丌丑丄三丕(ConfigId::LackBuy (137), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 万丈丞丄与万丑上丄
{
	public sealed class 丅丛七丐丞万丂丞上
	{
		[JsonProperty("i")]
		internal 丅丂丈丄丆丟专丟万 Index; //Field offset: 0x10
		[JsonProperty("g")]
		internal 世丘丂下且丗且且丑 Group; //Field offset: 0x18
		[JsonProperty("r")]
		internal ItemRarity Rarity; //Field offset: 0x1C
		[JsonProperty("an")]
		internal 丅丂丈丄丆丟专丟万 LackAmountMin; //Field offset: 0x20
		[JsonProperty("ax")]
		internal 丅丂丈丄丆丟专丟万 LackAmountMax; //Field offset: 0x28

		public 丅丛七丐丞万丂丞上() { }

	}

	public sealed class 丆业丐丂七不万丐丅
	{
		[JsonProperty("i")]
		internal 丅丂丈丄丆丟专丟万 Index; //Field offset: 0x10
		[JsonProperty("c")]
		internal 万丛世且丄丗丗东丆 Chance; //Field offset: 0x18
		[JsonProperty("mc")]
		internal 丅丂丈丄丆丟专丟万 MinCount; //Field offset: 0x2C
		[JsonProperty("g")]
		internal 世丘丂下且丗且且丑 Group; //Field offset: 0x34

		public 丆业丐丂七不万丐丅() { }

		public virtual string ToString() { }

	}

	public sealed class 丕东丁丈丟下万丒东
	{
		[JsonProperty("g")]
		internal 世丘丂下且丗且且丑 Group; //Field offset: 0x10
		[JsonProperty("r")]
		internal ItemRarity Rarity; //Field offset: 0x14
		[JsonProperty("a")]
		internal 丅丂丈丄丆丟专丟万 LackAmount; //Field offset: 0x18
		[JsonProperty("pi")]
		internal 丅丂丈丄丆丟专丟万 PriceItemIndex; //Field offset: 0x20
		[JsonProperty("pv")]
		internal 万丛世且丄丗丗东丆 PriceValue; //Field offset: 0x28
		[JsonProperty("pmi")]
		internal 万丛世且丄丗丗东丆 PriceModifyMin; //Field offset: 0x3C
		[JsonProperty("pma")]
		internal 万丛世且丄丗丗东丆 PriceModifyMax; //Field offset: 0x50

		public 丕东丁丈丟下万丒东() { }

		public virtual string ToString() { }

	}

	[JsonProperty("go")]
	internal List<丅丛七丐丞万丂丞上> GameOffersSettings; //Field offset: 0x10
	[JsonProperty("pr")]
	internal List<丕东丁丈丟下万丒东> PricesSettings; //Field offset: 0x18
	[JsonProperty("ai")]
	internal List<丆业丐丂七不万丐丅> AllowedItems; //Field offset: 0x20

	public 万丈丞丄与万丑上丄() { }

}
