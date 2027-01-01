namespace Rilisoft;

public class GameEventItemData : ICloneable
{
	[JsonIgnore]
	private Nullable<丝且世丝丐业丏丂丟> _calculatedCount; //Field offset: 0x10
	[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
	[JsonProperty(PropertyName = "ip", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅万丟丂丆丙且一丂 ItemParams; //Field offset: 0x20
	[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
	[JsonProperty(PropertyName = "ar", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅万丟丂丆丙且一丂 AlternativeReward; //Field offset: 0x60
	[JsonProperty(PropertyName = "sip", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool ShowInPreview; //Field offset: 0xA0
	[JsonIgnore]
	internal 丅万丟丂丆丙且一丂 SourceItemParams; //Field offset: 0xA8
	[JsonProperty(PropertyName = "ibc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	[SerializeField]
	public string BgColor; //Field offset: 0xE8
	[JsonIgnore]
	[SerializeField]
	public int ChestId; //Field offset: 0xF0
	[JsonIgnore]
	internal List<丝且世丝丐业丏丂丟> CoinsLimits; //Field offset: 0xF8
	[JsonIgnore]
	[SerializeField]
	public int ContainerId; //Field offset: 0x100
	[JsonProperty(PropertyName = "idc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	[SerializeField]
	public float DropChance; //Field offset: 0x104
	[JsonIgnore]
	[SerializeField]
	public int EventId; //Field offset: 0x108
	[JsonProperty(PropertyName = "es", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	[SerializeField]
	public int ExtSort; //Field offset: 0x10C
	[JsonIgnore]
	internal List<丝且世丝丐业丏丂丟> GemsCoinsLimits; //Field offset: 0x110
	[JsonIgnore]
	internal List<丝且世丝丐业丏丂丟> GemsLimits; //Field offset: 0x118
	[JsonIgnore]
	[SerializeField]
	public int PresettedCount; //Field offset: 0x120
	[JsonProperty(PropertyName = "ist", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	[SerializeField]
	public int SubType; //Field offset: 0x124

	[JsonIgnore]
	internal 丝且世丝丐业丏丂丟 BaseCount
	{
		 get { } //Length: 28
	}

	[JsonIgnore]
	public int Count
	{
		 get { } //Length: 264
	}

	[JsonIgnore]
	internal string Id
	{
		 get { } //Length: 42
	}

	[JsonIgnore]
	internal GameEventItemType Type
	{
		 get { } //Length: 28
	}

	public GameEventItemData() { }

	public object Clone() { }

	internal 丝且世丝丐业丏丂丟 get_BaseCount() { }

	public int get_Count() { }

	internal string get_Id() { }

	internal GameEventItemType get_Type() { }

	public override string ToString() { }

	[CompilerGenerated]
	private bool 丁丄丅丅世丕丏丝丆(东三专丂与与丂丅丞 丝与丟三丕丙下七丑) { }

	private 丝且世丝丐业丏丂丟 三丒三丛万丕丄下丁(bool 专丑丈丒丛丆丄七丑) { }

	public string 上丂丙与世丛专丅丂() { }

	public Texture 下丒且丗丄丞专丁且() { }

	public string 不丛丞世丂丗专业与() { }

	public string 与丞丁下丐丏丏丌三() { }

	[CompilerGenerated]
	private bool 丕世丗丐丆丕丌丝丅(东三专丂与与丂丅丞 丝与丟三丕丙下七丑) { }

	public void 东与丁一东专东丂三(bool 专丑丈丒丛丆丄七丑) { }

}
