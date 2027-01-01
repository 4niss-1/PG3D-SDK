namespace Rilisoft;

public class GameCurrencyData
{
	[JsonConverter(typeof(万东丛丛丅下丆三丑))]
	[JsonProperty(PropertyName = "c", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丕万丑丗丏丟万东丟 _currency; //Field offset: 0x10
	[JsonConverter(typeof(万东丛丛丅下丆三丑))]
	[JsonProperty(PropertyName = "p", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丕万丑丗丏丟万东丟 _price; //Field offset: 0x18
	[JsonProperty(PropertyName = "d", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal int _discount; //Field offset: 0x20
	[CompilerGenerated]
	private 丕万丑丗丏丟万东丟 <OldCurrency>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private 上丐三与下丕丛丈丘 <ExtendedReward>k__BackingField; //Field offset: 0x30

	[JsonIgnore]
	internal int CoinsPrice
	{
		 get { } //Length: 156
	}

	[JsonIgnore]
	internal 丕万丑丗丏丟万东丟 Currency
	{
		 get { } //Length: 5
	}

	[JsonIgnore]
	internal int CurrencyCount
	{
		 get { } //Length: 21
	}

	[JsonIgnore]
	internal int Discount
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[JsonIgnore]
	internal 上丐三与下丕丛丈丘 ExtendedReward
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonIgnore]
	internal int GemsPrice
	{
		 get { } //Length: 156
	}

	[JsonIgnore]
	internal 丟万七下万丗丟业丙 MarketProduct
	{
		 get { } //Length: 701
	}

	[JsonIgnore]
	internal 丕万丑丗丏丟万东丟 OldCurrency
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonIgnore]
	internal int OldCurrencyCount
	{
		 get { } //Length: 21
	}

	[JsonIgnore]
	internal 丕万丑丗丏丟万东丟 Price
	{
		 get { } //Length: 5
	}

	[JsonIgnore]
	internal int RealPrice
	{
		 get { } //Length: 105
	}

	internal GameCurrencyData() { }

	internal GameCurrencyData(丕万丑丗丏丟万东丟 丟七且丞丛东丗三丘, 丕万丑丗丏丟万东丟 丘且丁丄丈丗丆丒与) { }

	internal GameCurrencyData(int 专不丛七下上丂且丒, string 丟七且丞丛东丗三丘, int 丘且丁丄丈丗丆丒与, string 一丁与丏丄丌丄丒丝) { }

	internal int get_CoinsPrice() { }

	internal 丕万丑丗丏丟万东丟 get_Currency() { }

	internal int get_CurrencyCount() { }

	internal int get_Discount() { }

	[CompilerGenerated]
	internal 上丐三与下丕丛丈丘 get_ExtendedReward() { }

	internal int get_GemsPrice() { }

	internal 丟万七下万丗丟业丙 get_MarketProduct() { }

	[CompilerGenerated]
	internal 丕万丑丗丏丟万东丟 get_OldCurrency() { }

	internal int get_OldCurrencyCount() { }

	internal 丕万丑丗丏丟万东丟 get_Price() { }

	internal int get_RealPrice() { }

	internal void set_Discount(int 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void set_ExtendedReward(上丐三与下丕丛丈丘 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	internal void set_OldCurrency(丕万丑丗丏丟万东丟 丁丗世下七丒丑丏丒) { }

	internal string 七上丙丛七下专万丈() { }

}
