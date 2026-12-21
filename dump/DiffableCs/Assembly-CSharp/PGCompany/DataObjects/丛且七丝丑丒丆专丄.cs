namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::GMHRecommendation (200), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 丛且七丝丑丒丆专丄
{
	public sealed class 七丘丏丆丁丐丆丛丄
	{
		[JsonProperty("pl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal IntInterval PlayerLevel; //Field offset: 0x10
		[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 Group; //Field offset: 0x18
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 与不且丈不不丟丁专 Type; //Field offset: 0x20
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 Priority; //Field offset: 0x24
		[JsonProperty("w", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		[世且丑万不不丗丝丈(1)]
		internal 丅丂丈丄丆丟专丟万 Weight; //Field offset: 0x2C
		[JsonProperty("it", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丂与东丟且世下上丞 ItemType; //Field offset: 0x34
		[DefaultValue(null)]
		[JsonProperty("tg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string ItemTag; //Field offset: 0x38
		[DefaultValue(CategoryNames::None (9990000))]
		[JsonProperty("ic", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal CategoryNames ItemCategory; //Field offset: 0x40
		[JsonProperty("cur", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool CanUpgradeRarity; //Field offset: 0x44
		[JsonProperty("cuml", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool CanUpgradeManyLevels; //Field offset: 0x45

		public 七丘丏丆丁丐丆丛丄() { }

	}

	public sealed class 丌丄不上丗丆下且七
	{
		[JsonProperty("t")]
		internal 与不且丈不不丟丁专 Type; //Field offset: 0x10
		[JsonProperty("it", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<OfferItemType> ItemTypes; //Field offset: 0x18

		public 丌丄不上丗丆下且七() { }

	}

	public sealed class 丒丐丟丞七丟丟丟丘
	{
		[JsonProperty("nt")]
		internal 丂丒上丅丒丕业丁与 Type; //Field offset: 0x10
		[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool Enable; //Field offset: 0x14
		[JsonProperty("mil", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 MinLevel; //Field offset: 0x18
		[JsonProperty("mal", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 MaxLevel; //Field offset: 0x20
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 Cooldown; //Field offset: 0x28
		[JsonProperty("ml", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 MatchLose; //Field offset: 0x30
		[JsonProperty("cd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丌丄不上丗丆下且七> RuleTypes; //Field offset: 0x38

		public 丒丐丟丞七丟丟丟丘() { }

	}

	public sealed class 丟不不丆万一世世丑
	{
		[JsonProperty("t")]
		internal 万丈专丈丘丆丙丘专 Type; //Field offset: 0x10
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int Priority; //Field offset: 0x14

		public 丟不不丆万一世世丑() { }

	}

	[JsonProperty("rs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<七丘丏丆丁丐丆丛丄> RuleSettings; //Field offset: 0x10
	[JsonProperty("tp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丟不不丆万一世世丑> TipsRewardSettings; //Field offset: 0x18
	[JsonProperty("tr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丒丐丟丞七丟丟丟丘> TooltipRuleSettings; //Field offset: 0x20

	public 丛且七丝丑丒丆专丄() { }

}
