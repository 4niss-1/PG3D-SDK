namespace PGCompany;

internal class 上七丘世万且世七一
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丄丗且丘丞东三上丝, ItemRecord> <>9__8_0; //Field offset: 0x8
		public static Func<ItemRecord, bool> <>9__8_1; //Field offset: 0x10
		public static Func<KeyValuePair<CategoryNames, float>, float> <>9__8_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool 丗且不七一与丕丈万(ItemRecord w) { }

		internal float 丛世七丗专丈丌丏丗(KeyValuePair<CategoryNames, float> kv) { }

		internal ItemRecord 丝丙上丗与丝丘丛且(丄丗且丘丞东三上丝 w) { }

	}

	internal class GenerationPropertyes
	{
		[JsonProperty("rules")]
		internal List<GenerationRule> Rules; //Field offset: 0x10

		public GenerationPropertyes() { }

	}

	internal class GenerationRule
	{
		[JsonProperty("ls")]
		internal int FromLevel; //Field offset: 0x10
		[JsonProperty("le")]
		internal int ToLevel; //Field offset: 0x14
		[JsonProperty("m_c")]
		internal int Count; //Field offset: 0x18
		[JsonConverter(typeof(StringEnumConverter))]
		[JsonProperty("m_t")]
		internal 丐丞丅丘与七丅丁丌 RandomType; //Field offset: 0x1C
		[JsonProperty("m_up")]
		internal int ModuleUp; //Field offset: 0x20
		[JsonConverter(typeof(StringEnumConverter))]
		[JsonProperty("cat")]
		internal 丑万丌丝丄下丁丄丅 Category; //Field offset: 0x24

		public GenerationRule() { }

	}

	[CompilerGenerated]
	private sealed class 丈下丙丕丆上世丕上
	{
		public List<ModuleType> result; //Field offset: 0x10

		public 丈下丙丕丆上世丕上() { }

		internal void 丟上丁万丛丈专一一(ModuleType t) { }

	}

	internal enum 丐丞丅丘与七丅丁丌
	{
		none = 0,
		element = 1,
		all = 2,
	}

	internal enum 丑万丌丝丄下丁丄丅
	{
		none = 0,
		gun_any_category = 1,
		gun_favorite_1 = 2,
		gun_favorite_2 = 3,
		armor = 4,
		craft_currency = 5,
		coins = 6,
	}

	[CompilerGenerated]
	private sealed class 丙下且七丞一丛丏丄
	{
		public List<ModuleCategory> possibleModuleCategoryes; //Field offset: 0x10
		public List<ModuleType> possibleTypes; //Field offset: 0x18

		public 丙下且七丞一丛丏丄() { }

		internal bool 丕丕东丛丑丏一万世(ModuleData m) { }

	}

	private static bool 丟丏丈丒丁且丄丟丝; //Field offset: 0x0
	private static bool 丐丕丞丕万丙丏万丌; //Field offset: 0x1
	private static List<KeyValuePair<CategoryNames, float>> 世丈丂丛丘丈丄丂且; //Field offset: 0x8

	private static 上七丘世万且世七一() { }

	public 上七丘世万且世七一() { }

	internal static List<OfferItem> 丈丗丐下丏七专丏且(GenerationPropertyes 丟世丛丐不丈丝上丙, List<ModuleData> 丕丒三东丒丌丘世七) { }

	private static List<OfferItem> 与丄下丛丆丅东业丈(GenerationRule 且专丂丙丝东三丙丛, List<ModuleData> 丕丒三东丒丌丘世七) { }

	private static List<ModuleType> 丏丞专丟丌万与丙丄(丐丞丅丘与七丅丁丌 丑丅丌丕丑丞丕一丅) { }

	private static List<ModuleCategory> 丙丞丝丒专丂专丁七(丑万丌丝丄下丁丄丅 丒丞丙专丂东丂上丑) { }

	internal static List<KeyValuePair<CategoryNames, float>> 丝丆业丄丛丛世丈下() { }

	private static List<OfferItem> 丝下丙七丕丝丑丌下(GenerationPropertyes 丟世丛丐不丈丝上丙, List<ModuleData> 丕丒三东丒丌丘世七) { }

}
