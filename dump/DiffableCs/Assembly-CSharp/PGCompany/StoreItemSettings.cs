namespace PGCompany;

internal class StoreItemSettings
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair<丝且世丝丐业丏丂丟, 丅万丟丂丆丙且一丂>, int> <>9__6_0; //Field offset: 0x8
		public static Func<KeyValuePair<丝且世丝丐业丏丂丟, 丅万丟丂丆丙且一丂>, 丅万丟丂丆丙且一丂> <>9__6_1; //Field offset: 0x10
		public static Func<KeyValuePair<int, 丅万丟丂丆丙且一丂>, 丝且世丝丐业丏丂丟> <>9__7_0; //Field offset: 0x18
		public static Func<KeyValuePair<int, 丅万丟丂丆丙且一丂>, 丅万丟丂丆丙且一丂> <>9__7_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal 丅万丟丂丆丙且一丂 三丅一下丄丘不七丏(KeyValuePair<丝且世丝丐业丏丂丟, 丅万丟丂丆丙且一丂> pair) { }

		internal 丅万丟丂丆丙且一丂 丏丝丌丞丒丗丗下丑(KeyValuePair<int, 丅万丟丂丆丙且一丂> pair) { }

		internal 丝且世丝丐业丏丂丟 丑丕丝丏丞且丐下且(KeyValuePair<int, 丅万丟丂丆丙且一丂> pair) { }

		internal int 专一丐万丙与丈丌丟(KeyValuePair<丝且世丝丐业丏丂丟, 丅万丟丂丆丙且一丂> pair) { }

	}

	[JsonConverter(typeof(丌丆丄万不丅三一七))]
	[JsonProperty("ip")]
	internal 丅万丟丂丆丙且一丂 ItemParams; //Field offset: 0x10
	[JsonProperty("d")]
	internal 丒丘丁丆东三丑丝丌 Division; //Field offset: 0x50
	[JsonConverter(typeof(丌丆丄万不丅三一七))]
	[JsonProperty("pp")]
	internal 丅万丟丂丆丙且一丂 PurchasePrice; //Field offset: 0x58
	[JsonProperty("cd")]
	internal int CountDetails; //Field offset: 0x98
	[JsonProperty(PropertyName = "ups", ItemConverterType = typeof(丌丆丄万不丅三一七))]
	private Dictionary<丝且世丝丐业丏丂丟, 丅万丟丂丆丙且一丂> _upgradePrices; //Field offset: 0xA0

	internal Dictionary<int, 丅万丟丂丆丙且一丂> UpgradePrices
	{
		 get { } //Length: 467
		 set { } //Length: 506
	}

	public StoreItemSettings() { }

	internal Dictionary<int, 丅万丟丂丆丙且一丂> get_UpgradePrices() { }

	internal void set_UpgradePrices(Dictionary<int, 丅万丟丂丆丙且一丂> 丁丗世下七丒丑丏丒) { }

}
