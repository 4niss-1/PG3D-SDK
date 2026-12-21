namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::SocialReward (150), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 丆丟一且不丐丆丐世
{
	public class 丑万丝丞丆世丗丆丐
	{
		[JsonProperty("v")]
		internal 丅丂丈丄丆丟专丟万 Version; //Field offset: 0x10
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

		public 丑万丝丞丆世丗丆丐() { }

	}

	public class 丛不丕专丐丈上且东
	{
		[JsonProperty("s")]
		internal string Social; //Field offset: 0x10
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x18
		[JsonProperty("o")]
		internal int Order; //Field offset: 0x1C
		[JsonProperty("r", ItemConverterType = typeof(七丐丞丒业一一三世))]
		internal List<七丗丛丁丗与三不万> Reward; //Field offset: 0x20

		public 丛不丕专丐丈上且东() { }

	}

	[JsonProperty("c")]
	internal 丑万丝丞丆世丗丆丐 CommonSetting; //Field offset: 0x10
	[JsonProperty("s")]
	internal List<丛不丕专丐丈上且东> SocialSettings; //Field offset: 0x18

	public 丆丟一且不丐丆丐世() { }

}
