namespace Rilisoft;

public class GameEventItemData : ICloneable
{
	[JsonIgnore]
	private Nullable<丅丂丈丄丆丟专丟万> _calculatedCount; //Field offset: 0x10
	[JsonConverter(typeof(七丐丞丒业一一三世))]
	[JsonProperty(PropertyName = "ip", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 七丗丛丁丗与三不万 ItemParams; //Field offset: 0x20
	[JsonConverter(typeof(七丐丞丒业一一三世))]
	[JsonProperty(PropertyName = "ar", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 七丗丛丁丗与三不万 AlternativeReward; //Field offset: 0x60
	[JsonProperty(PropertyName = "sip", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool ShowInPreview; //Field offset: 0xA0
	[JsonIgnore]
	internal 七丗丛丁丗与三不万 SourceItemParams; //Field offset: 0xA8
	[JsonProperty(PropertyName = "ibc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	[SerializeField]
	public string BgColor; //Field offset: 0xE8
	[JsonIgnore]
	[SerializeField]
	public int ChestId; //Field offset: 0xF0
	[JsonIgnore]
	internal List<丅丂丈丄丆丟专丟万> CoinsLimits; //Field offset: 0xF8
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
	internal List<丅丂丈丄丆丟专丟万> GemsCoinsLimits; //Field offset: 0x110
	[JsonIgnore]
	internal List<丅丂丈丄丆丟专丟万> GemsLimits; //Field offset: 0x118
	[JsonIgnore]
	[SerializeField]
	public int PresettedCount; //Field offset: 0x120
	[JsonProperty(PropertyName = "ist", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	[SerializeField]
	public int SubType; //Field offset: 0x124

	[JsonIgnore]
	internal 丅丂丈丄丆丟专丟万 BaseCount
	{
		internal get { } //Length: 28
	}

	[JsonIgnore]
	public int Count
	{
		 get { } //Length: 264
	}

	[JsonIgnore]
	internal string Id
	{
		internal get { } //Length: 42
	}

	[JsonIgnore]
	internal GameEventItemType Type
	{
		internal get { } //Length: 28
	}

	public GameEventItemData() { }

	public override object Clone() { }

	internal 丅丂丈丄丆丟专丟万 get_BaseCount() { }

	public int get_Count() { }

	internal string get_Id() { }

	internal GameEventItemType get_Type() { }

	public virtual string ToString() { }

	private 丅丂丈丄丆丟专丟万 丁三丒丗下丒万丏丗(bool 不丝丝丒专丆丞业一) { }

	public void 丁丞三万丅丟丐丆与(bool 不丝丝丒专丆丞业一) { }

	public Texture 下丄丙丗丈业丗丅丝() { }

	public string 不与丙丛丁丛上七丁() { }

	[CompilerGenerated]
	private bool 丏与丆丘世丂业万且(万丕三下丞丛世丄丑 丕丘丞丁丈业世丏丑) { }

	[CompilerGenerated]
	private bool 且丑上丄业丒不专且(万丕三下丞丛世丄丑 丕丘丞丁丈业世丏丑) { }

	public string 丘丅丌丆丛三丑丑丅() { }

	public string 丛丛丛业世上丈丕丌() { }

}
