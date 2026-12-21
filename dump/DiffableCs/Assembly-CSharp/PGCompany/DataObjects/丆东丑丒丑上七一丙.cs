namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::Vip (113), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal class 丆东丑丒丑上七一丙
{
	public class 万且丄上不下丈丞万
	{
		[JsonProperty("id")]
		internal int Id; //Field offset: 0x10
		[JsonProperty("st")]
		internal DateTime StartTime; //Field offset: 0x18
		[JsonProperty("et")]
		internal DateTime EndTime; //Field offset: 0x20
		[JsonProperty("tr")]
		internal 丅丂丈丄丆丟专丟万 TimeRepeat; //Field offset: 0x28
		[JsonProperty("bg")]
		internal string Background; //Field offset: 0x30
		[JsonProperty("s")]
		internal Dictionary<PlayerPaymentType, Int32> Sale; //Field offset: 0x38
		[JsonProperty("p")]
		internal Dictionary<PlayerPaymentType, 七丗丛丁丗与三不万> Price; //Field offset: 0x40
		[JsonProperty("r")]
		internal Dictionary<PlayerPaymentType, 七丗丛丁丗与三不万> Reward; //Field offset: 0x48

		public 万且丄上不下丈丞万() { }

	}

	public class 与丒丅丕丕丙丛上世
	{
		[JsonProperty("ut")]
		internal 丅丂丈丄丆丟专丟万 UpdateTime; //Field offset: 0x10
		[JsonProperty("bi")]
		internal 丅丂丈丄丆丟专丟万 ShowVipEndBannerInterval; //Field offset: 0x18
		[JsonProperty("c")]
		internal Dictionary<PlayerPaymentType, IntInterval> Cohorts; //Field offset: 0x20
		[JsonProperty("p")]
		internal List<万且丄上不下丈丞万> Promotions; //Field offset: 0x28

		public 与丒丅丕丕丙丛上世() { }

	}

	[JsonProperty("l")]
	internal int PlayerLevel; //Field offset: 0x10
	[JsonProperty("r")]
	internal List<七丗丛丁丗与三不万> Rewards; //Field offset: 0x18
	[JsonProperty("p")]
	internal 与丒丅丕丕丙丛上世 Promotions; //Field offset: 0x20

	public 丆东丑丒丑上七一丙() { }

}
