namespace PGCompany;

[与丆一丟丌丑丄三丕(ConfigId::DoubleOffers (109), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 不丐丝丐丆与丟丘丞
{
	public class 丁丌专专万丏东丁丏
	{
		[JsonProperty("ipf")]
		internal 丅丂丈丄丆丟专丟万 InappPriceFirst; //Field offset: 0x10
		[JsonProperty("sf")]
		internal 丅丂丈丄丆丟专丟万 SaleFirst; //Field offset: 0x18
		[JsonProperty("spf")]
		internal 丅丂丈丄丆丟专丟万 ShowPriceFirst; //Field offset: 0x20
		[JsonProperty("ips")]
		internal 丅丂丈丄丆丟专丟万 InappPriceSecond; //Field offset: 0x28
		[JsonProperty("ss")]
		internal 丅丂丈丄丆丟专丟万 SaleSecond; //Field offset: 0x30
		[JsonProperty("sps")]
		internal 丅丂丈丄丆丟专丟万 ShowPriceSecond; //Field offset: 0x38

		public 丁丌专专万丏东丁丏() { }

	}

	public class 与丅丙丁丅东三丝丘
	{
		[JsonProperty("itf")]
		internal List<String> ItemsFirst; //Field offset: 0x10
		[JsonProperty("its")]
		internal List<String> ItemsSeconds; //Field offset: 0x18

		public 与丅丙丁丅东三丝丘() { }

	}

	public struct 丑万丝丞丆世丗丆丐
	{
		[JsonProperty("st")]
		internal DateTime StartTime; //Field offset: 0x0
		[JsonProperty("et")]
		internal DateTime EndTime; //Field offset: 0x8
		[JsonProperty("tr")]
		internal 丅丂丈丄丆丟专丟万 TimeRepeat; //Field offset: 0x10
		[JsonProperty("d")]
		internal 丅丂丈丄丆丟专丟万 Duration; //Field offset: 0x18
		[JsonProperty("w")]
		internal 丅丂丈丄丆丟专丟万 NeedWarning; //Field offset: 0x20
		[JsonProperty("brt")]
		internal 丅丂丈丄丆丟专丟万 BannerRepeatTime; //Field offset: 0x28
		[JsonProperty("lo")]
		internal 丅丂丈丄丆丟专丟万 LevelOpen; //Field offset: 0x30

	}

	[JsonProperty("c")]
	internal 丑万丝丞丆世丗丆丐 Common; //Field offset: 0x10
	[JsonProperty("ch")]
	internal Dictionary<PlayerPaymentType, 丁丌专专万丏东丁丏> CohortsSettings; //Field offset: 0x48
	[JsonProperty("pc")]
	internal Dictionary<Int32, List`1<与丅丙丁丅东三丝丘>> Packs; //Field offset: 0x50
	[JsonProperty("ai")]
	internal Dictionary<Int32, Dictionary`2<String, List`1<七丗丛丁丗与三不万>>> AvailableItems; //Field offset: 0x58

	public 不丐丝丐丆与丟丘丞() { }

}
