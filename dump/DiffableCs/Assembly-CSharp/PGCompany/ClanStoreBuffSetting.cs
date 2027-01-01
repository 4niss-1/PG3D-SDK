namespace PGCompany;

internal struct ClanStoreBuffSetting
{
	[JsonProperty("sid")]
	private 丝且世丝丐业丏丂丟 _indexContainer; //Field offset: 0x0
	[JsonProperty("pb")]
	internal 丅万丟丂丆丙且一丂 PriceBuy; //Field offset: 0x8
	[JsonProperty("pg")]
	internal 丅万丟丂丆丙且一丂 PriceGift; //Field offset: 0x48
	[JsonProperty("sb")]
	internal 丝且世丝丐业丏丂丟 SecondsBuy; //Field offset: 0x88
	[JsonProperty("sg")]
	internal 丝且世丝丐业丏丂丟 SecondsGift; //Field offset: 0x90
	[JsonProperty("sf")]
	internal 丝且世丝丐业丏丂丟 SecondsFree; //Field offset: 0x98
	[JsonProperty("ad")]
	private 丝且世丝丐业丏丂丟 _availabilityDependent; //Field offset: 0xA0
	[JsonProperty("ne")]
	private 丝且世丝丐业丏丂丟 _notifyOnEnd; //Field offset: 0xA8
	[JsonProperty("nt")]
	internal List<丝且世丝丐业丏丂丟> NotifyTimesToEnd; //Field offset: 0xB0

	internal bool AvailabilityDependent
	{
		 get { } //Length: 88
	}

	internal int Index
	{
		 get { } //Length: 7
		 set { } //Length: 29
	}

	internal bool NotifyOnEnd
	{
		 get { } //Length: 88
	}

	internal bool get_AvailabilityDependent() { }

	internal int get_Index() { }

	internal bool get_NotifyOnEnd() { }

	internal void set_Index(int 丁丗世下七丒丑丏丒) { }

}
