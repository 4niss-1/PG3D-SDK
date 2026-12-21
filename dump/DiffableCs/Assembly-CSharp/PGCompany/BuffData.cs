namespace PGCompany;

internal sealed class BuffData
{
	[JsonProperty("t")]
	internal OfferItemType Type; //Field offset: 0x10
	[JsonProperty("id")]
	internal string Id; //Field offset: 0x18
	[JsonProperty("sid")]
	private 丅丂丈丄丆丟专丟万 _indexContainer; //Field offset: 0x20
	[JsonProperty("p")]
	internal List<丅七丑业与一丟一三> Properties; //Field offset: 0x28

	internal int Index
	{
		internal get { } //Length: 11
		internal set { } //Length: 30
	}

	public BuffData() { }

	internal int get_Index() { }

	internal void set_Index(int 丒丂丐丘丂三丅丐丕) { }

}
