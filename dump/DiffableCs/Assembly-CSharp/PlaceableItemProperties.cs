//Type is in global namespace

internal class PlaceableItemProperties
{
	public class Upgrade
	{
		[JsonConverter(typeof(三上丆丌丙三丙丛万))]
		[JsonProperty("rp")]
		[SerializeField]
		internal 丅丂丈丄丆丟专丟万 rewardPoints; //Field offset: 0x10
		[JsonConverter(typeof(三上丆丌丙三丙丛万))]
		[JsonProperty("u")]
		[SerializeField]
		internal 丅丂丈丄丆丟专丟万 upgradeCards; //Field offset: 0x18
		[JsonConverter(typeof(三上丆丌丙三丙丛万))]
		[JsonProperty("t")]
		[SerializeField]
		internal 丅丂丈丄丆丟专丟万 upgradeTime; //Field offset: 0x20
		[JsonConverter(typeof(三上丆丌丙三丙丛万))]
		[JsonProperty("p")]
		[SerializeField]
		internal 丅丂丈丄丆丟专丟万 Power; //Field offset: 0x28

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
	internal 与丒丟三丆不不丙丗 clanDivision; //Field offset: 0x1C
	[JsonProperty("ir")]
	[SerializeField]
	internal ItemRarity ItemRarity; //Field offset: 0x20
	[JsonConverter(typeof(三丈丕下丗丗丝丆不))]
	[JsonProperty("p")]
	[SerializeField]
	internal 七丗丛丁丗与三不万 price; //Field offset: 0x28
	[JsonConverter(typeof(三上丆丌丙三丙丛万))]
	[JsonProperty("e")]
	[SerializeField]
	internal 丅丂丈丄丆丟专丟万 energy; //Field offset: 0x68
	[JsonProperty("u")]
	[SerializeField]
	internal List<Upgrade> Upgrades; //Field offset: 0x70

	public PlaceableItemProperties() { }

}
