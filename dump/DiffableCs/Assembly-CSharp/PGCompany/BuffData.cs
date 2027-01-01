namespace PGCompany;

internal sealed class BuffData
{
	[JsonProperty("t")]
	internal OfferItemType Type; //Field offset: 0x10
	[JsonProperty("id")]
	internal string Id; //Field offset: 0x18
	[JsonProperty("sid")]
	private 丝且世丝丐业丏丂丟 _indexContainer; //Field offset: 0x20
	[JsonProperty("p")]
	internal List<业丞丑丏丄丐下与丕> Properties; //Field offset: 0x28

	internal int Index
	{
		 get { } //Length: 11
		 set { } //Length: 30
	}

	public BuffData() { }

	internal int get_Index() { }

	internal void set_Index(int 丁丗世下七丒丑丏丒) { }

}
