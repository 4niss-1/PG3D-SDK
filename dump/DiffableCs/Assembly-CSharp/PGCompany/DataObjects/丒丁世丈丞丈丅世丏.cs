namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::Refund (156), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 丒丁世丈丞丈丅世丏
{
	internal class 上三丗丏丑与七专丄
	{
		[JsonProperty("i")]
		internal 丝且世丝丐业丏丂丟 Item; //Field offset: 0x10
		[JsonProperty("p")]
		internal 丏三一丌丞下丝丘且 GemsPrice; //Field offset: 0x18

		public 上三丗丏丑与七专丄() { }

	}

	internal class 丞三不丁不丛万丂且
	{
		[JsonProperty("rp")]
		internal 丝且世丝丐业丏丂丟 RefundPeriod; //Field offset: 0x10
		[JsonProperty("ar")]
		internal 丝且世丝丐业丏丂丟 AggregateRefund; //Field offset: 0x18
		[JsonProperty("rb")]
		internal 丝且世丝丐业丏丂丟 RefundsForBan; //Field offset: 0x20
		[JsonProperty("dbf")]
		internal 丝且世丝丐业丏丂丟 DebtForBlockFeature; //Field offset: 0x28
		[JsonProperty("gd")]
		internal 丝且世丝丐业丏丂丟 GemsForDollar; //Field offset: 0x30

		public 丞三不丁不丛万丂且() { }

	}

	[JsonProperty("c")]
	internal 丞三不丁不丛万丂且 CommonSettings; //Field offset: 0x10
	[JsonProperty("cs")]
	internal List<上三丗丏丑与七专丄> ConvertationSettings; //Field offset: 0x18

	public 丒丁世丈丞丈丅世丏() { }

}
