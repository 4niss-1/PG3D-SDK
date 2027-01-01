namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::Vip (113), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal class 东丆与丌丑丟丒世下
{
	internal class 丅丏且丘专与丟丙世
	{
		[JsonProperty("ut")]
		internal 丝且世丝丐业丏丂丟 UpdateTime; //Field offset: 0x10
		[JsonProperty("bi")]
		internal 丝且世丝丐业丏丂丟 ShowVipEndBannerInterval; //Field offset: 0x18
		[JsonProperty("c")]
		internal Dictionary<PlayerPaymentType, IntInterval> Cohorts; //Field offset: 0x20
		[JsonProperty("p")]
		internal List<丙丏七万业丈业丒丅> Promotions; //Field offset: 0x28

		public 丅丏且丘专与丟丙世() { }

	}

	internal class 丙丏七万业丈业丒丅
	{
		[JsonProperty("id")]
		internal int Id; //Field offset: 0x10
		[JsonProperty("st")]
		internal DateTime StartTime; //Field offset: 0x18
		[JsonProperty("et")]
		internal DateTime EndTime; //Field offset: 0x20
		[JsonProperty("tr")]
		internal 丝且世丝丐业丏丂丟 TimeRepeat; //Field offset: 0x28
		[JsonProperty("bg")]
		internal string Background; //Field offset: 0x30
		[JsonProperty("s")]
		internal Dictionary<PlayerPaymentType, int> Sale; //Field offset: 0x38
		[JsonProperty("p")]
		internal Dictionary<PlayerPaymentType, 丅万丟丂丆丙且一丂> Price; //Field offset: 0x40
		[JsonProperty("r")]
		internal Dictionary<PlayerPaymentType, 丅万丟丂丆丙且一丂> Reward; //Field offset: 0x48

		public 丙丏七万业丈业丒丅() { }

	}

	[JsonProperty("l")]
	internal int PlayerLevel; //Field offset: 0x10
	[JsonProperty("r")]
	internal List<丅万丟丂丆丙且一丂> Rewards; //Field offset: 0x18
	[JsonProperty("p")]
	internal 丅丏且丘专与丟丙世 Promotions; //Field offset: 0x20

	public 东丆与丌丑丟丒世下() { }

}
