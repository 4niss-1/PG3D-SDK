namespace PGCompany;

internal class StorePromotionPurchaseSettings : ICloneable
{
	[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丞东世丁丆业丒丌下 Type; //Field offset: 0x10
	[JsonConverter(typeof(七丐丞丒业一一三世))]
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	[Obsolete("use Price field")]
	private 七丗丛丁丗与三不万 _p; //Field offset: 0x18
	[JsonProperty("ps", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3), ItemConverterType = typeof(七丐丞丒业一一三世))]
	private List<七丗丛丁丗与三不万> _price; //Field offset: 0x58
	[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	[Obsolete("use Profit field")]
	internal 丅丂丈丄丆丟专丟万 Sale; //Field offset: 0x60
	[JsonProperty("pr", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 万丛世且丄丗丗东丆 Profit; //Field offset: 0x68
	[JsonProperty("ii", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string InAppId; //Field offset: 0x80
	[JsonProperty("wc", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丅丂丈丄丆丟专丟万 FriendGift; //Field offset: 0x88
	[JsonProperty("wchn", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal bool FriendGiftHideNick; //Field offset: 0x90

	[JsonIgnore]
	internal List<七丗丛丁丗与三不万> Price
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	public StorePromotionPurchaseSettings() { }

	public override object Clone() { }

	internal List<七丗丛丁丗与三不万> get_Price() { }

	internal void set_Price(List<七丗丛丁丗与三不万> 丒丂丐丘丂三丅丐丕) { }

	internal 七丗丛丁丗与三不万 不丝上丁丂丟丛下东() { }

}
