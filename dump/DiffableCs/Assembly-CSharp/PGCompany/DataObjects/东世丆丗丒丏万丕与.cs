namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::Tournaments_AntiCheat (264), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 东世丆丗丒丏万丕与
{
	public sealed class 丘丑丂上丏丐丒东下
	{
		[JsonProperty("Block")]
		internal string Block; //Field offset: 0x10
		[JsonProperty("Parameter")]
		internal string Parameter; //Field offset: 0x18
		[JsonProperty("Value")]
		internal Nullable<Single> Value; //Field offset: 0x20
		[JsonConverter(typeof(三与丏不七丞上业七))]
		[JsonProperty("Flag")]
		internal 一上丝丑丘三下丟丁 Flag; //Field offset: 0x28
		[JsonProperty("Enabled")]
		internal bool Enabled; //Field offset: 0x2C

		public 丘丑丂上丏丐丒东下() { }

	}

	public sealed class 丙丁丗丏三丒丁丑一
	{
		[JsonProperty("TournamentQuarantineEnabled")]
		internal bool TournamentQuarantineEnabled; //Field offset: 0x10
		[JsonConverter(typeof(三与丏不七丞上业七))]
		[JsonProperty("QuarantineFromFlag")]
		internal 一上丝丑丘三下丟丁 QuarantineFromFlag; //Field offset: 0x14

		public 丙丁丗丏三丒丁丑一() { }

	}

	[JsonProperty("Parameters")]
	internal List<丘丑丂上丏丐丒东下> Parameters; //Field offset: 0x10
	[JsonProperty("System")]
	internal 丙丁丗丏三丒丁丑一 System; //Field offset: 0x18

	public 东世丆丗丒丏万丕与() { }

}
