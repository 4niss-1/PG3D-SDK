namespace Progress;

internal class AdaptiveProgress : ICloneable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SkippedItem, String> <>9__12_0; //Field offset: 0x8
		public static Func<SkippedItem, SkippedItem> <>9__13_0; //Field offset: 0x10
		public static Func<SkippedItem, String> <>9__14_0; //Field offset: 0x18
		public static Func<SkippedItem, String> <>9__14_1; //Field offset: 0x20
		public static Func<SkippedItem, String> <>9__14_2; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal SkippedItem 一丕丝丌一丅丝丞世(SkippedItem i) { }

		internal string 一丝丁丈丝丏丛专业(SkippedItem i) { }

		internal string 丁丁丌丐丙上三丗丒(SkippedItem i) { }

		internal string 丆业丄丟丗丝丝丌丌(SkippedItem i) { }

		internal string 丒丄丕丈与丞丁丝丝(SkippedItem i) { }

	}

	public class SkippedItem
	{
		private 丙东丕世业丝世三万 _offerItemId; //Field offset: 0x10
		[JsonProperty("i")]
		internal string ItemId; //Field offset: 0x18
		[JsonProperty("m")]
		internal int Module; //Field offset: 0x20

		internal 丙东丕世业丝世三万 OfferItemId
		{
			internal get { } //Length: 170
		}

		[Obsolete("this constructor only for serializator", True)]
		internal SkippedItem() { }

		internal SkippedItem(string 丅丅丈东三丈且东世, int 丆东丟丁丅丏丞下丄) { }

		internal 丙东丕世业丝世三万 get_OfferItemId() { }

		public virtual string ToString() { }

		internal static SkippedItem 东上丛专东丛丗丐丙(string 丂丙丞丄丗丌丗丆业) { }

	}

	[JsonProperty("s")]
	internal int SeasonId; //Field offset: 0x10
	[JsonProperty("ss")]
	internal int SeasonStartAt; //Field offset: 0x14
	[JsonProperty("si")]
	internal List<SkippedItem> SkippedItems; //Field offset: 0x18
	[JsonProperty("wbc")]
	internal List<Int32> Weapons_BoughtCategoryes; //Field offset: 0x20
	[JsonProperty("wlc")]
	internal List<Int32> Weapons_LastViewedCategoryes; //Field offset: 0x28
	[JsonProperty("io")]
	internal List<String> IgnoreOffers; //Field offset: 0x30
	[JsonProperty("pvt")]
	internal int PetsLastViewedOfferType; //Field offset: 0x38
	[JsonProperty("pvp")]
	internal string PreviousViewedPet; //Field offset: 0x40
	[JsonProperty("mr")]
	internal int MaxBuyReal; //Field offset: 0x48
	[JsonProperty("sh")]
	internal Dictionary<String, Int32> OffersShowCounter; //Field offset: 0x50
	[JsonProperty("glv")]
	internal List<String> GadgetsLastViewed; //Field offset: 0x58

	public AdaptiveProgress() { }

	public override object Clone() { }

	internal static Dictionary<String, Object> 丁丞一丒业三东丅丕(AdaptiveProgress 丅丒丁且三丑丂东丈, AdaptiveProgress 丐且丏丟三丕丛东丐) { }

	internal static Dictionary<String, Object> 三丆丅丘丒丝丗丗丘(AdaptiveProgress 丝丐丛东丌丈业丂与) { }

}
