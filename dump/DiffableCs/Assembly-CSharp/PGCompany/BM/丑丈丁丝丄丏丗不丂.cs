namespace PGCompany.BM;

internal class 丑丈丁丝丄丏丗不丂 : ICloneable
{
	internal class 丆世丝专丑丟丅丐丏 : ICloneable, IEquatable<丆世丝专丑丟丅丐丏>
	{
		[JsonProperty("i")]
		internal int CellId; //Field offset: 0x10
		[JsonProperty("o")]
		internal bool Opened; //Field offset: 0x14
		[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
		[JsonProperty("r")]
		internal 丅万丟丂丆丙且一丂 Reward; //Field offset: 0x18
		[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
		[JsonProperty("br")]
		internal 丅万丟丂丆丙且一丂 BuildReward; //Field offset: 0x58
		[JsonConverter(typeof(丘丞万且丆丌丘且丟))]
		[JsonProperty("p")]
		internal 丅万丟丂丆丙且一丂 Price; //Field offset: 0x98

		[Obsolete("this constructor only for serializator !!!", True)]
		internal 丆世丝专丑丟丅丐丏() { }

		internal 丆世丝专丑丟丅丐丏(int 丝丈丌上丘丌丄丈丙, 丅万丟丂丆丙且一丂 丂上丟三东七世丕与, 丅万丟丂丆丙且一丂 万丞且丑丕上丐丑下, 丅万丟丂丆丙且一丂 丘且丁丄丈丗丆丒与) { }

		public object Clone() { }

		public bool Equals(丆世丝专丑丟丅丐丏 丆丘丒丘与丝丗丗万) { }

		public override bool Equals(object 丛且丈丕丅上下世不) { }

		public override int GetHashCode() { }

		internal Dictionary<string, object> 万下专下丒丏丗上且() { }

	}

	[JsonProperty("s")]
	internal int SeasonId; //Field offset: 0x10
	[JsonProperty("ws")]
	internal int ClanWarSeasonId; //Field offset: 0x14
	[JsonProperty("c")]
	internal Dictionary<int, 丆世丝专丑丟丅丐丏> Cells; //Field offset: 0x18
	[JsonProperty("rc")]
	internal 丝且世丝丐业丏丂丟 RefreshConter; //Field offset: 0x20

	public 丑丈丁丝丄丏丗不丂() { }

	public object Clone() { }

}
