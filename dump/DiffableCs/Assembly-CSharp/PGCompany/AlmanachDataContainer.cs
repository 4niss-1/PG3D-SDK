namespace PGCompany;

internal class AlmanachDataContainer
{
	internal class CollectWeaponsStepData
	{
		[JsonProperty("w")]
		internal int WeaponsCount; //Field offset: 0x10
		[JsonProperty("r")]
		internal OfferItem Reward; //Field offset: 0x18

		public CollectWeaponsStepData() { }

	}

	internal class PriceContainer
	{
		[JsonProperty("h")]
		internal 丝且世丝丐业丏丂丟 WeaponReward; //Field offset: 0x10
		[JsonProperty("c")]
		internal 丝且世丝丐业丏丂丟 WeaponRewardAsCollectionPart; //Field offset: 0x18
		[JsonProperty("p")]
		internal 丝且世丝丐业丏丂丟 WeaponAlternativePrice; //Field offset: 0x20

		public PriceContainer() { }

	}

	internal class 业丞丕丆丙丘丆丆丂
	{
		[JsonProperty("t")]
		internal string Id; //Field offset: 0x10
		[JsonProperty(PropertyName = "w", ItemConverterType = typeof(丞丌丞丛一丄丟丕不))]
		internal List<丝且世丝丐业丏丂丟> ItemIndexes; //Field offset: 0x18

		public 业丞丕丆丙丘丆丆丂() { }

	}

	[JsonProperty("c")]
	internal List<业丞丕丆丙丘丆丆丂> WeaponSetsDataList; //Field offset: 0x10
	[JsonProperty("a")]
	internal Dictionary<ItemRarity, PriceContainer> PriceContainers; //Field offset: 0x18
	[JsonProperty("r")]
	internal List<CollectWeaponsStepData> CollectWeaponsStepDataList; //Field offset: 0x20
	[JsonProperty("m")]
	internal List<AlmanachMigrationSettings> MigrationSettings; //Field offset: 0x28
	[JsonProperty("rb")]
	internal int RecountBudget; //Field offset: 0x30

	public AlmanachDataContainer() { }

	internal int 丏丟世万丌丟一丒专(int 上丝东丛不世且丒一, int 丕丐丝丗丛与丒万丗) { }

}
