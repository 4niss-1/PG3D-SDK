namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::TemporaryWeapons (262), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 丂丆专万专丟丌一丆
{
	internal sealed class 一世丐业丐与东丁丞 : JsonConverter
	{

		public 一世丐业丐与东丁丞() { }

		public override bool CanConvert(Type 且丆丘丞丗丙丂丙丙) { }

		public override object ReadJson(JsonReader 且丆丂七且与专丑不, Type 且丆丘丞丗丙丂丙丙, object 丑与丂一三上丙专丌, JsonSerializer 丒丌业万丒一三丌丆) { }

		public override void WriteJson(JsonWriter 且万下专丈丙丒丝丈, object 丁丗世下七丒丑丏丒, JsonSerializer 丒丌业万丒一三丌丆) { }

	}

	[CompilerGenerated]
	private sealed class 丂专万且丁七专专与
	{
		public int weaponIndex; //Field offset: 0x10

		public 丂专万且丁七专专与() { }

		internal bool 丏世丙不丁下七专丁(丕丗业东丟上丟丙万 candidate) { }

	}

	[CompilerGenerated]
	private sealed class 丈下丙丕丆上世丕上
	{
		public int temporaryWeaponId; //Field offset: 0x10

		public 丈下丙丕丆上世丕上() { }

		internal bool 且专丈与丕丈不上一(丕丗业东丟上丟丙万 candidate) { }

	}

	internal sealed class 丒丁一世丁七东丆丈
	{
		[JsonProperty("i")]
		internal int ItemIndex; //Field offset: 0x10
		[JsonProperty("c")]
		internal int Count; //Field offset: 0x14

		public 丒丁一世丁七东丆丈() { }

	}

	[JsonConverter(typeof(一世丐业丐与东丁丞))]
	internal sealed class 丒下丒丁专丕下万东
	{
		internal int 业东且与丝专丑丒七; //Field offset: 0x10
		internal int 一丞丆丏专丅三丈丒; //Field offset: 0x14
		private string 一七丂丗丛丘丛丁丞; //Field offset: 0x18

		internal string 与丂且丈且丙丆上丕
		{
			 get { } //Length: 116
			 set { } //Length: 35
		}

		public 丒下丒丁专丕下万东() { }

		internal string 丑丂业与丐丄丑丂专() { }

		internal bool 丒且丛且丏上上丙三() { }

		internal void 且三丘丕不七丟丏不(string 丁丗世下七丒丑丏丒) { }

		internal static 丒下丒丁专丕下万东 丘丙丒丄丏东丟丆丝(string 且七丕丏丒丅丝七丑) { }

		internal string 丟丐三丐丅丘丑与丏() { }

	}

	internal sealed class 丕丗业东丟上丟丙万
	{
		[JsonProperty("id")]
		internal int Id; //Field offset: 0x10
		[JsonProperty("w")]
		internal int WeaponIndex; //Field offset: 0x14
		[JsonProperty("h")]
		internal int DurationHours; //Field offset: 0x18
		[JsonProperty(PropertyName = "rn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool Renewable; //Field offset: 0x1C
		[JsonProperty(PropertyName = "rl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int RenewLimit; //Field offset: 0x20
		[JsonProperty(PropertyName = "rp", NullValueHandling = NullValueHandling::Ignore (1))]
		internal 丒下丒丁专丕下万东 RenewPrice; //Field offset: 0x28
		[JsonProperty(PropertyName = "bp", NullValueHandling = NullValueHandling::Ignore (1))]
		internal 丒下丒丁专丕下万东 BuyoutPrice; //Field offset: 0x30
		[JsonProperty(PropertyName = "op", NullValueHandling = NullValueHandling::Ignore (1))]
		internal 丒下丒丁专丕下万东 OfferPrice; //Field offset: 0x38
		[JsonProperty(PropertyName = "alt", NullValueHandling = NullValueHandling::Ignore (1))]
		internal List<丒丁一世丁七东丆丈> AlternativeReward; //Field offset: 0x40

		public 丕丗业东丟上丟丙万() { }

		internal bool 且七世丕丝三世丄上() { }

		internal bool 丘丐丗丌丈丅不丅三(int 丏丞丛万上且丅一万) { }

		internal bool 丟丝丕丙丟丝丄与丆(int 丏丞丛万上且丅一万) { }

	}

	internal const int 丝不丝七丞丅丅丞三; //Field offset: 0x0
	[JsonProperty("tw")]
	internal List<丕丗业东丟上丟丙万> Weapons; //Field offset: 0x10
	[JsonProperty("ww")]
	internal int ExpiryWindowHours; //Field offset: 0x18
	[JsonProperty("ph")]
	internal int PushBeforeEndHours; //Field offset: 0x1C

	public 丂丆专万专丟丌一丆() { }

	internal static bool 丈丁七丙丝丝丟丄上(丂丆专万专丟丌一丆 丈丑丛且丌丄上东丄) { }

	internal bool 丐丌丟丑不丄丒丕丐(int 丞一丙丐业不丝丐丟, out 丕丗业东丟上丟丙万 丕丂丌上丕不专丆丐) { }

	internal bool 丗下丑上丁丆丄丑丁(int 丈丛丆丕东专业丛丗, out 丕丗业东丟上丟丙万 丕丂丌上丕不专丆丐) { }

	private bool 业东丌业丅丈专丄丛(Predicate<丕丗业东丟上丟丙万> 下一不丏丟丗丈丙丂, out 丕丗业东丟上丟丙万 丕丂丌上丕不专丆丐) { }

}
