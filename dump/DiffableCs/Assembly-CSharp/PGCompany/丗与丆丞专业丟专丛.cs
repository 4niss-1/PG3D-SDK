namespace PGCompany;

[JsonObject(MemberSerialization::OptIn (1))]
[世丞下丛不且专三丕(ConfigId::NoviceDoubleOffers (115), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 丗与丆丞专业丟专丛
{
	[JsonObject(MemberSerialization::OptIn (1))]
	internal class 丁不丄丑丁丌一丑三
	{
		[JsonProperty("id")]
		internal 丝且世丝丐业丏丂丟 Id; //Field offset: 0x10
		[JsonProperty("n")]
		internal string Name; //Field offset: 0x18
		[JsonProperty("lo")]
		internal 丝且世丝丐业丏丂丟 LevelOpen; //Field offset: 0x20
		[JsonProperty("lt")]
		internal 丝且世丝丐业丏丂丟 LifeTime; //Field offset: 0x28
		[JsonProperty("cd")]
		internal 丝且世丝丐业丏丂丟 CooldownInLobby; //Field offset: 0x30
		[JsonProperty("if")]
		internal List<丅万丟丂丆丙且一丂> ItemsFirst; //Field offset: 0x38
		[JsonProperty("pf")]
		internal 丝且世丝丐业丏丂丟 PriceFirst; //Field offset: 0x40
		[JsonProperty("sf")]
		internal 丝且世丝丐业丏丂丟 SaleFirst; //Field offset: 0x48
		[JsonProperty("of")]
		internal 丝且世丝丐业丏丂丟 OldPriceFirst; //Field offset: 0x50
		[JsonProperty("is")]
		internal List<丅万丟丂丆丙且一丂> ItemsSecond; //Field offset: 0x58
		[JsonProperty("ps")]
		internal 丝且世丝丐业丏丂丟 PriceSecond; //Field offset: 0x60
		[JsonProperty("ss")]
		internal 丝且世丝丐业丏丂丟 SaleSecond; //Field offset: 0x68
		[JsonProperty("os")]
		internal 丝且世丝丐业丏丂丟 OldPriceSecond; //Field offset: 0x70
		[JsonProperty("nw")]
		internal bool NeedWarning; //Field offset: 0x78
		[JsonProperty("b")]
		internal string Background; //Field offset: 0x80

		public 丁不丄丑丁丌一丑三() { }

	}

	[JsonProperty("os")]
	internal List<丁不丄丑丁丌一丑三> OfferSettings; //Field offset: 0x10

	public 丗与丆丞专业丟专丛() { }

}
