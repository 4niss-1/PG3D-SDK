namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::GameModeMechanics (204), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 与业丞三与不丒丁丝
{
	internal sealed class 一丏上丕丂丅下丙下
	{
		[JsonProperty("i")]
		internal 丝且世丝丐业丏丂丟 Id; //Field offset: 0x10
		[JsonProperty("at")]
		internal 不东下丟丗丛丑万业 Type; //Field offset: 0x18
		[JsonProperty("sd")]
		internal DateTime StartDate; //Field offset: 0x20
		[JsonProperty("ed")]
		internal DateTime EndDate; //Field offset: 0x28
		[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 三丌业丏专七丘三丕 GameMode; //Field offset: 0x30
		[JsonProperty("m", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丝且世丝丐业丏丂丟> Maps; //Field offset: 0x38
		[JsonProperty("ist", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<bool> IsTournament; //Field offset: 0x40
		[JsonProperty("ii", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 ItemIndex; //Field offset: 0x44
		[JsonProperty("dr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal IntInterval DropRange; //Field offset: 0x50
		[JsonProperty("dc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丏三一丌丞下丝丘且 DropChance; //Field offset: 0x58
		[JsonProperty("pm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string PrefabInMatch; //Field offset: 0x70
		[JsonProperty("lo", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丝且世丝丐业丏丂丟 LevelOpen; //Field offset: 0x78

		public 一丏上丕丂丅下丙下() { }

	}

	[JsonProperty("sh", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<一丏上丕丂丅下丙下> Schedule; //Field offset: 0x10

	public 与业丞三与不丒丁丝() { }

}
