namespace Rilisoft;

public class GameCurrencyData
{
	[JsonConverter(typeof(丝与七七一丐丙丝丈))]
	[JsonProperty(PropertyName = "c", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丘东丏不丟七丌一一 _currency; //Field offset: 0x10
	[JsonConverter(typeof(丝与七七一丐丙丝丈))]
	[JsonProperty(PropertyName = "p", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丘东丏不丟七丌一一 _price; //Field offset: 0x18
	[JsonProperty(PropertyName = "d", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal int _discount; //Field offset: 0x20
	[CompilerGenerated]
	private 丘东丏不丟七丌一一 <OldCurrency>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private 丈丛业一业与丅丘三 <ExtendedReward>k__BackingField; //Field offset: 0x30

	[JsonIgnore]
	internal int CoinsPrice
	{
		internal get { } //Length: 156
	}

	[JsonIgnore]
	internal 丘东丏不丟七丌一一 Currency
	{
		internal get { } //Length: 5
	}

	[JsonIgnore]
	internal int CurrencyCount
	{
		internal get { } //Length: 21
	}

	[JsonIgnore]
	internal int Discount
	{
		internal get { } //Length: 4
		internal set { } //Length: 4
	}

	[JsonIgnore]
	internal 丈丛业一业与丅丘三 ExtendedReward
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	[JsonIgnore]
	internal int GemsPrice
	{
		internal get { } //Length: 156
	}

	[JsonIgnore]
	internal 东与丛丞丆丌丄丅专 MarketProduct
	{
		internal get { } //Length: 701
	}

	[JsonIgnore]
	internal 丘东丏不丟七丌一一 OldCurrency
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	[JsonIgnore]
	internal int OldCurrencyCount
	{
		internal get { } //Length: 21
	}

	[JsonIgnore]
	internal 丘东丏不丟七丌一一 Price
	{
		internal get { } //Length: 5
	}

	[JsonIgnore]
	internal int RealPrice
	{
		internal get { } //Length: 105
	}

	internal GameCurrencyData() { }

	internal GameCurrencyData(丘东丏不丟七丌一一 丘万丗丙丆丟丒丂万, 丘东丏不丟七丌一一 丕业丕丄三丏丗七专) { }

	internal GameCurrencyData(int 七丕丐丛不万丄丐丄, string 丘万丗丙丆丟丒丂万, int 丕业丕丄三丏丗七专, string 丞丆丅三丕丐丈丂丐) { }

	internal int get_CoinsPrice() { }

	internal 丘东丏不丟七丌一一 get_Currency() { }

	internal int get_CurrencyCount() { }

	internal int get_Discount() { }

	[CompilerGenerated]
	internal 丈丛业一业与丅丘三 get_ExtendedReward() { }

	internal int get_GemsPrice() { }

	internal 东与丛丞丆丌丄丅专 get_MarketProduct() { }

	[CompilerGenerated]
	internal 丘东丏不丟七丌一一 get_OldCurrency() { }

	internal int get_OldCurrencyCount() { }

	internal 丘东丏不丟七丌一一 get_Price() { }

	internal int get_RealPrice() { }

	internal void set_Discount(int 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void set_ExtendedReward(丈丛业一业与丅丘三 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	internal void set_OldCurrency(丘东丏不丟七丌一一 丒丂丐丘丂三丅丐丕) { }

	internal string 且不专东丝下丅丑丏() { }

}
