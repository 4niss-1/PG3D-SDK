namespace PGCompany;

[JsonObject(MemberSerialization::OptIn (1))]
[与丆一丟丌丑丄三丕(ConfigId::Tournament_1 (37), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
[与丆一丟丌丑丄三丕(ConfigId::Tournament_0 (36), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 与三三丆丂丕一丄丅
{
	[JsonObject(MemberSerialization::OptIn (1))]
	public sealed class 一丝丝且万丛三丑丄
	{
		[JsonProperty("id")]
		internal 丅丂丈丄丆丟专丟万 Id; //Field offset: 0x10
		[JsonProperty("r")]
		internal RatingLeague Rating; //Field offset: 0x18
		[JsonProperty("i")]
		internal string Info; //Field offset: 0x20
		[JsonProperty("t")]
		internal 丅丂丈丄丆丟专丟万 TotalPlayer; //Field offset: 0x28
		[JsonProperty("ds")]
		internal 丅丂丈丄丆丟专丟万 DropScore; //Field offset: 0x30
		[JsonProperty("dt")]
		internal 丅丂丈丄丆丟专丟万 DropThreshold; //Field offset: 0x38
		[JsonProperty("lt")]
		internal 丅丂丈丄丆丟专丟万 LiftThreshold; //Field offset: 0x40

		public 一丝丝且万丛三丑丄() { }

	}

	[JsonObject(MemberSerialization::OptIn (1))]
	public sealed class 下丕与丘不丆不丂且
	{
		[JsonProperty("l")]
		internal 丅丂丈丄丆丟专丟万 LeagueId; //Field offset: 0x10
		[JsonProperty("p")]
		internal 丅丂丈丄丆丟专丟万 Place; //Field offset: 0x18
		[JsonProperty("r")]
		internal List<七丗丛丁丗与三不万> Rewards; //Field offset: 0x20
		[JsonProperty("a")]
		internal List<丗丅三丟不丈丅丒丂> AttributeDatas; //Field offset: 0x28

		public 下丕与丘不丆不丂且() { }

	}

	[JsonObject(MemberSerialization::OptIn (1))]
	public sealed class 丗丅三丟不丈丅丒丂
	{
		[JsonProperty("a")]
		internal 丅丂丈丄丆丟专丟万 AttributeIndex; //Field offset: 0x10
		[JsonProperty("t")]
		internal 丁丏丅世上丛丈丝不 Type; //Field offset: 0x18
		[JsonProperty("v")]
		internal 丅丂丈丄丆丟专丟万 Value; //Field offset: 0x1C

		[JsonIgnore]
		internal 丄丘丒丒丛丙万东万 丄丘丒丒丛丙万东万
		{
			internal get { } //Length: 11
		}

		public 丗丅三丟不丈丅丒丂() { }

		internal 丄丘丒丒丛丙万东万 丅三丈东丂丗万丌丞() { }

	}

	[JsonProperty("l")]
	internal List<一丝丝且万丛三丑丄> LeaguesSettings; //Field offset: 0x10
	[JsonProperty("r")]
	internal List<下丕与丘不丆不丂且> RewardsSettings; //Field offset: 0x18

	public 与三三丆丂丕一丄丅() { }

}
