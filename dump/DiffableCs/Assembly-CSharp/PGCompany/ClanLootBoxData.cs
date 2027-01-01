namespace PGCompany;

internal class ClanLootBoxData
{
	internal class DivisionConfig
	{
		[JsonProperty("cmin")]
		internal 丝且世丝丐业丏丂丟 CurrencyMin; //Field offset: 0x10
		[JsonProperty("cmax")]
		internal 丝且世丝丐业丏丂丟 CurrencyMax; //Field offset: 0x18
		[JsonProperty("p")]
		internal 丝且世丝丐业丏丂丟 Points; //Field offset: 0x20
		[JsonProperty("ci")]
		internal string CurrencyId; //Field offset: 0x28
		[JsonProperty("cpr")]
		internal double CurrencyProbability; //Field offset: 0x30
		[JsonProperty("ms")]
		internal int ModuleSettings; //Field offset: 0x38
		[JsonProperty("cs")]
		internal Dictionary<ItemRarity, int> CardChanceSettings; //Field offset: 0x40
		[JsonProperty("crs")]
		internal Dictionary<ItemRarity, Dictionary<ItemRarity, float>> CardRatioSettings; //Field offset: 0x48
		[JsonProperty("ccc")]
		internal Dictionary<ItemRarity, float> CardCoefSettings; //Field offset: 0x50
		[JsonProperty("cc")]
		internal Dictionary<ItemRarity, int> CardCountSettings; //Field offset: 0x58
		[JsonProperty("wl")]
		internal List<string> Weapons; //Field offset: 0x60
		[JsonProperty("ws")]
		internal Dictionary<ItemRarity, int> WeaponChanceSettings; //Field offset: 0x68
		[JsonProperty("wd")]
		internal Dictionary<ItemRarity, int> WeaponDetailsSettings; //Field offset: 0x70
		[JsonProperty("gl")]
		internal List<string> Gadgets; //Field offset: 0x78
		[JsonProperty("gc")]
		internal Dictionary<ItemRarity, int> GadgetChanceSettings; //Field offset: 0x80
		[JsonProperty("gd")]
		internal Dictionary<ItemRarity, int> GadgetDetailsSettings; //Field offset: 0x88

		public DivisionConfig() { }

	}

	[JsonProperty("id")]
	internal string Id; //Field offset: 0x10
	[JsonProperty("sid")]
	private 丝且世丝丐业丏丂丟 _indexContainer; //Field offset: 0x18
	[JsonProperty("t")]
	internal 丆丑丝丛丟业丛丏上 Type; //Field offset: 0x20
	[JsonProperty("sc")]
	internal Dictionary<不丐丈丙下丑不丗丒, int> Slots; //Field offset: 0x28
	[JsonProperty("dc")]
	internal Dictionary<int, DivisionConfig> Divisions; //Field offset: 0x30

	internal int Index
	{
		 get { } //Length: 11
		 set { } //Length: 30
	}

	public ClanLootBoxData() { }

	internal int get_Index() { }

	internal void set_Index(int 丁丗世下七丒丑丏丒) { }

	internal DivisionConfig 丄专丂丞丟丝丛丂下(int 不上不三且丅业丆丅) { }

}
