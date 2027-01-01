namespace Rilisoft;

internal class GameEventDropChanceData
{
	internal class 丆万丙丕丑丑丟丒丌
	{
		[JsonConverter(typeof(东丐丑丅丙七丑丁丐))]
		[JsonProperty("ct")]
		internal 专业丝丛丈丄丟上丛 Category; //Field offset: 0x10
		[JsonProperty("bc")]
		internal 丝且世丝丐业丏丂丟 _baseChance; //Field offset: 0x14
		[JsonProperty("mc")]
		internal 丝且世丝丐业丏丂丟 _maxChance; //Field offset: 0x1C
		[JsonProperty("su")]
		internal 丝且世丝丐业丏丂丟 _stepUp; //Field offset: 0x24
		[JsonProperty("sd")]
		internal 丝且世丝丐业丏丂丟 _stepDown; //Field offset: 0x2C
		[JsonProperty("pc")]
		internal 丝且世丝丐业丏丂丟 _paymentChance; //Field offset: 0x34

		[JsonIgnore]
		internal int 丌专七丙上丂丑专专
		{
			 get { } //Length: 11
		}

		[JsonIgnore]
		internal int 不不丅且丂七下上专
		{
			 get { } //Length: 11
		}

		[JsonIgnore]
		internal int 丏丟东业与丁东丌丟
		{
			 get { } //Length: 11
		}

		[JsonIgnore]
		internal int 东丒丛丐丕万丐一丆
		{
			 get { } //Length: 11
		}

		[JsonIgnore]
		internal int 丝一且丐一且丞丂七
		{
			 get { } //Length: 11
		}

		public 丆万丙丕丑丑丟丒丌() { }

		internal int 一丐丙丒三业上丄与() { }

		internal int 下丐世一丆万万丁与() { }

		internal int 专业三下上丄丘与丘() { }

		internal int 丝丒丙丄且丕丐专丝() { }

		internal int 丝业与丄丅东丑丈一() { }

	}

	internal class 万业丁丆一与丙一专
	{
		[JsonProperty("ia")]
		internal 丝且世丝丐业丏丂丟 _inapp; //Field offset: 0x10
		[JsonProperty("ss")]
		internal 丝且世丝丐业丏丂丟 _superSpinCount; //Field offset: 0x18

		[JsonIgnore]
		internal int 上丞下丌丙业丐世丄
		{
			 get { } //Length: 11
		}

		[JsonIgnore]
		internal int 丑丄丆丕世下丝东上
		{
			 get { } //Length: 11
		}

		public 万业丁丆一与丙一专() { }

		internal int 丅丘专丄丟丙丂丂七() { }

		internal int 下丆丘万丗丑专且东() { }

	}

	internal class 丙三丘丒且丕不丅丑
	{
		[JsonProperty("cid")]
		internal 丝且世丝丐业丏丂丟 _chestId; //Field offset: 0x10
		[JsonProperty("cd")]
		internal List<丆万丙丕丑丑丟丒丌> ChanceDatas; //Field offset: 0x18

		[JsonIgnore]
		internal int 丑丄丟丂丝丛下一三
		{
			 get { } //Length: 11
		}

		public 丙三丘丒且丕不丅丑() { }

		internal int 东丑丂丒丌业专丅丗() { }

	}

	[JsonProperty("r")]
	internal 丝且世丝丐业丏丂丟 _roulettePrice; //Field offset: 0x10
	[JsonProperty("sc")]
	internal 丝且世丝丐业丏丂丟 _smallChestPrice; //Field offset: 0x18
	[JsonProperty("mc")]
	internal 丝且世丝丐业丏丂丟 _mediumChestPrice; //Field offset: 0x20
	[JsonProperty("bc")]
	internal 丝且世丝丐业丏丂丟 _bigChestPrice; //Field offset: 0x28
	[JsonProperty("suc")]
	internal 丝且世丝丐业丏丂丟 _superChestPrice; //Field offset: 0x30
	[JsonProperty("rp")]
	internal List<万业丁丆一与丙一专> RoulettePaymentData; //Field offset: 0x38
	[JsonProperty("cp")]
	internal List<万业丁丆一与丙一专> ChestPaymentData; //Field offset: 0x40
	[JsonProperty("rd")]
	internal List<丙三丘丒且丕不丅丑> RouletteDatas; //Field offset: 0x48
	[JsonProperty("cd")]
	internal List<丙三丘丒且丕不丅丑> ChestsDatas; //Field offset: 0x50

	[JsonIgnore]
	internal int BigChestPrice
	{
		 get { } //Length: 11
	}

	[JsonIgnore]
	internal int MediumChestPrice
	{
		 get { } //Length: 11
	}

	[JsonIgnore]
	internal int RoulettePrice
	{
		 get { } //Length: 11
	}

	[JsonIgnore]
	internal int SmallChestPrice
	{
		 get { } //Length: 11
	}

	[JsonIgnore]
	internal int SuperChestPrice
	{
		 get { } //Length: 11
	}

	public GameEventDropChanceData() { }

	internal int get_BigChestPrice() { }

	internal int get_MediumChestPrice() { }

	internal int get_RoulettePrice() { }

	internal int get_SmallChestPrice() { }

	internal int get_SuperChestPrice() { }

}
