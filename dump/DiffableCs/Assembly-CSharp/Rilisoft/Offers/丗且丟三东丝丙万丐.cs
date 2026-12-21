namespace Rilisoft.Offers;

internal class 丗且丟三东丝丙万丐
{
	public class 丕三专丕丄丗世一一
	{
		[JsonProperty("ip")]
		internal IntInterval IntervalPurchases; //Field offset: 0x10
		[JsonProperty("p")]
		internal 丘东丏不丟七丌一一 Price; //Field offset: 0x18
		[JsonProperty("i")]
		internal List<OfferItem> Items; //Field offset: 0x20

		public 丕三专丕丄丗世一一() { }

	}

	public class 丝七丐丒丟丅丙丁丆
	{
		[JsonProperty("l")]
		internal IntInterval IntervalLevels; //Field offset: 0x10
		[JsonProperty("r")]
		internal string Raid; //Field offset: 0x18
		[JsonProperty("c")]
		internal List<丕三专丕丄丗世一一> Contents; //Field offset: 0x20

		public 丝七丐丒丟丅丙丁丆() { }

	}

	[JsonProperty("d_start")]
	internal DateTime Start; //Field offset: 0x10
	[JsonProperty("d_end")]
	internal DateTime End; //Field offset: 0x18
	[JsonProperty("i_payment_period")]
	internal int CheckPaymentGroupInterval; //Field offset: 0x20
	[JsonProperty("i_season")]
	internal int SeasonId; //Field offset: 0x24
	[JsonProperty("i_level")]
	internal int Level; //Field offset: 0x28
	[JsonProperty("modules")]
	internal List<丝七丐丒丟丅丙丁丆> Levels; //Field offset: 0x30

	public 丗且丟三东丝丙万丐() { }

}
