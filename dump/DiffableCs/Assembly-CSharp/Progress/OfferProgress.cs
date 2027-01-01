namespace Progress;

internal class OfferProgress : ICloneable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<string, OfferItem> <>9__12_0; //Field offset: 0x8
		public static Func<string, OfferItem> <>9__12_1; //Field offset: 0x10
		public static Func<string, OfferItem> <>9__12_2; //Field offset: 0x18
		public static Func<string, OfferItem> <>9__13_0; //Field offset: 0x20
		public static Func<string, OfferItem> <>9__13_1; //Field offset: 0x28
		public static Func<string, OfferItem> <>9__13_2; //Field offset: 0x30
		public static Func<OfferItem, string> <>9__14_0; //Field offset: 0x38
		public static Func<OfferItem, string> <>9__14_1; //Field offset: 0x40
		public static Func<OfferItem, string> <>9__14_2; //Field offset: 0x48
		public static Func<OfferItem, string> <>9__16_0; //Field offset: 0x50
		public static Func<OfferItem, string> <>9__16_1; //Field offset: 0x58
		public static Func<OfferItem, string> <>9__16_2; //Field offset: 0x60
		public static Func<OfferItem, OfferItem> <>9__17_0; //Field offset: 0x68
		public static Func<OfferItem, OfferItem> <>9__17_1; //Field offset: 0x70
		public static Func<OfferItem, OfferItem> <>9__17_2; //Field offset: 0x78

		private static <>c() { }

		public <>c() { }

		internal string 丂下丁下丌专丁丂三(OfferItem i) { }

		internal string 万下丂东丟丄一丄丘(OfferItem i) { }

		internal OfferItem 三七七不丄不丐且丂(string i) { }

		internal string 上且丂万丁业丗丈丗(OfferItem i) { }

		internal string 丌万丙丞丐丙不丐丕(OfferItem i) { }

		internal string 不丅丒丘不与丒丐丞(OfferItem i) { }

		internal OfferItem 不丗丕丈丆丂丝丁业(OfferItem i) { }

		internal OfferItem 与丛不下丘七三不东(string i) { }

		internal string 丏丑三丝丁丐三世世(OfferItem i) { }

		internal OfferItem 丗丌丏丅与与丞丌一(string i) { }

		internal OfferItem 世一三下丁丑丗丆丙(string i) { }

		internal OfferItem 世东丈丙丂专丛丕丞(string i) { }

		internal OfferItem 丘丐丏七世丞丛丏丘(OfferItem i) { }

		internal OfferItem 业专专丂丅丒丙丝不(string i) { }

		internal OfferItem 业世丑丘丒与一丞丆(OfferItem i) { }

	}

	[JsonProperty("id")]
	internal string Id; //Field offset: 0x10
	[JsonProperty("fs")]
	internal int FirstShowDate; //Field offset: 0x18
	[JsonProperty("b")]
	internal bool IsBought; //Field offset: 0x1C
	[JsonProperty("bc")]
	internal int BuyCount; //Field offset: 0x20
	internal bool HasBuyCount; //Field offset: 0x24
	[JsonProperty("cp")]
	internal Dictionary<string, int> ConditionsProgress; //Field offset: 0x28
	[JsonProperty("bi")]
	internal List<OfferItem> BoughtItems; //Field offset: 0x30
	[JsonProperty("pi")]
	internal List<OfferItem> PreparedItems; //Field offset: 0x38
	[JsonProperty("pp")]
	internal int PreparedItemsForPlayerPayment; //Field offset: 0x40
	[JsonProperty("ii")]
	internal List<OfferItem> IgnoreItems; //Field offset: 0x48

	internal OfferProgress() { }

	internal OfferProgress(Dictionary<string, object> 丏七丝丂万业丙丐专) { }

	public object Clone() { }

	internal static Dictionary<string, object> 丂丑业丑三丌不下丙(OfferProgress 丙丆专业不丄丛丌一, OfferProgress 丏丏丂一东丑丄世丁) { }

	internal static Dictionary<string, object> 万下专下丒丏丗上且(OfferProgress 丒丕一丐丑且丗丄丞) { }

	internal void 丒丈丛丙丗与业丂丂(Dictionary<string, object> 丏七丝丂万业丙丐专) { }

	internal void 丘与丈丏丕丄丐丏丟(Dictionary<string, object> 丏七丝丂万业丙丐专) { }

	internal static OfferProgress 丞丂丐世丆丂丅丂丐(Dictionary<string, object> 丒丕一丐丑且丗丄丞) { }

}
