namespace Rilisoft.Offers;

internal class 丌丙丂上丟丏三一下
{
	internal class 丄且丛丟丘丈丞丐三
	{
		[JsonProperty("id")]
		internal int OfferId; //Field offset: 0x10
		[JsonProperty("ls")]
		internal int LevelStart; //Field offset: 0x14
		[JsonProperty("le")]
		internal int LevelEnd; //Field offset: 0x18
		[JsonProperty("is")]
		internal List<丅万丟丂丆丙且一丂> Items; //Field offset: 0x20
		[JsonProperty("p")]
		internal 丅万丟丂丆丙且一丂 Price; //Field offset: 0x28
		[JsonProperty("bp")]
		internal decimal BasePrice; //Field offset: 0x68
		[JsonProperty("sl")]
		internal int Sale; //Field offset: 0x78
		[JsonProperty("lt")]
		internal int LifeTime; //Field offset: 0x7C
		[JsonProperty("sd")]
		internal int ShowDelay; //Field offset: 0x80
		[JsonProperty("lk")]
		internal string LocKey; //Field offset: 0x88
		[JsonProperty("dk")]
		internal string DescriptionKey; //Field offset: 0x90

		public 丄且丛丟丘丈丞丐三() { }

	}

	[JsonProperty("i_season")]
	internal int SeasonId; //Field offset: 0x10
	[JsonProperty("o")]
	internal List<丄且丛丟丘丈丞丐三> Offers; //Field offset: 0x18

	public 丌丙丂上丟丏三一下() { }

}
