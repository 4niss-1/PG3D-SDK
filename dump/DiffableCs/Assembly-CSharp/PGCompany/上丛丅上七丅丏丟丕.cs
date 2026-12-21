namespace PGCompany;

internal class 上丛丅上七丅丏丟丕
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丞丟东丕丞下一丛丘, ItemRecord> <>9__8_0; //Field offset: 0x8
		public static Func<ItemRecord, Boolean> <>9__8_1; //Field offset: 0x10
		public static Func<KeyValuePair`2<CategoryNames, Single>, Single> <>9__8_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool 丂丑不不七丄丁世三(ItemRecord w) { }

		internal ItemRecord 丂丝丕与丛上东丄丞(丞丟东丕丞下一丛丘 w) { }

		internal float 丗丐丙丈上东世丟丘(KeyValuePair<CategoryNames, Single> kv) { }

	}

	public class GenerationPropertyes
	{
		[JsonProperty("rules")]
		internal List<GenerationRule> Rules; //Field offset: 0x10

		public GenerationPropertyes() { }

	}

	public class GenerationRule
	{
		[JsonProperty("ls")]
		internal int FromLevel; //Field offset: 0x10
		[JsonProperty("le")]
		internal int ToLevel; //Field offset: 0x14
		[JsonProperty("m_c")]
		internal int Count; //Field offset: 0x18
		[JsonConverter(typeof(StringEnumConverter))]
		[JsonProperty("m_t")]
		internal 丕丅七丙万丒丄丈丛 RandomType; //Field offset: 0x1C
		[JsonProperty("m_up")]
		internal int ModuleUp; //Field offset: 0x20
		[JsonConverter(typeof(StringEnumConverter))]
		[JsonProperty("cat")]
		internal 与丟专世不专丆丕丁 Category; //Field offset: 0x24

		public GenerationRule() { }

	}

	[CompilerGenerated]
	private sealed class 丈丈丏丐丗且丟丕丗
	{
		public List<ModuleCategory> possibleModuleCategoryes; //Field offset: 0x10
		public List<ModuleType> possibleTypes; //Field offset: 0x18

		public 丈丈丏丐丗且丟丕丗() { }

		internal bool 业丛丅丐丐三东万不(ModuleData m) { }

	}

	[CompilerGenerated]
	private sealed class 上东下七上丛丏一东
	{
		public List<ModuleType> result; //Field offset: 0x10

		public 上东下七上丛丏一东() { }

		internal void 丄东丝专万丑丙丌丌(ModuleType t) { }

	}

	public enum 与丟专世不专丆丕丁 : int
	{
		none = 0,
		gun_any_category = 1,
		gun_favorite_1 = 2,
		gun_favorite_2 = 3,
		armor = 4,
		craft_currency = 5,
		coins = 6,
	}

	public enum 丕丅七丙万丒丄丈丛 : int
	{
		none = 0,
		element = 1,
		all = 2,
	}

	private static bool 丂丒丈且丟丒一丄丌; //Field offset: 0x0
	private static bool 一丁丈丒万丂上丄丈; //Field offset: 0x1
	private static List<KeyValuePair`2<CategoryNames, Single>> 丌东丙丅与世丆丛东; //Field offset: 0x8

	private static 上丛丅上七丅丏丟丕() { }

	public 上丛丅上七丅丏丟丕() { }

	internal static List<KeyValuePair`2<CategoryNames, Single>> 万上丂丛业专丄下专() { }

	private static List<ModuleType> 丗丑丒世上丞七丝丂(丕丅七丙万丒丄丈丛 与不不专七且丈丈下) { }

	private static List<OfferItem> 且丁丗丛丈丒不丟三(GenerationRule 专丛东一丂丂丐丁不, List<ModuleData> 世丅丏丙丅丛丒丑七) { }

	internal static List<OfferItem> 业丆且丅丂且不专丘(GenerationPropertyes 丑世世丄丄东丟丏丘, List<ModuleData> 世丅丏丙丅丛丒丑七) { }

	private static List<ModuleCategory> 东丂丘三丛丝三下丅(与丟专世不专丆丕丁 丏丅丗下不上世一丂) { }

	private static List<OfferItem> 丞丑下丌丗一丘丗丙(GenerationPropertyes 丑世世丄丄东丟丏丘, List<ModuleData> 世丅丏丙丅丛丒丑七) { }

}
