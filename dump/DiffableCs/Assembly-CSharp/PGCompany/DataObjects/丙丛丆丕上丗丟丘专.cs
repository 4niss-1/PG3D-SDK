namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::GameModeNotifications (178), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 丙丛丆丕上丗丟丘专
{
	public class 上丕东与七丙丕丏与
	{
		[JsonProperty("p")]
		internal string Place; //Field offset: 0x10
		[JsonProperty("k")]
		internal string LabelKey; //Field offset: 0x18
		[JsonProperty("e")]
		internal bool IsEnabled; //Field offset: 0x20
		[JsonProperty("c")]
		internal int Cooldown; //Field offset: 0x24

		public 上丕东与七丙丕丏与() { }

	}

	[JsonProperty("s")]
	internal List<上丕东与七丙丕丏与> PlaceSettings; //Field offset: 0x10

	public 丙丛丆丕上丗丟丘专() { }

}
