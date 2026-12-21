namespace Rilisoft.Offers;

internal class AdaptiveOfferItem : IDisposable, 三不丆专七丏丛东专
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<OfferItem, String> <>9__41_0; //Field offset: 0x8
		public static Func<String, String, String> <>9__41_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string 丌丐丄专丞丒丌丒专(string f, string s) { }

		internal string 丝丌丈一丆丛丈丙丙(OfferItem i) { }

	}

	public enum 丙丕丟丈丈与且丌丘 : int
	{
		None = 0,
		Min = 1,
		Avg = 2,
		Max = 3,
	}

	[CompilerGenerated]
	private static int <RentedCount>k__BackingField; //Field offset: 0x0
	private static List<AdaptiveOfferItem> _pool; //Field offset: 0x8
	[CompilerGenerated]
	private AdaptiveModuleType <Module>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <Real>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private 丙丕丟丈丈与且丌丘 <Size>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <Sale>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private List<OfferItem> <Items>k__BackingField; //Field offset: 0x20
	private string _uniqueId; //Field offset: 0x28
	[CompilerGenerated]
	private int <Parameter>k__BackingField; //Field offset: 0x30

	[JsonProperty("items")]
	internal List<OfferItem> Items
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty("module")]
	internal AdaptiveModuleType Module
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal int Parameter
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	[JsonProperty("real")]
	internal int Real
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal static int RentedCount
	{
		[CompilerGenerated]
		internal get { } //Length: 77
		[CompilerGenerated]
		private set { } //Length: 82
	}

	[JsonProperty("sale")]
	internal int Sale
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty("size")]
	internal 丙丕丟丈丈与且丌丘 Size
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	[JsonIgnore]
	internal string UniqueId
	{
		internal get { } //Length: 154
	}

	private static AdaptiveOfferItem() { }

	private AdaptiveOfferItem() { }

	public override void Dispose() { }

	[CompilerGenerated]
	internal List<OfferItem> get_Items() { }

	[CompilerGenerated]
	internal AdaptiveModuleType get_Module() { }

	[CompilerGenerated]
	internal int get_Parameter() { }

	[CompilerGenerated]
	internal int get_Real() { }

	[CompilerGenerated]
	internal static int get_RentedCount() { }

	[CompilerGenerated]
	internal int get_Sale() { }

	[CompilerGenerated]
	internal 丙丕丟丈丈与且丌丘 get_Size() { }

	internal string get_UniqueId() { }

	[CompilerGenerated]
	private void set_Items(List<OfferItem> value) { }

	[CompilerGenerated]
	private void set_Module(AdaptiveModuleType value) { }

	[CompilerGenerated]
	private void set_Parameter(int 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void set_Real(int value) { }

	[CompilerGenerated]
	private static void set_RentedCount(int 丒丂丐丘丂三丅丐丕) { }

	[CompilerGenerated]
	private void set_Sale(int value) { }

	[CompilerGenerated]
	private void set_Size(丙丕丟丈丈与且丌丘 value) { }

	public virtual string ToString() { }

	public override string 丈丞丁丞东丁丅下丐() { }

	internal void 专下万三东丏丏丆丆(string 丂丙丞丄丗丌丗丆业) { }

	internal void 专下万三东丏丏丆丆(OfferItem 丂丛且丒且丈上不东) { }

	internal void 专下万三东丏丏丆丆(OfferItemType 丟丆丆丐丝丙万丑且, string 丅丐丝与一丌丛丑丒, int 世丟下丝万丆丂且与) { }

	internal void 世万东丆一上丞丈丟(OfferItem 丂丛且丒且丈上不东) { }

	internal static AdaptiveOfferItem 丙一且丏业世丁丈丁(AdaptiveModuleType 丆东丟丁丅丏丞下丄, int 丄丘丞下业丟丄丐丗, int 丟丆丆东丙且丙丙专, 丙丕丟丈丈与且丌丘 上丟下丈丑丛丂下丁, int 上丅丒丏一不丈不不 = 0) { }

	private static string 丛丐业丌丁上一一丏(AdaptiveOfferItem 丙丁世丘丟七丅丛世) { }

}
