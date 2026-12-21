namespace Rilisoft;

internal class GameEventDropChanceData
{
	public class 万东业七下丛丐丑丂
	{
		[JsonConverter(typeof(丄丘丆丅丈业下三不))]
		[JsonProperty("ct")]
		internal 世丑专丞丆世与东且 Category; //Field offset: 0x10
		[JsonProperty("bc")]
		internal 丅丂丈丄丆丟专丟万 _baseChance; //Field offset: 0x14
		[JsonProperty("mc")]
		internal 丅丂丈丄丆丟专丟万 _maxChance; //Field offset: 0x1C
		[JsonProperty("su")]
		internal 丅丂丈丄丆丟专丟万 _stepUp; //Field offset: 0x24
		[JsonProperty("sd")]
		internal 丅丂丈丄丆丟专丟万 _stepDown; //Field offset: 0x2C
		[JsonProperty("pc")]
		internal 丅丂丈丄丆丟专丟万 _paymentChance; //Field offset: 0x34

		[JsonIgnore]
		internal int 七丆丒与丙丏一不丈
		{
			internal get { } //Length: 11
		}

		[JsonIgnore]
		internal int 丈丏丄丅七丙丆丗丂
		{
			internal get { } //Length: 11
		}

		[JsonIgnore]
		internal int 丏丆万三业丕丄丐丗
		{
			internal get { } //Length: 11
		}

		[JsonIgnore]
		internal int 丗丘丛与丄七丌业丌
		{
			internal get { } //Length: 11
		}

		[JsonIgnore]
		internal int 丟七丗丒专丞业东业
		{
			internal get { } //Length: 11
		}

		public 万东业七下丛丐丑丂() { }

		internal int 丄丘世专三万丝丆且() { }

		internal int 不丆不丟丙丗一丌丘() { }

		internal int 与丞一丟丂丒专丕七() { }

		internal int 丗三世丑一丗东丒丁() { }

		internal int 且丈丂丗丒丘丛丘不() { }

	}

	public class 上丑丈丌丝一专丌与
	{
		[JsonProperty("ia")]
		internal 丅丂丈丄丆丟专丟万 _inapp; //Field offset: 0x10
		[JsonProperty("ss")]
		internal 丅丂丈丄丆丟专丟万 _superSpinCount; //Field offset: 0x18

		[JsonIgnore]
		internal int 丈且丂丗业专不上丂
		{
			internal get { } //Length: 11
		}

		[JsonIgnore]
		internal int 世丘丘丆丘专三下丒
		{
			internal get { } //Length: 11
		}

		public 上丑丈丌丝一专丌与() { }

		internal int 丅一与丑丙不专丞丆() { }

		internal int 丛七丆丝丗丆与一丌() { }

	}

	public class 丒丄丆东丘丁丅丈丈
	{
		[JsonProperty("cid")]
		internal 丅丂丈丄丆丟专丟万 _chestId; //Field offset: 0x10
		[JsonProperty("cd")]
		internal List<万东业七下丛丐丑丂> ChanceDatas; //Field offset: 0x18

		[JsonIgnore]
		internal int 三丅丏东丆丏上与不
		{
			internal get { } //Length: 11
		}

		public 丒丄丆东丘丁丅丈丈() { }

		internal int 丟丁东丛丏一丘不丕() { }

	}

	[JsonProperty("r")]
	internal 丅丂丈丄丆丟专丟万 _roulettePrice; //Field offset: 0x10
	[JsonProperty("sc")]
	internal 丅丂丈丄丆丟专丟万 _smallChestPrice; //Field offset: 0x18
	[JsonProperty("mc")]
	internal 丅丂丈丄丆丟专丟万 _mediumChestPrice; //Field offset: 0x20
	[JsonProperty("bc")]
	internal 丅丂丈丄丆丟专丟万 _bigChestPrice; //Field offset: 0x28
	[JsonProperty("suc")]
	internal 丅丂丈丄丆丟专丟万 _superChestPrice; //Field offset: 0x30
	[JsonProperty("rp")]
	internal List<上丑丈丌丝一专丌与> RoulettePaymentData; //Field offset: 0x38
	[JsonProperty("cp")]
	internal List<上丑丈丌丝一专丌与> ChestPaymentData; //Field offset: 0x40
	[JsonProperty("rd")]
	internal List<丒丄丆东丘丁丅丈丈> RouletteDatas; //Field offset: 0x48
	[JsonProperty("cd")]
	internal List<丒丄丆东丘丁丅丈丈> ChestsDatas; //Field offset: 0x50

	[JsonIgnore]
	internal int BigChestPrice
	{
		internal get { } //Length: 11
	}

	[JsonIgnore]
	internal int MediumChestPrice
	{
		internal get { } //Length: 11
	}

	[JsonIgnore]
	internal int RoulettePrice
	{
		internal get { } //Length: 11
	}

	[JsonIgnore]
	internal int SmallChestPrice
	{
		internal get { } //Length: 11
	}

	[JsonIgnore]
	internal int SuperChestPrice
	{
		internal get { } //Length: 11
	}

	public GameEventDropChanceData() { }

	internal int get_BigChestPrice() { }

	internal int get_MediumChestPrice() { }

	internal int get_RoulettePrice() { }

	internal int get_SmallChestPrice() { }

	internal int get_SuperChestPrice() { }

}
