namespace PGCompany.BM;

internal sealed class 丁丒丕丙丙不丆东丒
{
	public enum 与丝丂上丕丘丘丗丕 : int
	{
		None = 0,
		RandomWeapon = 1,
		RandomGadget = 2,
		RandomPet = 3,
		RandomModule = 4,
	}

	public class 东与丏丏丝七丏下下 : ICloneable
	{
		[JsonProperty("c")]
		internal decimal _chance; //Field offset: 0x10
		[JsonProperty("n")]
		internal int _count; //Field offset: 0x20

		[JsonIgnore]
		public decimal 三不丞上下丝三丕丘
		{
			 get { } //Length: 11
			 set { } //Length: 8
		}

		[JsonIgnore]
		public int 丟与万上且上与且丟
		{
			 get { } //Length: 4
			 set { } //Length: 4
		}

		public 东与丏丏丝七丏下下() { }

		public override object Clone() { }

		public void 一丒东下丂丂七丘丕(decimal 丒丂丐丘丂三丅丐丕) { }

		public void 丁丐丝丟上丅丛七丘(int 丒丂丐丘丂三丅丐丕) { }

		public int 东丗丏丗丌丈丒丄丆() { }

		public decimal 丟上丗业东上丒丕不() { }

	}

	[JsonProperty("i")]
	internal 丅丂丈丄丆丟专丟万 _itemIndex; //Field offset: 0x10
	[JsonProperty("r")]
	internal ItemRarity _rarity; //Field offset: 0x18
	[JsonProperty(PropertyName = "c", ItemConverterType = typeof(丄丘丆丅丈业下三不))]
	internal List<上一不与三东丌丈丟> _currencies; //Field offset: 0x20
	[JsonProperty("s")]
	internal 三三丛上业丈七专丑 _forSlotType; //Field offset: 0x28
	[JsonProperty("w")]
	internal 丅丂丈丄丆丟专丟万 weight; //Field offset: 0x2C
	[JsonProperty(PropertyName = "ot", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 与丝丂上丕丘丘丗丕 _overrideType; //Field offset: 0x34
	[JsonProperty("rc")]
	internal Dictionary<Int32, 东与丏丏丝七丏下下> _reals; //Field offset: 0x38

	[JsonIgnore]
	internal ItemRarity 丈世丑丗丆丐丗丟一
	{
		internal get { } //Length: 4
		internal set { } //Length: 4
	}

	[JsonIgnore]
	internal Dictionary<Int32, 东与丏丏丝七丏下下> 不上专丐世丙三丞丕
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	[JsonIgnore]
	internal 七丗丛丁丗与三不万 与上万丞丒专丟七丘
	{
		internal get { } //Length: 164
		internal set { } //Length: 41
	}

	[JsonIgnore]
	internal 与丝丂上丕丘丘丗丕 丑一专丗丞丒丗丏一
	{
		internal get { } //Length: 4
		internal set { } //Length: 4
	}

	[JsonIgnore]
	internal int 丑专七万丆丁丗丘丅
	{
		internal get { } //Length: 11
		internal set { } //Length: 30
	}

	[JsonIgnore]
	internal 三三丛上业丈七专丑 丒丄且丄丐专丌丙上
	{
		internal get { } //Length: 4
		internal set { } //Length: 4
	}

	[JsonIgnore]
	internal List<上一不与三东丌丈丟> 丝三业专东三七不丙
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	public 丁丒丕丙丙不丆东丒() { }

	internal void 一丅丄丙三专丂丑丞(七丗丛丁丗与三不万 丒丂丐丘丂三丅丐丕) { }

	internal ItemRarity 丆丟丙世丏三丒上丗() { }

	internal 与丝丂上丕丘丘丗丕 丈下丑专丁一丆丘丅() { }

	internal void 三上丛业丘与不专丈(List<上一不与三东丌丈丟> 丒丂丐丘丂三丅丐丕) { }

	internal 七丗丛丁丗与三不万 三东丕世上丆上且丙() { }

	internal void 丌丂丅丏专下专世丝(int 丒丂丐丘丂三丅丐丕) { }

	internal List<上一不与三东丌丈丟> 丏三丘丈东丆丆丗丙() { }

	internal void 丐下世一丈丏丗下不(与丝丂上丕丘丘丗丕 丒丂丐丘丂三丅丐丕) { }

	internal void 专丕上丌丒丏丅丈丅(三三丛上业丈七专丑 丒丂丐丘丂三丅丐丕) { }

	internal void 丗丗专上丂丂丗丒世(Dictionary<Int32, 东与丏丏丝七丏下下> 丒丂丐丘丂三丅丐丕) { }

	internal void 且丂东丁丈丗且且丐(ItemRarity 丒丂丐丘丂三丅丐丕) { }

	internal 三三丛上业丈七专丑 丙东丄业丂丄丁丒三() { }

	internal Dictionary<Int32, 东与丏丏丝七丏下下> 东丒丈丏丆丙下丆且() { }

	internal int 东丝丂丐丆丒与与丈() { }

}
