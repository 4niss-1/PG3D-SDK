namespace Rilisoft;

public class GameEventItemContainerData
{
	[JsonProperty(PropertyName = "cid", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public int ContainerId; //Field offset: 0x10
	[JsonConverter(typeof(东丐丑丅丙七丑丁丐))]
	[JsonProperty(PropertyName = "ct", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public GameEventItemContainerContentType ContentType; //Field offset: 0x14
	[JsonConverter(typeof(东丐丑丅丙七丑丁丐))]
	[JsonProperty(PropertyName = "dct", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public 专业丝丛丈丄丟上丛 DropCategory; //Field offset: 0x18
	[JsonProperty(PropertyName = "dch", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public float DropChance; //Field offset: 0x1C
	[JsonConverter(typeof(东丐丑丅丙七丑丁丐))]
	[JsonProperty(PropertyName = "idt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public GameEventContainerDropType DropType; //Field offset: 0x20
	[JsonProperty(PropertyName = "pity_weight", NullValueHandling = NullValueHandling::Ignore (1))]
	public Nullable<float> PityWeight; //Field offset: 0x24
	[JsonProperty(PropertyName = "pity_only", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public bool PityOnly; //Field offset: 0x2C
	[JsonProperty(PropertyName = "pity_hiw", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public bool PityHiw; //Field offset: 0x2D
	[JsonProperty("it")]
	public List<GameEventItemData> Items; //Field offset: 0x30

	public GameEventItemContainerData() { }

}
