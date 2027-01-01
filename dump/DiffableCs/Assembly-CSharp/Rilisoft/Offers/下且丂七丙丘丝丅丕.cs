namespace Rilisoft.Offers;

internal class 下且丂七丙丘丝丅丕
{
	internal class 与世与一丟业丝丆且
	{
		[JsonProperty("id")]
		internal int Id; //Field offset: 0x10
		[JsonProperty("p")]
		internal int Price; //Field offset: 0x14
		[JsonProperty("pp")]
		internal int BasePrice; //Field offset: 0x18
		[JsonProperty("s")]
		internal int Sale; //Field offset: 0x1C
		[JsonProperty("c")]
		internal List<丅万丟丂丆丙且一丂> Content; //Field offset: 0x20

		public 与世与一丟业丝丆且() { }

	}

	[JsonProperty("v")]
	internal int Version; //Field offset: 0x10
	[JsonProperty("pp")]
	internal int PaymentPeriod; //Field offset: 0x14
	[JsonProperty("lt")]
	internal int LifeTime; //Field offset: 0x18
	[JsonProperty("cd")]
	internal int AutomaticallyShowCooldown; //Field offset: 0x1C
	[JsonProperty("mlcd")]
	internal int MaxPlayerLevelCooldown; //Field offset: 0x20
	[JsonProperty("l")]
	internal List<int> AvailableForLevels; //Field offset: 0x28
	[JsonProperty("ich")]
	internal Dictionary<PlayerPaymentType, List<int>> InappsForCohorts; //Field offset: 0x30
	[JsonProperty("b")]
	internal List<与世与一丟业丝丆且> Bundles; //Field offset: 0x38

	public 下且丂七丙丘丝丅丕() { }

}
