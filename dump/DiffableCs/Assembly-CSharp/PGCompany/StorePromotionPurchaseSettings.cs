namespace PGCompany;

internal class StorePromotionPurchaseSettings : ICloneable
{
	[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丈世丏一丕丆业丟丅 Type; //Field offset: 0x10
	[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	[Obsolete("use Price field")]
	private 丅万丟丂丆丙且一丂 _p; //Field offset: 0x18
	[JsonProperty("ps", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3), ItemConverterType = typeof(丘丞万且丆丌丘且丟))]
	private List<丅万丟丂丆丙且一丂> _price; //Field offset: 0x58
	[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	[Obsolete("use Profit field")]
	internal 丝且世丝丐业丏丂丟 Sale; //Field offset: 0x60
	[JsonProperty("pr", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丏三一丌丞下丝丘且 Profit; //Field offset: 0x68
	[JsonProperty("ii", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string InAppId; //Field offset: 0x80
	[JsonProperty("wc", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丝且世丝丐业丏丂丟 FriendGift; //Field offset: 0x88
	[JsonProperty("wchn", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal bool FriendGiftHideNick; //Field offset: 0x90

	[JsonIgnore]
	internal List<丅万丟丂丆丙且一丂> Price
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public StorePromotionPurchaseSettings() { }

	public object Clone() { }

	internal List<丅万丟丂丆丙且一丂> get_Price() { }

	internal void set_Price(List<丅万丟丂丆丙且一丂> 丁丗世下七丒丑丏丒) { }

	internal 丅万丟丂丆丙且一丂 丕上丅专丒丁且丅丅() { }

}
