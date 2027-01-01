//Type is in global namespace

internal class ModuleChestData
{
	private string _id; //Field offset: 0x10
	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty("id")]
	[SerializeField]
	internal 丅丄丅一丕丂丝丐丑 Type; //Field offset: 0x18
	[JsonProperty("time")]
	[SerializeField]
	internal 丝且世丝丐业丏丂丟 openTime; //Field offset: 0x1C
	[JsonProperty("open_price")]
	[SerializeField]
	internal 丕万丑丗丏丟万东丟 openPrice; //Field offset: 0x28
	[JsonProperty("mods_count")]
	[SerializeField]
	internal 丝且世丝丐业丏丂丟 modulesCount; //Field offset: 0x30
	[JsonProperty("types_count")]
	[SerializeField]
	internal 丝且世丝丐业丏丂丟 modulesTypesCount; //Field offset: 0x38
	[JsonProperty("currency")]
	[SerializeField]
	internal 丝且世丝丐业丏丂丟 currencyReward; //Field offset: 0x40
	[SerializeField]
	internal 世丟丆丈丒下不不丂 modulesList; //Field offset: 0x48

	internal 且与万三专丆丛丆专 dropType
	{
		 get { } //Length: 10
	}

	internal string id
	{
		 get { } //Length: 110
	}

	public ModuleChestData() { }

	internal 且与万三专丆丛丆专 get_dropType() { }

	internal string get_id() { }

	internal List<OfferItem> 不丄世丁丈业世三一() { }

}
