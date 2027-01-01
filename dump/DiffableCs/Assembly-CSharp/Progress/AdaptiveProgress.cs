namespace Progress;

internal class AdaptiveProgress : ICloneable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SkippedItem, string> <>9__12_0; //Field offset: 0x8
		public static Func<SkippedItem, SkippedItem> <>9__13_0; //Field offset: 0x10
		public static Func<SkippedItem, string> <>9__14_0; //Field offset: 0x18
		public static Func<SkippedItem, string> <>9__14_1; //Field offset: 0x20
		public static Func<SkippedItem, string> <>9__14_2; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal string 下丝与三七丘丈丅丘(SkippedItem i) { }

		internal string 不丙丞下丈与丌不三(SkippedItem i) { }

		internal string 丗不且丁丆世万丗世(SkippedItem i) { }

		internal SkippedItem 丕上丕下一丆且丛丒(SkippedItem i) { }

		internal string 丛专丑丌下且丐丐东(SkippedItem i) { }

	}

	internal class SkippedItem
	{
		private 丝下业万丌专丙且东 _offerItemId; //Field offset: 0x10
		[JsonProperty("i")]
		internal string ItemId; //Field offset: 0x18
		[JsonProperty("m")]
		internal int Module; //Field offset: 0x20

		internal 丝下业万丌专丙且东 OfferItemId
		{
			 get { } //Length: 170
		}

		[Obsolete("this constructor only for serializator", True)]
		internal SkippedItem() { }

		internal SkippedItem(string 丘专丙丟丌下丝丈丂, int 不一与丏丂丐丅不丗) { }

		internal 丝下业万丌专丙且东 get_OfferItemId() { }

		public override string ToString() { }

		internal static SkippedItem 丘丙丒丄丏东丟丆丝(string 且七丕丏丒丅丝七丑) { }

	}

	[JsonProperty("s")]
	internal int SeasonId; //Field offset: 0x10
	[JsonProperty("ss")]
	internal int SeasonStartAt; //Field offset: 0x14
	[JsonProperty("si")]
	internal List<SkippedItem> SkippedItems; //Field offset: 0x18
	[JsonProperty("wbc")]
	internal List<int> Weapons_BoughtCategoryes; //Field offset: 0x20
	[JsonProperty("wlc")]
	internal List<int> Weapons_LastViewedCategoryes; //Field offset: 0x28
	[JsonProperty("io")]
	internal List<string> IgnoreOffers; //Field offset: 0x30
	[JsonProperty("pvt")]
	internal int PetsLastViewedOfferType; //Field offset: 0x38
	[JsonProperty("pvp")]
	internal string PreviousViewedPet; //Field offset: 0x40
	[JsonProperty("mr")]
	internal int MaxBuyReal; //Field offset: 0x48
	[JsonProperty("sh")]
	internal Dictionary<string, int> OffersShowCounter; //Field offset: 0x50
	[JsonProperty("glv")]
	internal List<string> GadgetsLastViewed; //Field offset: 0x58

	public AdaptiveProgress() { }

	public object Clone() { }

	internal static Dictionary<string, object> 丂丑业丑三丌不下丙(AdaptiveProgress 丙丆专业不丄丛丌一, AdaptiveProgress 丏丏丂一东丑丄世丁) { }

	internal static Dictionary<string, object> 万下专下丒丏丗上且(AdaptiveProgress 丒丕一丐丑且丗丄丞) { }

}
