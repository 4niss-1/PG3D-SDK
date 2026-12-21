//Type is in global namespace

internal class ModuleChestData
{
	private string _id; //Field offset: 0x10
	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty("id")]
	[SerializeField]
	internal 丁丆下丌三业不与丘 Type; //Field offset: 0x18
	[JsonProperty("time")]
	[SerializeField]
	internal 丅丂丈丄丆丟专丟万 openTime; //Field offset: 0x1C
	[JsonProperty("open_price")]
	[SerializeField]
	internal 丘东丏不丟七丌一一 openPrice; //Field offset: 0x28
	[JsonProperty("mods_count")]
	[SerializeField]
	internal 丅丂丈丄丆丟专丟万 modulesCount; //Field offset: 0x30
	[JsonProperty("types_count")]
	[SerializeField]
	internal 丅丂丈丄丆丟专丟万 modulesTypesCount; //Field offset: 0x38
	[JsonProperty("currency")]
	[SerializeField]
	internal 丅丂丈丄丆丟专丟万 currencyReward; //Field offset: 0x40
	[SerializeField]
	internal 丄下丆与丝丕丏丅一 modulesList; //Field offset: 0x48

	internal 丆丝与丘丁丝一丏世 dropType
	{
		internal get { } //Length: 10
	}

	internal string id
	{
		internal get { } //Length: 110
	}

	public ModuleChestData() { }

	internal 丆丝与丘丁丝一丏世 get_dropType() { }

	internal string get_id() { }

	internal List<OfferItem> 丐上丘丏丘七专七丐() { }

}
