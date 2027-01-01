namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::CardRoulette (168), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 不下丑丏东丝丅丅丂
{
	internal class 下专丝丅东丒丙七丐
	{
		[JsonProperty("i")]
		internal 丝且世丝丐业丏丂丟 Index; //Field offset: 0x10
		[JsonProperty("c")]
		internal List<丞万丛七丆上丟丆丟> RewardSettings; //Field offset: 0x18

		public 下专丝丅东丒丙七丐() { }

	}

	internal class 丐万世下丈丞专与丆
	{
		[JsonProperty("i")]
		internal 丝且世丝丐业丏丂丟 UniqueId; //Field offset: 0x10
		[JsonProperty("s")]
		internal string Style; //Field offset: 0x18
		[JsonProperty("sd")]
		internal DateTime StartDate; //Field offset: 0x20
		[JsonProperty("ed")]
		internal DateTime EndDate; //Field offset: 0x28
		[JsonProperty("lo")]
		internal 丝且世丝丐业丏丂丟 LevelOpen; //Field offset: 0x30
		[JsonProperty("d")]
		internal 丝且世丝丐业丏丂丟 FirstOpenDiscount; //Field offset: 0x38
		[JsonProperty("p", ItemConverterType = typeof(丘丞万且丆丌丘且丟))]
		internal List<丅万丟丂丆丙且一丂> OpenPrices; //Field offset: 0x40
		[JsonProperty("c")]
		internal List<丝且世丝丐业丏丂丟> ChestIds; //Field offset: 0x48
		[JsonProperty("a")]
		internal List<丝且世丝丐业丏丂丟> AttributeIds; //Field offset: 0x50
		[JsonProperty("cs")]
		internal List<下专丝丅东丒丙七丐> ChestSettings; //Field offset: 0x58

		public 丐万世下丈丞专与丆() { }

	}

	internal class 丞万丛七丆上丟丆丟
	{
		[JsonProperty("ci")]
		internal 丝且世丝丐业丏丂丟 CellId; //Field offset: 0x10
		[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
		[JsonProperty("i")]
		internal 丅万丟丂丆丙且一丂 Item; //Field offset: 0x18
		[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
		[JsonProperty("ai", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal 丅万丟丂丆丙且一丂 AlterItem; //Field offset: 0x58
		[JsonProperty("dc")]
		internal 丏三一丌丞下丝丘且 DropChance; //Field offset: 0x98
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal bool Previewed; //Field offset: 0xAC
		[JsonProperty("sp", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal bool ShowInPreview; //Field offset: 0xAD
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal bool Cool; //Field offset: 0xAE
		[DefaultValue(null)]
		[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
		internal string Expression; //Field offset: 0xB0

		public 丞万丛七丆上丟丆丟() { }

	}

	[JsonProperty("s")]
	internal List<丐万世下丈丞专与丆> RouletteSettings; //Field offset: 0x10

	public 不下丑丏东丝丅丅丂() { }

}
