namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::TemporaryWeapons (262), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 东丄丙不丑丝丒三丑
{
	public sealed class 七七丄一世丝丕丐丁 : JsonConverter
	{

		public 七七丄一世丝丕丐丁() { }

		public virtual bool CanConvert(Type 丆万丞且丝万丛丞丑) { }

		public virtual object ReadJson(JsonReader 丑丙丙丄世丑业丈一, Type 丆万丞且丝万丛丞丑, object 东下不丏丄丆丏丏丙, JsonSerializer 七丝丌与一万丟三丈) { }

		public virtual void WriteJson(JsonWriter 世丁与且丌丆丞世丟, object 丒丂丐丘丂三丅丐丕, JsonSerializer 七丝丌与一万丟三丈) { }

	}

	public sealed class 七世丅东丞东丗上丐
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
		internal 丄与丘与丁丅丅丛丑 RenewPrice; //Field offset: 0x28
		[JsonProperty(PropertyName = "bp", NullValueHandling = NullValueHandling::Ignore (1))]
		internal 丄与丘与丁丅丅丛丑 BuyoutPrice; //Field offset: 0x30
		[JsonProperty(PropertyName = "op", NullValueHandling = NullValueHandling::Ignore (1))]
		internal 丄与丘与丁丅丅丛丑 OfferPrice; //Field offset: 0x38
		[JsonProperty(PropertyName = "alt", NullValueHandling = NullValueHandling::Ignore (1))]
		internal List<丅一业一三丌万不七> AlternativeReward; //Field offset: 0x40

		public 七世丅东丞东丗上丐() { }

		internal bool 丐七不丛下一丘上丑(int 不一上丙下丛世丛业) { }

		internal bool 丑丆丁下上丁且丒丞() { }

		internal bool 业一丂丑一丝且丂业(int 不一上丙下丛世丛业) { }

	}

	[JsonConverter(typeof(七七丄一世丝丕丐丁))]
	public sealed class 丄与丘与丁丅丅丛丑
	{
		internal int 不七万下上上万丙下; //Field offset: 0x10
		internal int 丙丐东下丝丘丗丈丗; //Field offset: 0x14
		private string 丅七丛丝不丘丞丛且; //Field offset: 0x18

		internal string 一丒丑丗丕丝万丐丟
		{
			internal get { } //Length: 116
			internal set { } //Length: 35
		}

		public 丄与丘与丁丅丅丛丑() { }

		internal string 一一丌丌丝一且不不() { }

		internal string 七丝业上丄丐丑七东() { }

		internal bool 丐丛丝与东一东丐丒() { }

		internal void 专丙丂业世丛与万世(string 丒丂丐丘丂三丅丐丕) { }

		internal static 丄与丘与丁丅丅丛丑 东上丛专东丛丗丐丙(string 丂丙丞丄丗丌丗丆业) { }

	}

	public sealed class 丅一业一三丌万不七
	{
		[JsonProperty("i")]
		internal int ItemIndex; //Field offset: 0x10
		[JsonProperty("c")]
		internal int Count; //Field offset: 0x14

		public 丅一业一三丌万不七() { }

	}

	[CompilerGenerated]
	private sealed class 丅丗丙丗专丘三下丕
	{
		public int weaponIndex; //Field offset: 0x10

		public 丅丗丙丗专丘三下丕() { }

		internal bool 东且丈丌丑丅专丝丑(七世丅东丞东丗上丐 candidate) { }

	}

	[CompilerGenerated]
	private sealed class 上东下七上丛丏一东
	{
		public int temporaryWeaponId; //Field offset: 0x10

		public 上东下七上丛丏一东() { }

		internal bool 丁与丐丞三丞业丂业(七世丅东丞东丗上丐 candidate) { }

	}

	internal const int 专丄丙丛上丗丕且丒; //Field offset: 0x0
	[JsonProperty("tw")]
	internal List<七世丅东丞东丗上丐> Weapons; //Field offset: 0x10
	[JsonProperty("ww")]
	internal int ExpiryWindowHours; //Field offset: 0x18
	[JsonProperty("ph")]
	internal int PushBeforeEndHours; //Field offset: 0x1C

	public 东丄丙不丑丝丒三丑() { }

	internal bool 丆丌丌丞丂丛丑丆三(int 丗丘丄丄丁丘业丟丂, out 七世丅东丞东丗上丐 世丑丁七丞三上丙丌) { }

	private bool 丘东丅三与丛上七丙(Predicate<七世丅东丞东丗上丐> 不丒上七世丆专丁丒, out 七世丅东丞东丗上丐 世丑丁七丞三上丙丌) { }

	internal bool 业万不丅丗丈一丝三(int 丛丞丘丒丒丛东丂丕, out 七世丅东丞东丗上丐 世丑丁七丞三上丙丌) { }

	internal static bool 丛丁世丑丌下丈下丄(东丄丙不丑丝丒三丑 东丄一丛上与丝丗丙) { }

}
