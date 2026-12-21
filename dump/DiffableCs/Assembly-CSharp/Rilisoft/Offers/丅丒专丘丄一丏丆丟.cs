namespace Rilisoft.Offers;

internal class 丅丒专丘丄一丏丆丟
{
	public class 丘丈丘丝丟且丅丟丂
	{
		[JsonProperty("id")]
		internal int OfferId; //Field offset: 0x10
		[JsonProperty("ls")]
		internal int LevelStart; //Field offset: 0x14
		[JsonProperty("le")]
		internal int LevelEnd; //Field offset: 0x18
		[JsonProperty("is")]
		internal List<七丗丛丁丗与三不万> Items; //Field offset: 0x20
		[JsonProperty("p")]
		internal 七丗丛丁丗与三不万 Price; //Field offset: 0x28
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

		public 丘丈丘丝丟且丅丟丂() { }

	}

	[JsonProperty("i_season")]
	internal int SeasonId; //Field offset: 0x10
	[JsonProperty("o")]
	internal List<丘丈丘丝丟且丅丟丂> Offers; //Field offset: 0x18

	public 丅丒专丘丄一丏丆丟() { }

}
