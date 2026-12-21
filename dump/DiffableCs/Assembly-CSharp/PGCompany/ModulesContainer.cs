namespace PGCompany;

internal class ModulesContainer
{
	public class 与丞专专丅丅丐与丑
	{
		public class 上东不丄上丂业丘一
		{
			[JsonProperty(PropertyName = "t", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
			internal ModuleType Type; //Field offset: 0x10
			[JsonProperty(PropertyName = "c", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
			internal ModuleCategory Category; //Field offset: 0x14

			public 上东不丄上丂业丘一() { }

		}

		[JsonProperty("m")]
		internal List<上东不丄上丂业丘一> Modules; //Field offset: 0x10
		[JsonProperty("g")]
		internal string Gadget; //Field offset: 0x18

		internal bool 丆与丟业不与七丟业
		{
			internal get { } //Length: 77
		}

		internal List<丈丅三丂丙丂丗丕七> 丑且丛三丞专东丏与
		{
			internal get { } //Length: 801
		}

		internal string 且业丗世丗三下万一
		{
			internal get { } //Length: 185
		}

		public 与丞专专丅丅丐与丑() { }

		internal List<丈丅三丂丙丂丗丕七> 七丏丞丌丛丏下东丘() { }

		internal string 丗东三丟丗世不丌丞() { }

		internal bool 丞丞丝三与丛丈且丕() { }

	}

	public class 业丐丑丐丌一丐丙丗
	{
		[JsonProperty("l")]
		internal 丅丂丈丄丆丟专丟万 Level; //Field offset: 0x10
		[JsonProperty("c")]
		internal 丅丂丈丄丆丟专丟万 Capacity; //Field offset: 0x18
		[JsonProperty("w")]
		internal Dictionary<ItemRarity, List`1<丅丂丈丄丆丟专丟万>> Weights; //Field offset: 0x20

		public 业丐丑丐丌一丐丙丗() { }

	}

	[JsonProperty("modules")]
	internal List<ModuleDataV1> Modules_v1; //Field offset: 0x10
	[JsonProperty("modules_v2")]
	internal List<ModuleData> Modules_v2; //Field offset: 0x18
	[JsonProperty("storage")]
	internal List<七丘不丒丌万丝丛与> Storages; //Field offset: 0x20
	[JsonProperty("energy")]
	internal List<业丐丑丐丌一丐丙丗> Energyes; //Field offset: 0x28
	[JsonProperty("common")]
	internal 东丄丘丕丄不一丛丙 CommonSettings; //Field offset: 0x30
	[JsonProperty("migrate")]
	internal GenerationPropertyes MigrateProperties; //Field offset: 0x38
	[JsonProperty("sets")]
	internal List<与丞专专丅丅丐与丑> Sets; //Field offset: 0x40

	public ModulesContainer() { }

}
