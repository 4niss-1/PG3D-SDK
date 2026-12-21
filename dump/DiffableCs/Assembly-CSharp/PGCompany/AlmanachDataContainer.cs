namespace PGCompany;

internal class AlmanachDataContainer
{
	public class CollectWeaponsStepData
	{
		[JsonProperty("w")]
		internal int WeaponsCount; //Field offset: 0x10
		[JsonProperty("r")]
		internal OfferItem Reward; //Field offset: 0x18

		public CollectWeaponsStepData() { }

	}

	public class PriceContainer
	{
		[JsonProperty("h")]
		internal 丅丂丈丄丆丟专丟万 WeaponReward; //Field offset: 0x10
		[JsonProperty("c")]
		internal 丅丂丈丄丆丟专丟万 WeaponRewardAsCollectionPart; //Field offset: 0x18
		[JsonProperty("p")]
		internal 丅丂丈丄丆丟专丟万 WeaponAlternativePrice; //Field offset: 0x20

		public PriceContainer() { }

	}

	public class 丌丁下七丐丛丕丅上
	{
		[JsonProperty("t")]
		internal string Id; //Field offset: 0x10
		[JsonProperty(PropertyName = "w", ItemConverterType = typeof(三上丆丌丙三丙丛万))]
		internal List<丅丂丈丄丆丟专丟万> ItemIndexes; //Field offset: 0x18

		public 丌丁下七丐丛丕丅上() { }

	}

	[JsonProperty("c")]
	internal List<丌丁下七丐丛丕丅上> WeaponSetsDataList; //Field offset: 0x10
	[JsonProperty("a")]
	internal Dictionary<ItemRarity, PriceContainer> PriceContainers; //Field offset: 0x18
	[JsonProperty("r")]
	internal List<CollectWeaponsStepData> CollectWeaponsStepDataList; //Field offset: 0x20
	[JsonProperty("m")]
	internal List<AlmanachMigrationSettings> MigrationSettings; //Field offset: 0x28
	[JsonProperty("rb")]
	internal int RecountBudget; //Field offset: 0x30

	public AlmanachDataContainer() { }

	internal int 不专丛丁上万且丗专(int 丄业上丒三丛丒万丕, int 丟与万不丈专一丏上) { }

}
