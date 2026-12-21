namespace PGCompany.DataObjects;

internal sealed class 丏七世与与丏丄丒东
{
	public sealed class 万丒业丒丈丗丒丘东
	{
		[JsonConverter(typeof(丄丆丏上且丟业与丅))]
		[JsonProperty("s")]
		internal 丅丂丈丄丆丟专丟万 SecondAfterStart; //Field offset: 0x10
		[JsonProperty("c")]
		internal 丅丂丈丄丆丟专丟万 PurchasedCount; //Field offset: 0x18

		public 万丒业丒丈丗丒丘东() { }

	}

	public sealed class 不丝丗东丑丄丐三丌
	{
		[JsonConverter(typeof(丄丆丏上且丟业与丅))]
		[JsonProperty("s")]
		internal 丅丂丈丄丆丟专丟万 SecondAfterStart; //Field offset: 0x10
		[JsonProperty("c")]
		internal 丅丂丈丄丆丟专丟万 PriceCount; //Field offset: 0x18

		public 不丝丗东丑丄丐三丌() { }

	}

	[JsonProperty("i")]
	internal 丅丂丈丄丆丟专丟万 Index; //Field offset: 0x10
	[JsonProperty("spr")]
	internal List<不丝丗东丑丄丐三丌> SchedulePrices; //Field offset: 0x18
	[JsonProperty("spu")]
	internal List<万丒业丒丈丗丒丘东> SchedulePurchases; //Field offset: 0x20

	public 丏七世与与丏丄丒东() { }

}
