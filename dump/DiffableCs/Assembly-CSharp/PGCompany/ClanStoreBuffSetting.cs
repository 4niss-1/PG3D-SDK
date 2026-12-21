namespace PGCompany;

internal struct ClanStoreBuffSetting
{
	[JsonProperty("sid")]
	private 丅丂丈丄丆丟专丟万 _indexContainer; //Field offset: 0x0
	[JsonProperty("pb")]
	internal 七丗丛丁丗与三不万 PriceBuy; //Field offset: 0x8
	[JsonProperty("pg")]
	internal 七丗丛丁丗与三不万 PriceGift; //Field offset: 0x48
	[JsonProperty("sb")]
	internal 丅丂丈丄丆丟专丟万 SecondsBuy; //Field offset: 0x88
	[JsonProperty("sg")]
	internal 丅丂丈丄丆丟专丟万 SecondsGift; //Field offset: 0x90
	[JsonProperty("sf")]
	internal 丅丂丈丄丆丟专丟万 SecondsFree; //Field offset: 0x98
	[JsonProperty("ad")]
	private 丅丂丈丄丆丟专丟万 _availabilityDependent; //Field offset: 0xA0
	[JsonProperty("ne")]
	private 丅丂丈丄丆丟专丟万 _notifyOnEnd; //Field offset: 0xA8
	[JsonProperty("nt")]
	internal List<丅丂丈丄丆丟专丟万> NotifyTimesToEnd; //Field offset: 0xB0

	internal bool AvailabilityDependent
	{
		internal get { } //Length: 88
	}

	internal int Index
	{
		internal get { } //Length: 7
		internal set { } //Length: 29
	}

	internal bool NotifyOnEnd
	{
		internal get { } //Length: 88
	}

	internal bool get_AvailabilityDependent() { }

	internal int get_Index() { }

	internal bool get_NotifyOnEnd() { }

	internal void set_Index(int 丒丂丐丘丂三丅丐丕) { }

}
