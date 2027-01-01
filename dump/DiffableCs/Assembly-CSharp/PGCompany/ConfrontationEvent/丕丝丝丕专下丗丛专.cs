namespace PGCompany.ConfrontationEvent;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 丕丝丝丕专下丗丛专
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<string, string[]> <>9__9_0; //Field offset: 0x8
		public static Func<string[], ValueTuple<int, int>> <>9__9_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string[] 下万丌七丞丕丘世下(string x) { }

		internal ValueTuple<int, int> 丏下七丕世与且丆丗(string[] x) { }

	}

	[JsonProperty("m")]
	internal 三丌业丏专七丘三丕 GameMode; //Field offset: 0x10
	[JsonProperty("pw")]
	private List<string> PointsWin; //Field offset: 0x18
	[JsonProperty("rw")]
	internal List<int> RewardWin; //Field offset: 0x20
	[JsonProperty("pl")]
	private List<string> PointsLoose; //Field offset: 0x28
	[JsonProperty("rl")]
	internal List<int> RewardLoose; //Field offset: 0x30
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"from", "to"})]
	private List<ValueTuple<int, int>> 一丅七丛丄丗东丕丅; //Field offset: 0x38
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"from", "to"})]
	private List<ValueTuple<int, int>> 丞不丈丈丁丑丑世上; //Field offset: 0x40

	public 丕丝丝丕专下丗丛专() { }

	internal List<ValueTuple<int, int>> 丁丟丌世丙不丏丅与() { }

	internal List<ValueTuple<int, int>> 丈丞丂专丛七七丘丘() { }

	private List<ValueTuple<int, int>> 丘丙丒丄丏东丟丆丝(List<string> 丛东世三下丝丅丈丈) { }

}
