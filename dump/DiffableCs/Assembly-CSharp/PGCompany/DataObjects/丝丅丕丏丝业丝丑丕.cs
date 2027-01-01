namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::GMHRecommendation (200), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 丝丅丕丏丝业丝丑丕
{
	internal sealed class 丆且上丗不丑丌下丒
	{
		[JsonProperty("t")]
		internal 丁丁丛丑与下丝业丟 Type; //Field offset: 0x10
		[JsonProperty("it", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<OfferItemType> ItemTypes; //Field offset: 0x18

		public 丆且上丗不丑丌下丒() { }

	}

	internal sealed class 三丘三丆且上丄万丒
	{
		[JsonProperty("nt")]
		internal 七丗丛东专世丄丟丛 Type; //Field offset: 0x10
		[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool Enable; //Field offset: 0x14
		[JsonProperty("mil", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 MinLevel; //Field offset: 0x18
		[JsonProperty("mal", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 MaxLevel; //Field offset: 0x20
		[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 Cooldown; //Field offset: 0x28
		[JsonProperty("ml", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 MatchLose; //Field offset: 0x30
		[JsonProperty("cd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丆且上丗不丑丌下丒> RuleTypes; //Field offset: 0x38

		public 三丘三丆且上丄万丒() { }

	}

	internal sealed class 上丟专丕丟专且不与
	{
		[JsonProperty("pl", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal IntInterval PlayerLevel; //Field offset: 0x10
		[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 Group; //Field offset: 0x18
		[JsonProperty("t", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丁丁丛丑与下丝业丟 Type; //Field offset: 0x20
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 Priority; //Field offset: 0x24
		[JsonProperty("w", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		[丈丐专丝丝丟七丅三(1)]
		internal 丝且世丝丐业丏丂丟 Weight; //Field offset: 0x2C
		[JsonProperty("it", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 七七丅一不丅丏专三 ItemType; //Field offset: 0x34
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

		public 上丟专丕丟专且不与() { }

	}

	internal sealed class 丞专不丝上不七丑丌
	{
		[JsonProperty("t")]
		internal 且丞丂丆东东丙丈丟 Type; //Field offset: 0x10
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int Priority; //Field offset: 0x14

		public 丞专不丝上不七丑丌() { }

	}

	[JsonProperty("rs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<上丟专丕丟专且不与> RuleSettings; //Field offset: 0x10
	[JsonProperty("tp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丞专不丝上不七丑丌> TipsRewardSettings; //Field offset: 0x18
	[JsonProperty("tr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<三丘三丆且上丄万丒> TooltipRuleSettings; //Field offset: 0x20

	public 丝丅丕丏丝业丝丑丕() { }

}
