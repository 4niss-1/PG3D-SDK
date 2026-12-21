namespace PGCompany;

[JsonObject(MemberSerialization::OptIn (1))]
[与丆一丟丌丑丄三丕(ConfigId::ChangeLog (117), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 丛丏丟丟丕丅丗丘丕
{
	[JsonObject(MemberSerialization::OptIn (1))]
	public class 万一不丄丐丄丈丅丄
	{
		[JsonProperty("vb")]
		internal string VersionForBanner; //Field offset: 0x10
		[JsonConverter(typeof(IsoDateTimeConverter))]
		[JsonProperty("ds")]
		internal DateTime DateStart; //Field offset: 0x18
		[JsonConverter(typeof(IsoDateTimeConverter))]
		[JsonProperty("de")]
		internal DateTime DateEnd; //Field offset: 0x20
		[JsonProperty("vr")]
		internal string VersionForReward; //Field offset: 0x28
		[JsonProperty("r")]
		internal List<七丗丛丁丗与三不万> Rewards; //Field offset: 0x30
		[JsonProperty("mt")]
		internal string MainTexture; //Field offset: 0x38
		[JsonProperty("kt")]
		internal string KeyTitle; //Field offset: 0x40
		[JsonProperty("kb")]
		internal string KeyBody; //Field offset: 0x48
		[JsonProperty("kr")]
		internal string KeyTextReward; //Field offset: 0x50

		public 万一不丄丐丄丈丅丄() { }

	}

	[JsonProperty("as")]
	internal List<万一不丄丐丄丈丅丄> AllSettings; //Field offset: 0x10
	[JsonProperty("ol")]
	internal 丅丂丈丄丆丟专丟万 OpenLevel; //Field offset: 0x18
	[JsonProperty("tl")]
	internal 丅丂丈丄丆丟专丟万 TimeLife; //Field offset: 0x20

	public 丛丏丟丟丕丅丗丘丕() { }

}
