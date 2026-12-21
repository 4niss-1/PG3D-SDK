namespace PGCompany;

[JsonObject(MemberSerialization::OptIn (1))]
[与丆一丟丌丑丄三丕(ConfigId::NoviceDoubleOffers (115), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 丙不三丞丗东丒丅世
{
	[JsonObject(MemberSerialization::OptIn (1))]
	public class 丐丆丛且丙丛丆丘丌
	{
		[JsonProperty("id")]
		internal 丅丂丈丄丆丟专丟万 Id; //Field offset: 0x10
		[JsonProperty("n")]
		internal string Name; //Field offset: 0x18
		[JsonProperty("lo")]
		internal 丅丂丈丄丆丟专丟万 LevelOpen; //Field offset: 0x20
		[JsonProperty("lt")]
		internal 丅丂丈丄丆丟专丟万 LifeTime; //Field offset: 0x28
		[JsonProperty("cd")]
		internal 丅丂丈丄丆丟专丟万 CooldownInLobby; //Field offset: 0x30
		[JsonProperty("if")]
		internal List<七丗丛丁丗与三不万> ItemsFirst; //Field offset: 0x38
		[JsonProperty("pf")]
		internal 丅丂丈丄丆丟专丟万 PriceFirst; //Field offset: 0x40
		[JsonProperty("sf")]
		internal 丅丂丈丄丆丟专丟万 SaleFirst; //Field offset: 0x48
		[JsonProperty("of")]
		internal 丅丂丈丄丆丟专丟万 OldPriceFirst; //Field offset: 0x50
		[JsonProperty("is")]
		internal List<七丗丛丁丗与三不万> ItemsSecond; //Field offset: 0x58
		[JsonProperty("ps")]
		internal 丅丂丈丄丆丟专丟万 PriceSecond; //Field offset: 0x60
		[JsonProperty("ss")]
		internal 丅丂丈丄丆丟专丟万 SaleSecond; //Field offset: 0x68
		[JsonProperty("os")]
		internal 丅丂丈丄丆丟专丟万 OldPriceSecond; //Field offset: 0x70
		[JsonProperty("nw")]
		internal bool NeedWarning; //Field offset: 0x78
		[JsonProperty("b")]
		internal string Background; //Field offset: 0x80

		public 丐丆丛且丙丛丆丘丌() { }

	}

	[JsonProperty("os")]
	internal List<丐丆丛且丙丛丆丘丌> OfferSettings; //Field offset: 0x10

	public 丙不三丞丗东丒丅世() { }

}
