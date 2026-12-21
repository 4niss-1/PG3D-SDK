namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::SteamAchievements (207), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 与丟丈且不丁丘一丆
{
	public sealed class 丈丑丝七专世丛专丘
	{
		[JsonProperty("i")]
		internal 丅丂丈丄丆丟专丟万 Index; //Field offset: 0x10
		[DefaultValue(True)]
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x18
		[JsonProperty("n")]
		internal string Name; //Field offset: 0x20
		[JsonProperty("s")]
		internal string Stat; //Field offset: 0x28
		[JsonProperty("as", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal GameTaskActionSettings ActionSettings; //Field offset: 0x30

		public 丈丑丝七专世丛专丘() { }

	}

	[JsonProperty("ts")]
	internal List<丈丑丝七专世丛专丘> TaskSettings; //Field offset: 0x10

	public 与丟丈且不丁丘一丆() { }

}
