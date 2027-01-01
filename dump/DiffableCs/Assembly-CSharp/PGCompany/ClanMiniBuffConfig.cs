namespace PGCompany;

internal class ClanMiniBuffConfig
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<丕东丌丑世下丛丗丁, int> <>9__13_0; //Field offset: 0x8
		public static Func<丕东丌丑世下丛丗丁, int> <>9__13_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal int 世丅不丙万丂丄丄丙(丕东丌丑世下丛丗丁 setting) { }

		internal int 丙丆世丘下不丝丞丝(丕东丌丑世下丛丗丁 pair) { }

	}

	[JsonProperty("cc")]
	internal Dictionary<ItemRarity, 丝且世丝丐业丏丂丟> ChanceCapture; //Field offset: 0x10
	[JsonProperty("cr")]
	internal Dictionary<ItemRarity, 丝且世丝丐业丏丂丟> ChanceReCapture; //Field offset: 0x18
	[JsonProperty("cs")]
	private 丝且世丝丐业丏丂丟 _cooldownSeconds; //Field offset: 0x20
	[JsonProperty("plc")]
	private 丝且世丝丐业丏丂丟 _promotionClanLootBoxChance; //Field offset: 0x28
	[JsonProperty("plt")]
	private 丝且世丝丐业丏丂丟 _promotionClanLootBoxTimeUntilEnd; //Field offset: 0x30
	[JsonProperty("mbs")]
	internal List<丕东丌丑世下丛丗丁> MiniBuffSettings; //Field offset: 0x38

	internal int CooldownSeconds
	{
		 get { } //Length: 11
	}

	internal Dictionary<int, int> MiniBuffsByWeights
	{
		 get { } //Length: 452
	}

	internal int PromotionClanLootBoxChance
	{
		 get { } //Length: 11
	}

	internal int PromotionClanLootBoxTimeUntilEnd
	{
		 get { } //Length: 11
	}

	public ClanMiniBuffConfig() { }

	internal int get_CooldownSeconds() { }

	internal Dictionary<int, int> get_MiniBuffsByWeights() { }

	internal int get_PromotionClanLootBoxChance() { }

	internal int get_PromotionClanLootBoxTimeUntilEnd() { }

}
