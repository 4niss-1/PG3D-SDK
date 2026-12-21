namespace PGCompany.BM;

internal class 丄丄丁丌丑丂丌一丘 : ICloneable
{
	public class 丘丒与与丆丙上丈专 : ICloneable, IEquatable<丘丒与与丆丙上丈专>
	{
		[JsonProperty("i")]
		internal int CellId; //Field offset: 0x10
		[JsonProperty("o")]
		internal bool Opened; //Field offset: 0x14
		[JsonConverter(typeof(七丐丞丒业一一三世))]
		[JsonProperty("r")]
		internal 七丗丛丁丗与三不万 Reward; //Field offset: 0x18
		[JsonConverter(typeof(七丐丞丒业一一三世))]
		[JsonProperty("br")]
		internal 七丗丛丁丗与三不万 BuildReward; //Field offset: 0x58
		[JsonConverter(typeof(七丐丞丒业一一三世))]
		[JsonProperty("p")]
		internal 七丗丛丁丗与三不万 Price; //Field offset: 0x98

		[Obsolete("this constructor only for serializator !!!", True)]
		internal 丘丒与与丆丙上丈专() { }

		internal 丘丒与与丆丙上丈专(int 丛丈与丐丘丁丗专专, 七丗丛丁丗与三不万 不丌丝东业丐不丞丅, 七丗丛丁丗与三不万 丒丛丏丂丞丘丄丕世, 七丗丛丁丗与三不万 丕业丕丄三丏丗七专) { }

		public override object Clone() { }

		public override bool Equals(丘丒与与丆丙上丈专 丑丙与与万不世丈三) { }

		public virtual bool Equals(object 丅丆丏丄七丂丑世七) { }

		public virtual int GetHashCode() { }

		internal Dictionary<String, Object> 三丆丅丘丒丝丗丗丘() { }

	}

	[JsonProperty("s")]
	internal int SeasonId; //Field offset: 0x10
	[JsonProperty("ws")]
	internal int ClanWarSeasonId; //Field offset: 0x14
	[JsonProperty("c")]
	internal Dictionary<Int32, 丘丒与与丆丙上丈专> Cells; //Field offset: 0x18
	[JsonProperty("rc")]
	internal 丅丂丈丄丆丟专丟万 RefreshConter; //Field offset: 0x20

	public 丄丄丁丌丑丂丌一丘() { }

	public override object Clone() { }

}
