namespace PGCompany;

[世丞下丛不且专三丕(ConfigId::Promotions (91), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 丈七东丙丁丕丆丂丈
{
	internal class 丂不丂下七丞丂丌七
	{
		[JsonProperty("id")]
		internal 丝且世丝丐业丏丂丟 Id; //Field offset: 0x10
		[JsonProperty("ds")]
		internal DateTime DateStart; //Field offset: 0x18
		[JsonProperty("de")]
		internal DateTime DateEnd; //Field offset: 0x20
		[JsonProperty("ti")]
		internal int TimerInterval; //Field offset: 0x28
		[JsonProperty("m")]
		internal 丝且世丝丐业丏丂丟 Multiplier; //Field offset: 0x2C
		[JsonProperty("l")]
		internal 丝且世丝丐业丏丂丟 Level; //Field offset: 0x34
		[JsonProperty("ml")]
		internal 丝且世丝丐业丏丂丟 MaxLevel; //Field offset: 0x3C
		[JsonProperty("ot")]
		internal bool OneTime; //Field offset: 0x44
		[JsonProperty("cr")]
		internal Dictionary<int, List<int>> CurrencyReals; //Field offset: 0x48
		[JsonProperty("c")]
		internal List<PlayerPaymentType> Cohorts; //Field offset: 0x50
		[JsonProperty("st")]
		internal bool ShowTimer; //Field offset: 0x58
		[JsonProperty("fp")]
		internal bool ForcePriority; //Field offset: 0x59
		[JsonProperty("ex")]
		internal string Expression; //Field offset: 0x60
		[JsonIgnore]
		private bool 丁下丟丑丅丟丏丙丏; //Field offset: 0x68
		[JsonIgnore]
		private 东丕不丟上三丛丕上<丐丟丈万丁不与丝丘> 丝丏万丒丂丞万与丞; //Field offset: 0x70

		[JsonIgnore]
		internal 东丕不丟上三丛丕上<丐丟丈万丁不与丝丘> 丁丕业丑丝丟丘丐丟
		{
			 get { } //Length: 196
		}

		public 丂不丂下七丞丂丌七() { }

		internal 东丕不丟上三丛丕上<丐丟丈万丁不与丝丘> 不丈丐丕丁丏上丏丂() { }

	}

	internal sealed class 丙丏七万业丈业丒丅
	{
		[JsonProperty("psp")]
		internal int PaymentStatePeriod; //Field offset: 0x10
		[JsonProperty("ps")]
		internal Dictionary<int, IntInterval> _intPaymentStates; //Field offset: 0x18
		[JsonIgnore]
		private Dictionary<PlayerPaymentType, IntInterval> 万丅丘丁世丒丁世世; //Field offset: 0x20

		[JsonIgnore]
		internal Dictionary<PlayerPaymentType, IntInterval> 丟丛丟下丙丕丟上丕
		{
			 get { } //Length: 444
			 set { } //Length: 13
		}

		public 丙丏七万业丈业丒丅() { }

		internal Dictionary<PlayerPaymentType, IntInterval> 丄丈丙丑与丙丆丒丁() { }

		internal void 三丂丞万东丒三三丙(Dictionary<PlayerPaymentType, IntInterval> 丁丗世下七丒丑丏丒) { }

	}

	[JsonProperty("ps")]
	internal Dictionary<string, 丙丏七万业丈业丒丅> PromotionsSettings; //Field offset: 0x10
	[JsonProperty("cs")]
	internal List<丂不丂下七丞丂丌七> CurrencySales; //Field offset: 0x18
	[JsonProperty("pts")]
	internal List<丐东丐丘七丝万丄不> PriceTierSettings; //Field offset: 0x20

	public 丈七东丙丁丕丆丂丈() { }

	internal 丙丏七万业丈业丒丅 丙业上丑不专丂丝丗(string 丘丑丈丗丂万下丞七) { }

}
