namespace PGCompany.DataObjects;

internal sealed class 下东不丙一丈丆丒与
{
	internal sealed class 丁下丒且三丐丌丝丄
	{
		[JsonConverter(typeof(丝不上上丌七下七世))]
		[JsonProperty("s")]
		internal 丝且世丝丐业丏丂丟 SecondAfterStart; //Field offset: 0x10
		[JsonProperty("c")]
		internal 丝且世丝丐业丏丂丟 PurchasedCount; //Field offset: 0x18

		public 丁下丒且三丐丌丝丄() { }

	}

	internal sealed class 不丌丐业丕东东世丙
	{
		[JsonConverter(typeof(丝不上上丌七下七世))]
		[JsonProperty("s")]
		internal 丝且世丝丐业丏丂丟 SecondAfterStart; //Field offset: 0x10
		[JsonProperty("c")]
		internal 丝且世丝丐业丏丂丟 PriceCount; //Field offset: 0x18

		public 不丌丐业丕东东世丙() { }

	}

	[JsonProperty("i")]
	internal 丝且世丝丐业丏丂丟 Index; //Field offset: 0x10
	[JsonProperty("spr")]
	internal List<不丌丐业丕东东世丙> SchedulePrices; //Field offset: 0x18
	[JsonProperty("spu")]
	internal List<丁下丒且三丐丌丝丄> SchedulePurchases; //Field offset: 0x20

	public 下东不丙一丈丆丒与() { }

}
