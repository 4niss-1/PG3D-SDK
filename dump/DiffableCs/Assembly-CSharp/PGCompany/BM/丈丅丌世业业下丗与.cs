namespace PGCompany.BM;

[JsonObject(MemberSerialization::OptIn (1))]
[与丆一丟丌丑丄三丕(ConfigId::BlackMarket_1 (87), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
[与丆一丟丌丑丄三丕(ConfigId::BlackMarket_2 (98), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 丈丅丌世业业下丗与
{
	public class 丐一丒丕不下丑丐丁
	{
		public class 丐专丑丟且丝丐东专
		{
			[JsonProperty("fu")]
			internal 丅丂丈丄丆丟专丟万 _freeRefreshes; //Field offset: 0x10
			[JsonProperty("pu")]
			internal 丅丂丈丄丆丟专丟万 _paidRefreshes; //Field offset: 0x18

			[JsonIgnore]
			internal int 下业与丅丕东上丕丌
			{
				internal get { } //Length: 11
				internal set { } //Length: 30
			}

			[JsonIgnore]
			internal int 与三丛一专丐与三丅
			{
				internal get { } //Length: 11
				internal set { } //Length: 30
			}

			public 丐专丑丟且丝丐东专() { }

			internal int 七丅丛丌丑下七丗与() { }

			internal void 上东下业丈丁丑丈下(int 丒丂丐丘丂三丅丐丕) { }

			internal int 丐且丂丛世丘三不东() { }

			internal void 丞丅且上丂万丄丆丁(int 丒丂丐丘丂三丅丐丕) { }

		}

		[JsonProperty("p")]
		internal 七丗丛丁丗与三不万 _basePrice; //Field offset: 0x10
		[JsonProperty("m")]
		internal 丅丂丈丄丆丟专丟万 _priceMyltiplier; //Field offset: 0x50
		[JsonProperty("rc")]
		internal Dictionary<Int32, 丐专丑丟且丝丐东专> _levelRefreshCounts; //Field offset: 0x58

		[JsonIgnore]
		internal int 且丑丕业丈丞丄丟丗
		{
			internal get { } //Length: 11
			internal set { } //Length: 30
		}

		[JsonIgnore]
		internal 七丗丛丁丗与三不万 丕丅丗丑丐丄丑三七
		{
			internal get { } //Length: 35
			internal set { } //Length: 42
		}

		[JsonIgnore]
		internal Dictionary<Int32, 丐专丑丟且丝丐东专> 丘下丞丈丁丙丝丙丆
		{
			internal get { } //Length: 5
			internal set { } //Length: 13
		}

		public 丐一丒丕不下丑丐丁() { }

		internal int 不丏丈不丌丙丏万下() { }

		internal void 专丂丗丛丁丆丂丑专(七丗丛丁丗与三不万 丒丂丐丘丂三丅丐丕) { }

		internal 七丗丛丁丗与三不万 丙下丂丙丗丞丙上丞() { }

		internal void 东东丄三万与丑丑丑(int 丒丂丐丘丂三丅丐丕) { }

		internal Dictionary<Int32, 丐专丑丟且丝丐东专> 丞七上世七丐丄专七() { }

		internal void 丟丙丙丘丂丆丙七丐(Dictionary<Int32, 丐专丑丟且丝丐东专> 丒丂丐丘丂三丅丐丕) { }

	}

	[JsonProperty("s")]
	internal int _seasonId; //Field offset: 0x10
	[JsonProperty(PropertyName = "p", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal int _checkPurchasesInterval; //Field offset: 0x14
	[JsonProperty("c")]
	internal List<上下丘万上丞丅丑丁> _cells; //Field offset: 0x18
	[JsonProperty("d")]
	internal List<丁丒丕丙丙不丆东丒> _dropRules; //Field offset: 0x20
	[JsonProperty("cc")]
	internal Dictionary<Int32, List`1<七丗丛丁丗与三不万>> _currencyConvertation; //Field offset: 0x28
	[JsonProperty("ur")]
	internal 丅丆专丛下上丟七丞 _upgradeRules; //Field offset: 0x30
	[JsonProperty("br")]
	internal Dictionary<ItemRarity, Dictionary`2<Int32, 丅丂丈丄丆丟专丟万>> _buyRewards; //Field offset: 0x38
	[JsonProperty("rp")]
	internal 丐一丒丕不下丑丐丁 _refreshParameters; //Field offset: 0x40

	[JsonIgnore]
	internal 丅丆专丛下上丟七丞 丅且丞丟东三且七专
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	[JsonIgnore]
	internal Dictionary<Int32, List`1<七丗丛丁丗与三不万>> 三上三上丙万七业丆
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	[JsonIgnore]
	internal int 丌丂丟丞万丈专丒一
	{
		internal get { } //Length: 4
		internal set { } //Length: 4
	}

	[JsonIgnore]
	internal List<丁丒丕丙丙不丆东丒> 丌丗丏丌丞不东丅丏
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	[JsonIgnore]
	public int 丐丝七丐不丈上丆七
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[JsonIgnore]
	internal Dictionary<ItemRarity, Dictionary`2<Int32, 丅丂丈丄丆丟专丟万>> 丑上丈丑丏丅下上丈
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	[JsonIgnore]
	internal List<上下丘万上丞丅丑丁> 丗丅丗丌丙七丒丒与
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	[JsonIgnore]
	internal 丐一丒丕不下丑丐丁 丛不丒丌丑专丂世一
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	public 丈丅丌世业业下丗与() { }

	internal void 一丕下丕丂丈丝丏万(List<上下丘万上丞丅丑丁> 丒丂丐丘丂三丅丐丕) { }

	internal void 七下一东丘丗丟丌七(丐一丒丕不下丑丐丁 丒丂丐丘丂三丅丐丕) { }

	public int 七丙丈丘万上丞一七() { }

	internal void 丈丁丄丟下丒丘且丆(丅丆专丛下上丟七丞 丒丂丐丘丂三丅丐丕) { }

	internal List<上下丘万上丞丅丑丁> 上三东丕丒一丑三丛() { }

	internal void 下一不丄丅丆丘丘且(List<丁丒丕丙丙不丆东丒> 丒丂丐丘丂三丅丐丕) { }

	internal void 不丄东丈一丕七与丑(int 丒丂丐丘丂三丅丐丕) { }

	internal 丅丆专丛下上丟七丞 与丗三丌丑丗丆丒下() { }

	internal void 丏与丄下上与上丂专(Dictionary<Int32, List`1<七丗丛丁丗与三不万>> 丒丂丐丘丂三丅丐丕) { }

	internal int 丑丑不丏丒与万丘丌() { }

	internal void 世丈丅与三不丞七专(Dictionary<ItemRarity, Dictionary`2<Int32, 丅丂丈丄丆丟专丟万>> 丒丂丐丘丂三丅丐丕) { }

	internal 丐一丒丕不下丑丐丁 世与丂丙丞丟丑丘丂() { }

	public void 丙丐丒丕东丘丟上丛(int 丒丂丐丘丂三丅丐丕) { }

	internal List<丁丒丕丙丙不丆东丒> 丙东业万三上丘专丐() { }

	internal Dictionary<Int32, List`1<七丗丛丁丗与三不万>> 东丒丄丂丏丗七丘丁() { }

	internal Dictionary<ItemRarity, Dictionary`2<Int32, 丅丂丈丄丆丟专丟万>> 东业丄丐丟丕三丟世() { }

}
