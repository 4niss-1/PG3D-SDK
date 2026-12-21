namespace Rilisoft;

public class GameEventItemContainerData
{
	[JsonProperty(PropertyName = "cid", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public int ContainerId; //Field offset: 0x10
	[JsonConverter(typeof(丄丘丆丅丈业下三不))]
	[JsonProperty(PropertyName = "ct", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public GameEventItemContainerContentType ContentType; //Field offset: 0x14
	[JsonConverter(typeof(丄丘丆丅丈业下三不))]
	[JsonProperty(PropertyName = "dct", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public 世丑专丞丆世与东且 DropCategory; //Field offset: 0x18
	[JsonProperty(PropertyName = "dch", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public float DropChance; //Field offset: 0x1C
	[JsonConverter(typeof(丄丘丆丅丈业下三不))]
	[JsonProperty(PropertyName = "idt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public GameEventContainerDropType DropType; //Field offset: 0x20
	[JsonProperty(PropertyName = "pity_weight", NullValueHandling = NullValueHandling::Ignore (1))]
	public Nullable<Single> PityWeight; //Field offset: 0x24
	[JsonProperty("it")]
	public List<GameEventItemData> Items; //Field offset: 0x30

	public GameEventItemContainerData() { }

}
