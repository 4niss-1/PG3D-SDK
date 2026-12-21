namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::PixelLegends (144), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal class 丛丂丛丑下上丞三万
{
	public class 丒丗东丟丏丒丑丁专
	{
		[JsonProperty("mp")]
		internal string ModePresetName; //Field offset: 0x10
		[JsonProperty("sct")]
		internal double StartChoosingTime; //Field offset: 0x18
		[JsonProperty("it")]
		internal double ImmortalTime; //Field offset: 0x20
		[JsonProperty("rt")]
		internal double RespawnTime; //Field offset: 0x28
		[JsonProperty("ct")]
		internal double ChoosingTime; //Field offset: 0x30
		[JsonProperty("spt")]
		internal double SuicidePenaltyTime; //Field offset: 0x38
		[JsonProperty("mt")]
		internal double MatchTime; //Field offset: 0x40
		[JsonProperty("btcp")]
		internal string BlueTeamCharPresetID; //Field offset: 0x48
		[JsonProperty("rtcp")]
		internal string RedTeamCharPresetID; //Field offset: 0x50

		public 丒丗东丟丏丒丑丁专() { }

	}

	[JsonProperty("dn")]
	internal string DefaultLoadout; //Field offset: 0x10
	[JsonProperty("ml")]
	internal Dictionary<String, 丒丗东丟丏丒丑丁专> ModeLoadouts; //Field offset: 0x18
	[JsonProperty("cl")]
	internal Dictionary<String, 丄丘丕丄与丕世丗丟> CharLoadouts; //Field offset: 0x20

	public 丛丂丛丑下上丞三万() { }

}
