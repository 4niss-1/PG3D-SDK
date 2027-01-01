namespace Rilisoft.Offers;

internal class AdaptiveOfferItem : IDisposable, 丐丕业不丐丐下一丞
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<OfferItem, string> <>9__41_0; //Field offset: 0x8
		public static Func<string, string, string> <>9__41_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string 专丅丅丄东丈与业不(OfferItem i) { }

		internal string 世丐下丌丑万丟丅丆(string f, string s) { }

	}

	internal enum 丘与业丌丅丅丘丛与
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
	private 丘与业丌丅丅丘丛与 <Size>k__BackingField; //Field offset: 0x18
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
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty("module")]
	internal AdaptiveModuleType Module
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal int Parameter
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	[JsonProperty("real")]
	internal int Real
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal static int RentedCount
	{
		[CompilerGenerated]
		 get { } //Length: 77
		[CompilerGenerated]
		private set { } //Length: 82
	}

	[JsonProperty("sale")]
	internal int Sale
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty("size")]
	internal 丘与业丌丅丅丘丛与 Size
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	[JsonIgnore]
	internal string UniqueId
	{
		 get { } //Length: 154
	}

	private static AdaptiveOfferItem() { }

	private AdaptiveOfferItem() { }

	public void Dispose() { }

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
	internal 丘与业丌丅丅丘丛与 get_Size() { }

	internal string get_UniqueId() { }

	[CompilerGenerated]
	private void set_Items(List<OfferItem> value) { }

	[CompilerGenerated]
	private void set_Module(AdaptiveModuleType value) { }

	[CompilerGenerated]
	private void set_Parameter(int 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void set_Real(int value) { }

	[CompilerGenerated]
	private static void set_RentedCount(int 丁丗世下七丒丑丏丒) { }

	[CompilerGenerated]
	private void set_Sale(int value) { }

	[CompilerGenerated]
	private void set_Size(丘与业丌丅丅丘丛与 value) { }

	public override string ToString() { }

	internal void 丌丙丌丙丛丈世上下(OfferItem 丂一丈七丈丂且丂丑) { }

	internal static AdaptiveOfferItem 丏三丄丌与丝丗丗丆(AdaptiveModuleType 不一与丏丂丐丅不丗, int 丕下丒与与丅丞丞丌, int 丁丏丑上丁丗丘丑丆, 丘与业丌丅丅丘丛与 一业七丛东丑东丕世, int 丟丅七下丞丝丈丝丟 = 0) { }

	public string 丑万丞一且世丄丅丅() { }

	private static string 丘丌丄丄丅下丆万丗(AdaptiveOfferItem 丄且丕丛丅丘丄丅丛) { }

	internal void 东丆丕七与丈万丝且(string 且七丕丏丒丅丝七丑) { }

	internal void 东丆丕七与丈万丝且(OfferItem 丂一丈七丈丂且丂丑) { }

	internal void 东丆丕七与丈万丝且(OfferItemType 丝下专丂下与丛东丏, string 不丟丏丑丆丄丝丛丑, int 丘丙丝与专丆东丞丘) { }

}
