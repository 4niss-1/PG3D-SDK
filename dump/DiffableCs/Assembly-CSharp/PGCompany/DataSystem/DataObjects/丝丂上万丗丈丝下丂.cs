namespace PGCompany.DataSystem.DataObjects;

[世丞下丛不且专三丕(ConfigId::NewbiesTutorialFtue (230), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 丝丂上万丗丈丝下丂
{
	internal sealed class 丌丘万专世丐不丏一
	{
		[JsonProperty("vmin")]
		internal Version VersionCodeMin; //Field offset: 0x10
		[JsonProperty("vmax")]
		internal Version VersionCodeMax; //Field offset: 0x18
		[JsonProperty("tv")]
		internal int TutorialVersion; //Field offset: 0x20

		public 丌丘万专世丐不丏一() { }

	}

	[JsonProperty("r")]
	internal List<丌丘万专世丐不丏一> Rules; //Field offset: 0x10

	public 丝丂上万丗丈丝下丂() { }

}
