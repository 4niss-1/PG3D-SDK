namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::SocialReward (150), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 下世世丙业不东一丐
{
	internal class 不丛丟下专不丏业丘
	{
		[JsonProperty("v")]
		internal 丝且世丝丐业丏丂丟 Version; //Field offset: 0x10
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x18
		[JsonProperty("el")]
		internal bool IsEnableLobbyButton; //Field offset: 0x19
		[JsonProperty("c")]
		internal int Cooldown; //Field offset: 0x1C
		[JsonProperty("t")]
		internal string Title; //Field offset: 0x20
		[JsonProperty("st")]
		internal string SubTitle; //Field offset: 0x28
		[JsonProperty("s")]
		internal string Subscription; //Field offset: 0x30
		[JsonProperty("ex")]
		internal string Expression; //Field offset: 0x38

		public 不丛丟下专不丏业丘() { }

	}

	internal class 丐下丁丁且上丝丄丁
	{
		[JsonProperty("s")]
		internal string Social; //Field offset: 0x10
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x18
		[JsonProperty("o")]
		internal int Order; //Field offset: 0x1C
		[JsonProperty("r", ItemConverterType = typeof(丘丞万且丆丌丘且丟))]
		internal List<丅万丟丂丆丙且一丂> Reward; //Field offset: 0x20

		public 丐下丁丁且上丝丄丁() { }

	}

	[JsonProperty("c")]
	internal 不丛丟下专不丏业丘 CommonSetting; //Field offset: 0x10
	[JsonProperty("s")]
	internal List<丐下丁丁且上丝丄丁> SocialSettings; //Field offset: 0x18

	public 下世世丙业不东一丐() { }

}
