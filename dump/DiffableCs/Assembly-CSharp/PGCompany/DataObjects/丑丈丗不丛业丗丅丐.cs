namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::SteamInapp (198), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 丑丈丗不丛业丗丅丐
{
	public sealed class 丁七东丕下丒丌丒与
	{
		[JsonProperty("v")]
		internal decimal price; //Field offset: 0x10
		[JsonProperty("r")]
		internal string currency; //Field offset: 0x20
		[JsonProperty("c")]
		internal string clientPrice; //Field offset: 0x28
		[JsonProperty("s")]
		internal int serverPrice; //Field offset: 0x30

		public 丁七东丕下丒丌丒与() { }

	}

	public sealed class 丑丞不世丂业且丘与
	{
		[JsonProperty("ii")]
		internal int IndexID; //Field offset: 0x10
		[JsonProperty("l")]
		internal string localization; //Field offset: 0x18
		[JsonProperty("p")]
		internal Dictionary<String, 丁七东丕下丒丌丒与> prices; //Field offset: 0x20

		public 丑丞不世丂业且丘与() { }

	}

	[JsonProperty("i")]
	internal Dictionary<String, 丑丞不世丂业且丘与> inapps; //Field offset: 0x10

	public 丑丈丗不丛业丗丅丐() { }

}
