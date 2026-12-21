namespace PGCompany.DataSystem.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::NewbiesTutorialFtue (230), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 丅丐丈七与丆丛丛丐
{
	public sealed class 专世七丂丕上业且东
	{
		[JsonProperty("vmin")]
		internal Version VersionCodeMin; //Field offset: 0x10
		[JsonProperty("vmax")]
		internal Version VersionCodeMax; //Field offset: 0x18
		[JsonProperty("tv")]
		internal int TutorialVersion; //Field offset: 0x20

		public 专世七丂丕上业且东() { }

	}

	[JsonProperty("r")]
	internal List<专世七丂丕上业且东> Rules; //Field offset: 0x10

	public 丅丐丈七与丆丛丛丐() { }

}
