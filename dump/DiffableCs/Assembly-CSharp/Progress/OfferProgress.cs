namespace Progress;

internal class OfferProgress : ICloneable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, OfferItem> <>9__12_0; //Field offset: 0x8
		public static Func<String, OfferItem> <>9__12_1; //Field offset: 0x10
		public static Func<String, OfferItem> <>9__12_2; //Field offset: 0x18
		public static Func<String, OfferItem> <>9__13_0; //Field offset: 0x20
		public static Func<String, OfferItem> <>9__13_1; //Field offset: 0x28
		public static Func<String, OfferItem> <>9__13_2; //Field offset: 0x30
		public static Func<OfferItem, String> <>9__14_0; //Field offset: 0x38
		public static Func<OfferItem, String> <>9__14_1; //Field offset: 0x40
		public static Func<OfferItem, String> <>9__14_2; //Field offset: 0x48
		public static Func<OfferItem, String> <>9__16_0; //Field offset: 0x50
		public static Func<OfferItem, String> <>9__16_1; //Field offset: 0x58
		public static Func<OfferItem, String> <>9__16_2; //Field offset: 0x60
		public static Func<OfferItem, OfferItem> <>9__17_0; //Field offset: 0x68
		public static Func<OfferItem, OfferItem> <>9__17_1; //Field offset: 0x70
		public static Func<OfferItem, OfferItem> <>9__17_2; //Field offset: 0x78

		private static <>c() { }

		public <>c() { }

		internal string 丁丌丞丈与丙东丏业(OfferItem i) { }

		internal OfferItem 丂丈丆世丏丆丆业丈(string i) { }

		internal string 丆丁丙丞专丑丂丟丅(OfferItem i) { }

		internal OfferItem 万七下丑丏丂业丅一(string i) { }

		internal OfferItem 丈丒丝下上丈世一三(string i) { }

		internal OfferItem 三丛丟丄下丗下丙且(OfferItem i) { }

		internal OfferItem 丏丈丘业东七丆下丄(string i) { }

		internal string 丒丕上不丆世丑丒一(OfferItem i) { }

		internal string 丗丗丗万丌且且丅丅(OfferItem i) { }

		internal OfferItem 且且下七丝丄丆万丏(OfferItem i) { }

		internal string 世丒不丈丂业万丈丈(OfferItem i) { }

		internal OfferItem 世丝丙一丈丛丙下丝(string i) { }

		internal string 东丁丝不丝世丄丌与(OfferItem i) { }

		internal OfferItem 丝专下丈且东丅下不(string i) { }

		internal OfferItem 丟上丑丒七丐万丘七(OfferItem i) { }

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
	internal Dictionary<String, Int32> ConditionsProgress; //Field offset: 0x28
	[JsonProperty("bi")]
	internal List<OfferItem> BoughtItems; //Field offset: 0x30
	[JsonProperty("pi")]
	internal List<OfferItem> PreparedItems; //Field offset: 0x38
	[JsonProperty("pp")]
	internal int PreparedItemsForPlayerPayment; //Field offset: 0x40
	[JsonProperty("ii")]
	internal List<OfferItem> IgnoreItems; //Field offset: 0x48

	internal OfferProgress() { }

	internal OfferProgress(Dictionary<String, Object> 世丗丘业三丙丅丌丝) { }

	public override object Clone() { }

	internal static Dictionary<String, Object> 丁丞一丒业三东丅丕(OfferProgress 丅丒丁且三丑丂东丈, OfferProgress 丐且丏丟三丕丛东丐) { }

	internal static Dictionary<String, Object> 三丆丅丘丒丝丗丗丘(OfferProgress 丝丐丛东丌丈业丂与) { }

	internal void 下专七东丂丏三丂丅(Dictionary<String, Object> 世丗丘业三丙丅丌丝) { }

	internal static OfferProgress 下东丙且七丛且丑一(Dictionary<String, Object> 丝丐丛东丌丈业丂与) { }

	internal void 丒丄丘不丝丐丆且丏(Dictionary<String, Object> 世丗丘业三丙丅丌丝) { }

}
