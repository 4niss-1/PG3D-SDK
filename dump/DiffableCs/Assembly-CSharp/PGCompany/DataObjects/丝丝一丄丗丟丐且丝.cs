namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::ReportSystem (208), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 丝丝一丄丗丟丐且丝
{
	public sealed class 丁丄丆丛丕丛与与丟
	{
		[JsonProperty("t")]
		public string Type; //Field offset: 0x10
		[JsonProperty("h")]
		public string KeyHeader; //Field offset: 0x18
		[JsonProperty("d")]
		public string KeyDescription; //Field offset: 0x20

		public 丁丄丆丛丕丛与与丟() { }

	}

	public sealed class 丗专丏丁不丞丛专丏
	{
		[JsonProperty("t")]
		public string Type; //Field offset: 0x10
		[JsonProperty("s")]
		public int Score; //Field offset: 0x18

		public 丗专丏丁不丞丛专丏() { }

	}

	[JsonProperty("c")]
	internal List<丗专丏丁不丞丛专丏> CheatSettings; //Field offset: 0x10
	[JsonProperty("b")]
	internal List<丗专丏丁不丞丛专丏> InappropriateActSettings; //Field offset: 0x18
	[JsonProperty("l")]
	internal List<丁丄丆丛丕丛与与丟> Localizations; //Field offset: 0x20
	[JsonProperty("mrd")]
	internal int MaxReportPerDay; //Field offset: 0x28

	public 丝丝一丄丗丟丐且丝() { }

}
