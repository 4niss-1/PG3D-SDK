namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::Tournaments_AntiCheat (264), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 丞丟东丏专丗世丕丁
{
	internal sealed class 丄丌丅丞丝丂专丝世
	{
		[JsonProperty("TournamentQuarantineEnabled")]
		internal bool TournamentQuarantineEnabled; //Field offset: 0x10
		[JsonConverter(typeof(丌下丕东丗丕丄丒丙))]
		[JsonProperty("QuarantineFromFlag")]
		internal 丁世丆且丐一七下丏 QuarantineFromFlag; //Field offset: 0x14

		public 丄丌丅丞丝丂专丝世() { }

	}

	internal sealed class 丝万丑丐丈丟丂丟三
	{
		[JsonProperty("Block")]
		internal string Block; //Field offset: 0x10
		[JsonProperty("Parameter")]
		internal string Parameter; //Field offset: 0x18
		[JsonProperty("Value")]
		internal Nullable<float> Value; //Field offset: 0x20
		[JsonConverter(typeof(丌下丕东丗丕丄丒丙))]
		[JsonProperty("Flag")]
		internal 丁世丆且丐一七下丏 Flag; //Field offset: 0x28
		[JsonProperty("Enabled")]
		internal bool Enabled; //Field offset: 0x2C

		public 丝万丑丐丈丟丂丟三() { }

	}

	[JsonProperty("Parameters")]
	internal List<丝万丑丐丈丟丂丟三> Parameters; //Field offset: 0x10
	[JsonProperty("System")]
	internal 丄丌丅丞丝丂专丝世 System; //Field offset: 0x18

	public 丞丟东丏专丗世丕丁() { }

}
