//Type is in global namespace

internal class PlaceableItemProperties
{
	internal class Upgrade
	{
		[JsonConverter(typeof(丞丌丞丛一丄丟丕不))]
		[JsonProperty("rp")]
		[SerializeField]
		internal 丝且世丝丐业丏丂丟 rewardPoints; //Field offset: 0x10
		[JsonConverter(typeof(丞丌丞丛一丄丟丕不))]
		[JsonProperty("u")]
		[SerializeField]
		internal 丝且世丝丐业丏丂丟 upgradeCards; //Field offset: 0x18
		[JsonConverter(typeof(丞丌丞丛一丄丟丕不))]
		[JsonProperty("t")]
		[SerializeField]
		internal 丝且世丝丐业丏丂丟 upgradeTime; //Field offset: 0x20
		[JsonConverter(typeof(丞丌丞丛一丄丟丕不))]
		[JsonProperty("p")]
		[SerializeField]
		internal 丝且世丝丐业丏丂丟 Power; //Field offset: 0x28

		public Upgrade() { }

	}

	[JsonProperty("id")]
	[SerializeField]
	internal string ItemId; //Field offset: 0x10
	[JsonProperty("w")]
	[SerializeField]
	internal float sortingWeight; //Field offset: 0x18
	[JsonProperty("cd")]
	[SerializeField]
	internal 丒丘丁丆东三丑丝丌 clanDivision; //Field offset: 0x1C
	[JsonProperty("ir")]
	[SerializeField]
	internal ItemRarity ItemRarity; //Field offset: 0x20
	[JsonConverter(typeof(丌丆丄万不丅三一七))]
	[JsonProperty("p")]
	[SerializeField]
	internal 丅万丟丂丆丙且一丂 price; //Field offset: 0x28
	[JsonConverter(typeof(丞丌丞丛一丄丟丕不))]
	[JsonProperty("e")]
	[SerializeField]
	internal 丝且世丝丐业丏丂丟 energy; //Field offset: 0x68
	[JsonProperty("u")]
	[SerializeField]
	internal List<Upgrade> Upgrades; //Field offset: 0x70

	public PlaceableItemProperties() { }

}
