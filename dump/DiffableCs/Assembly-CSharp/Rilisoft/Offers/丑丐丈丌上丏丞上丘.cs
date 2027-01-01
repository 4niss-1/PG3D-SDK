namespace Rilisoft.Offers;

internal class 丑丐丈丌上丏丞上丘
{
	internal class 上丌一丆世丝丆丐三
	{
		[JsonProperty("l")]
		internal IntInterval IntervalLevels; //Field offset: 0x10
		[JsonProperty("r")]
		internal string Raid; //Field offset: 0x18
		[JsonProperty("c")]
		internal List<丏一且与丁丟丗且世> Contents; //Field offset: 0x20

		public 上丌一丆世丝丆丐三() { }

	}

	internal class 丏一且与丁丟丗且世
	{
		[JsonProperty("ip")]
		internal IntInterval IntervalPurchases; //Field offset: 0x10
		[JsonProperty("p")]
		internal 丕万丑丗丏丟万东丟 Price; //Field offset: 0x18
		[JsonProperty("i")]
		internal List<OfferItem> Items; //Field offset: 0x20

		public 丏一且与丁丟丗且世() { }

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
	internal List<上丌一丆世丝丆丐三> Levels; //Field offset: 0x30

	public 丑丐丈丌上丏丞上丘() { }

}
