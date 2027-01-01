namespace PGCompany.BM;

internal sealed class 一丕丌丐万专上上丛
{
	internal class 与七丘一专丙专与丄 : ICloneable
	{
		[JsonProperty("c")]
		internal decimal _chance; //Field offset: 0x10
		[JsonProperty("n")]
		internal int _count; //Field offset: 0x20

		[JsonIgnore]
		public decimal 丄丌丏丞上与丄丑丙
		{
			 get { } //Length: 11
			 set { } //Length: 8
		}

		[JsonIgnore]
		public int 丞一丈丝丛东东七东
		{
			 get { } //Length: 4
			 set { } //Length: 4
		}

		public 与七丘一专丙专与丄() { }

		public object Clone() { }

		public decimal 丅七专七丅丑丆丌丄() { }

		public void 上七丌万丕一丘丒丐(int 丁丗世下七丒丑丏丒) { }

		public int 丌丞丗丆专丑且与丗() { }

		public void 不丐东丂丆东丑丈丈(decimal 丁丗世下七丒丑丏丒) { }

	}

	internal enum 丙丙世丐丝丒丒丅丗
	{
		None = 0,
		RandomWeapon = 1,
		RandomGadget = 2,
		RandomPet = 3,
		RandomModule = 4,
	}

	[JsonProperty("i")]
	internal 丝且世丝丐业丏丂丟 _itemIndex; //Field offset: 0x10
	[JsonProperty("r")]
	internal ItemRarity _rarity; //Field offset: 0x18
	[JsonProperty(PropertyName = "c", ItemConverterType = typeof(东丐丑丅丙七丑丁丐))]
	internal List<丟丑丟一丒丗丄上丁> _currencies; //Field offset: 0x20
	[JsonProperty("s")]
	internal 丝专丁丟丝丒与丘丈 _forSlotType; //Field offset: 0x28
	[JsonProperty("w")]
	internal 丝且世丝丐业丏丂丟 weight; //Field offset: 0x2C
	[JsonProperty(PropertyName = "ot", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丙丙世丐丝丒丒丅丗 _overrideType; //Field offset: 0x34
	[JsonProperty("rc")]
	internal Dictionary<int, 与七丘一专丙专与丄> _reals; //Field offset: 0x38

	[JsonIgnore]
	internal Dictionary<int, 与七丘一专丙专与丄> 丆且与丞丐业万丒业
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	[JsonIgnore]
	internal int 万不丝且丅丅丁丐且
	{
		 get { } //Length: 11
		 set { } //Length: 30
	}

	[JsonIgnore]
	internal List<丟丑丟一丒丗丄上丁> 丈与丕丕丛丄丆丑上
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	[JsonIgnore]
	internal ItemRarity 业三丁丅七丏上业七
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[JsonIgnore]
	internal 丙丙世丐丝丒丒丅丗 丛丌一七万三七丒丞
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	[JsonIgnore]
	internal 丅万丟丂丆丙且一丂 东丁上世世上丄丘上
	{
		 get { } //Length: 164
		 set { } //Length: 41
	}

	[JsonIgnore]
	internal 丝专丁丟丝丒与丘丈 东丟下丑丌且丗丐万
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public 一丕丌丐万专上上丛() { }

	internal int 一专丐丞与丛万丝下() { }

	internal List<丟丑丟一丒丗丄上丁> 丂丌东下丈业世丝丗() { }

	internal 丙丙世丐丝丒丒丅丗 丂丗东丂上丟丗丙与() { }

	internal void 丂丝丝世丂丑万不下(丙丙世丐丝丒丒丅丗 丁丗世下七丒丑丏丒) { }

	internal void 七丆丝万丅丞丅丗丛(丝专丁丟丝丒与丘丈 丁丗世下七丒丑丏丒) { }

	internal void 七世丟丏丘丒万丕丁(ItemRarity 丁丗世下七丒丑丏丒) { }

	internal void 三与且丂丞一丞上丁(Dictionary<int, 与七丘一专丙专与丄> 丁丗世下七丒丑丏丒) { }

	internal Dictionary<int, 与七丘一专丙专与丄> 丌丄下丙丈下且丐丑() { }

	internal void 丒丈与丁且丕七丞丕(丅万丟丂丆丙且一丂 丁丗世下七丒丑丏丒) { }

	internal ItemRarity 专万丑丆丝丘七丁三() { }

	internal void 专丞七专丒东丐丟丁(List<丟丑丟一丒丗丄上丁> 丁丗世下七丒丑丏丒) { }

	internal 丅万丟丂丆丙且一丂 丕丘三丁不东丘丟三() { }

	internal void 世万七丐七上丟东万(int 丁丗世下七丒丑丏丒) { }

	internal 丝专丁丟丝丒与丘丈 业丕丛东丒丟三丅丒() { }

}
