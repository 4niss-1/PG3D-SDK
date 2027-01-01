namespace PGCompany.BM;

[JsonObject(MemberSerialization::OptIn (1))]
[世丞下丛不且专三丕(ConfigId::BlackMarket_2 (98), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
[世丞下丛不且专三丕(ConfigId::BlackMarket_1 (87), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 业丈三丒丟丝三丈丁
{
	internal class 丕丟上下专三且与丐
	{
		internal class 上丕丏且丂三丒丒丌
		{
			[JsonProperty("fu")]
			internal 丝且世丝丐业丏丂丟 _freeRefreshes; //Field offset: 0x10
			[JsonProperty("pu")]
			internal 丝且世丝丐业丏丂丟 _paidRefreshes; //Field offset: 0x18

			[JsonIgnore]
			internal int 万业专且丗且丛丕丟
			{
				 get { } //Length: 11
				 set { } //Length: 30
			}

			[JsonIgnore]
			internal int 丏丌业丄丈丞丐丛与
			{
				 get { } //Length: 11
				 set { } //Length: 30
			}

			public 上丕丏且丂三丒丒丌() { }

			internal void 丅丈丑且丅东丒不三(int 丁丗世下七丒丑丏丒) { }

			internal int 丌丘丅万与丌丂丑丕() { }

			internal void 不且丁一丕丑丅业丝(int 丁丗世下七丒丑丏丒) { }

			internal int 且丅三七且丞丁三丈() { }

		}

		[JsonProperty("p")]
		internal 丅万丟丂丆丙且一丂 _basePrice; //Field offset: 0x10
		[JsonProperty("m")]
		internal 丝且世丝丐业丏丂丟 _priceMyltiplier; //Field offset: 0x50
		[JsonProperty("rc")]
		internal Dictionary<int, 上丕丏且丂三丒丒丌> _levelRefreshCounts; //Field offset: 0x58

		[JsonIgnore]
		internal 丅万丟丂丆丙且一丂 三下丛丁专专丆丐丕
		{
			 get { } //Length: 35
			 set { } //Length: 42
		}

		[JsonIgnore]
		internal Dictionary<int, 上丕丏且丂三丒丒丌> 丑丗且丘万三丘丒且
		{
			 get { } //Length: 5
			 set { } //Length: 13
		}

		[JsonIgnore]
		internal int 丝丄专丁丂不丈专丅
		{
			 get { } //Length: 11
			 set { } //Length: 30
		}

		public 丕丟上下专三且与丐() { }

		internal void 下七万丗万东世世且(Dictionary<int, 上丕丏且丂三丒丒丌> 丁丗世下七丒丑丏丒) { }

		internal void 丌丞与东与丑丅丞丏(丅万丟丂丆丙且一丂 丁丗世下七丒丑丏丒) { }

		internal void 丑丟世丕不且丂丈七(int 丁丗世下七丒丑丏丒) { }

		internal int 丞下丘七三丛丂上丝() { }

		internal Dictionary<int, 上丕丏且丂三丒丒丌> 丞丐丟丂万与万丘丗() { }

		internal 丅万丟丂丆丙且一丂 丟丙上七丑丒不丄丏() { }

	}

	[JsonProperty("s")]
	internal int _seasonId; //Field offset: 0x10
	[JsonProperty(PropertyName = "p", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal int _checkPurchasesInterval; //Field offset: 0x14
	[JsonProperty("c")]
	internal List<丈丝丒业三东丞下丏> _cells; //Field offset: 0x18
	[JsonProperty("d")]
	internal List<一丕丌丐万专上上丛> _dropRules; //Field offset: 0x20
	[JsonProperty("cc")]
	internal Dictionary<int, List<丅万丟丂丆丙且一丂>> _currencyConvertation; //Field offset: 0x28
	[JsonProperty("ur")]
	internal 丅业下丅专丏上万万 _upgradeRules; //Field offset: 0x30
	[JsonProperty("br")]
	internal Dictionary<ItemRarity, Dictionary<int, 丝且世丝丐业丏丂丟>> _buyRewards; //Field offset: 0x38
	[JsonProperty("rp")]
	internal 丕丟上下专三且与丐 _refreshParameters; //Field offset: 0x40

	[JsonIgnore]
	internal Dictionary<ItemRarity, Dictionary<int, 丝且世丝丐业丏丂丟>> 一丆万世三丏丙丑丈
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	[JsonIgnore]
	internal List<丈丝丒业三东丞下丏> 丁丘丅丕丒丙东丛下
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	[JsonIgnore]
	internal int 丂丕一丗丝丗东丞丆
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[JsonIgnore]
	internal Dictionary<int, List<丅万丟丂丆丙且一丂>> 丈丘与与丐丏丗丅下
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	[JsonIgnore]
	internal List<一丕丌丐万专上上丛> 不丕专东丝丏丂丐丈
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	[JsonIgnore]
	internal 丅业下丅专丏上万万 东丞一一丂丌丈不丄
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	[JsonIgnore]
	internal 丕丟上下专三且与丐 丝丆世丝丅丌丞丄世
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	[JsonIgnore]
	public int 丞且三丝丞丄丝丁丁
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public 业丈三丒丟丝三丈丁() { }

	internal 丕丟上下专三且与丐 丁丂业业丅丝丒一丅() { }

	internal Dictionary<int, List<丅万丟丂丆丙且一丂>> 七丟丐业丄上丕丛丗() { }

	internal 丅业下丅专丏上万万 丄丁丛丕丌丙丟丌丒() { }

	internal void 丅七不下丌丂丛丗专(List<一丕丌丐万专上上丛> 丁丗世下七丒丑丏丒) { }

	public int 丅世丈丒七一不下丌() { }

	internal List<丈丝丒业三东丞下丏> 丆万上丙丅七业与丗() { }

	internal void 丆丌丂丗世七丌丅七(丕丟上下专三且与丐 丁丗世下七丒丑丏丒) { }

	internal int 不不丕丅专不业丗万() { }

	internal void 丑丁丏丒世丞丐万丄(int 丁丗世下七丒丑丏丒) { }

	internal Dictionary<ItemRarity, Dictionary<int, 丝且世丝丐业丏丂丟>> 且丟丌七丌且丁万一() { }

	internal void 丕丅上下丈丝丏东丆(List<丈丝丒业三东丞下丏> 丁丗世下七丒丑丏丒) { }

	public void 丘丂世三丞丑丈丙丏(int 丁丗世下七丒丑丏丒) { }

	internal void 丙丆且丙且丞七七丟(Dictionary<int, List<丅万丟丂丆丙且一丂>> 丁丗世下七丒丑丏丒) { }

	internal void 丙丐丞七丂丈业丅丑(Dictionary<ItemRarity, Dictionary<int, 丝且世丝丐业丏丂丟>> 丁丗世下七丒丑丏丒) { }

	internal List<一丕丌丐万专上上丛> 东丟世且丏丂下丕专() { }

	internal void 丞专丁丗丛世丕丈不(丅业下丅专丏上万万 丁丗世下七丒丑丏丒) { }

}
