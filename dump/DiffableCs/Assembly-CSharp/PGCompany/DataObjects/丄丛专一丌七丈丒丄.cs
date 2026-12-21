namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::GameModeMechanics (204), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 丄丛专一丌七丈丒丄
{
	public sealed class 不与丄丏丛丘丛丘丏
	{
		[JsonProperty("i")]
		internal 丅丂丈丄丆丟专丟万 Id; //Field offset: 0x10
		[JsonProperty("at")]
		internal 丈丗世丙与上丈丒丈 Type; //Field offset: 0x18
		[JsonProperty("sd")]
		internal DateTime StartDate; //Field offset: 0x20
		[JsonProperty("ed")]
		internal DateTime EndDate; //Field offset: 0x28
		[JsonProperty("g", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丐不丈丐下丒丝丈 GameMode; //Field offset: 0x30
		[JsonProperty("m", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal List<丅丂丈丄丆丟专丟万> Maps; //Field offset: 0x38
		[JsonProperty("ist", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal Nullable<Boolean> IsTournament; //Field offset: 0x40
		[JsonProperty("ii", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 ItemIndex; //Field offset: 0x44
		[JsonProperty("dr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal IntInterval DropRange; //Field offset: 0x50
		[JsonProperty("dc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 万丛世且丄丗丗东丆 DropChance; //Field offset: 0x58
		[JsonProperty("pm", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string PrefabInMatch; //Field offset: 0x70
		[JsonProperty("lo", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal 丅丂丈丄丆丟专丟万 LevelOpen; //Field offset: 0x78

		public 不与丄丏丛丘丛丘丏() { }

	}

	[JsonProperty("sh", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<不与丄丏丛丘丛丘丏> Schedule; //Field offset: 0x10

	public 丄丛专一丌七丈丒丄() { }

}
