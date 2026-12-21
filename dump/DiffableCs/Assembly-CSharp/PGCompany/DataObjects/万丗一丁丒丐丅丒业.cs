namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::Refund (156), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 万丗一丁丒丐丅丒业
{
	public class 丁专丏丁丐丝万专丁
	{
		[JsonProperty("i")]
		internal 丅丂丈丄丆丟专丟万 Item; //Field offset: 0x10
		[JsonProperty("p")]
		internal 万丛世且丄丗丗东丆 GemsPrice; //Field offset: 0x18

		public 丁专丏丁丐丝万专丁() { }

	}

	public class 丈丄万丒丘丝一与且
	{
		[JsonProperty("rp")]
		internal 丅丂丈丄丆丟专丟万 RefundPeriod; //Field offset: 0x10
		[JsonProperty("ar")]
		internal 丅丂丈丄丆丟专丟万 AggregateRefund; //Field offset: 0x18
		[JsonProperty("rb")]
		internal 丅丂丈丄丆丟专丟万 RefundsForBan; //Field offset: 0x20
		[JsonProperty("dbf")]
		internal 丅丂丈丄丆丟专丟万 DebtForBlockFeature; //Field offset: 0x28
		[JsonProperty("gd")]
		internal 丅丂丈丄丆丟专丟万 GemsForDollar; //Field offset: 0x30

		public 丈丄万丒丘丝一与且() { }

	}

	[JsonProperty("c")]
	internal 丈丄万丒丘丝一与且 CommonSettings; //Field offset: 0x10
	[JsonProperty("cs")]
	internal List<丁专丏丁丐丝万专丁> ConvertationSettings; //Field offset: 0x18

	public 万丗一丁丒丐丅丒业() { }

}
