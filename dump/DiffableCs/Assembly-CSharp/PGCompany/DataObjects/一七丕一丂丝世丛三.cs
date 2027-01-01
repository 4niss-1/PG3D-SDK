namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::SteamInapp (198), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 一七丕一丂丝世丛三
{
	internal sealed class 七与丈世丅丗丅下三
	{
		[JsonProperty("v")]
		internal decimal price; //Field offset: 0x10
		[JsonProperty("r")]
		internal string currency; //Field offset: 0x20
		[JsonProperty("c")]
		internal string clientPrice; //Field offset: 0x28
		[JsonProperty("s")]
		internal int serverPrice; //Field offset: 0x30

		public 七与丈世丅丗丅下三() { }

	}

	internal sealed class 东丄丒三丒丆与丙丙
	{
		[JsonProperty("ii")]
		internal int IndexID; //Field offset: 0x10
		[JsonProperty("l")]
		internal string localization; //Field offset: 0x18
		[JsonProperty("p")]
		internal Dictionary<string, 七与丈世丅丗丅下三> prices; //Field offset: 0x20

		public 东丄丒三丒丆与丙丙() { }

	}

	[JsonProperty("i")]
	internal Dictionary<string, 东丄丒三丒丆与丙丙> inapps; //Field offset: 0x10

	public 一七丕一丂丝世丛三() { }

}
