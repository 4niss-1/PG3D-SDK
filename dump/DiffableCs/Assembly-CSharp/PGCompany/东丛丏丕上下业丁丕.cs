namespace PGCompany;

[与丆一丟丌丑丄三丕(ConfigId::Promotions (91), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 东丛丏丕上下业丁丕
{
	public sealed class 万且丄上不下丈丞万
	{
		[JsonProperty("psp")]
		internal int PaymentStatePeriod; //Field offset: 0x10
		[JsonProperty("ps")]
		internal Dictionary<Int32, IntInterval> _intPaymentStates; //Field offset: 0x18
		[JsonIgnore]
		private Dictionary<PlayerPaymentType, IntInterval> 丑丆不丙专丄东丅丄; //Field offset: 0x20

		[JsonIgnore]
		internal Dictionary<PlayerPaymentType, IntInterval> 东丛丒下丟丙世丝一
		{
			internal get { } //Length: 444
			internal set { } //Length: 13
		}

		public 万且丄上不下丈丞万() { }

		internal void 丂丄且不万丒万丕丒(Dictionary<PlayerPaymentType, IntInterval> 丒丂丐丘丂三丅丐丕) { }

		internal Dictionary<PlayerPaymentType, IntInterval> 世世丝业不一专丙上() { }

	}

	public class 下丒丝下丙丑丁且丁
	{
		[JsonProperty("id")]
		internal 丅丂丈丄丆丟专丟万 Id; //Field offset: 0x10
		[JsonProperty("ds")]
		internal DateTime DateStart; //Field offset: 0x18
		[JsonProperty("de")]
		internal DateTime DateEnd; //Field offset: 0x20
		[JsonProperty("ti")]
		internal int TimerInterval; //Field offset: 0x28
		[JsonProperty("m")]
		internal 丅丂丈丄丆丟专丟万 Multiplier; //Field offset: 0x2C
		[JsonProperty("l")]
		internal 丅丂丈丄丆丟专丟万 Level; //Field offset: 0x34
		[JsonProperty("ml")]
		internal 丅丂丈丄丆丟专丟万 MaxLevel; //Field offset: 0x3C
		[JsonProperty("ot")]
		internal bool OneTime; //Field offset: 0x44
		[JsonProperty("cr")]
		internal Dictionary<Int32, List`1<Int32>> CurrencyReals; //Field offset: 0x48
		[JsonProperty("c")]
		internal List<PlayerPaymentType> Cohorts; //Field offset: 0x50
		[JsonProperty("st")]
		internal bool ShowTimer; //Field offset: 0x58
		[JsonProperty("fp")]
		internal bool ForcePriority; //Field offset: 0x59
		[JsonProperty("ex")]
		internal string Expression; //Field offset: 0x60
		[JsonIgnore]
		private bool 丂丗业丏不丝丟丄丗; //Field offset: 0x68
		[JsonIgnore]
		private 专丌七东丘不业上下<三丆丁丅不丈东业丟> 丙三丞丌丝一三专下; //Field offset: 0x70

		[JsonIgnore]
		internal 专丌七东丘不业上下<三丆丁丅不丈东业丟> 丌丂东丟丑丏与丅丏
		{
			internal get { } //Length: 196
		}

		public 下丒丝下丙丑丁且丁() { }

		internal 专丌七东丘不业上下<三丆丁丅不丈东业丟> 下丟业万丙丏丙不七() { }

	}

	[JsonProperty("ps")]
	internal Dictionary<String, 万且丄上不下丈丞万> PromotionsSettings; //Field offset: 0x10
	[JsonProperty("cs")]
	internal List<下丒丝下丙丑丁且丁> CurrencySales; //Field offset: 0x18
	[JsonProperty("pts")]
	internal List<丂丁丗丌丙不丛专不> PriceTierSettings; //Field offset: 0x20

	public 东丛丏丕上下业丁丕() { }

	internal 万且丄上不下丈丞万 丐丒万丐七丑丏丞专(string 丄世七丆与丏万丂丗) { }

}
