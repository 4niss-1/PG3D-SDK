namespace PGCompany;

internal class ModulesContainer
{
	internal class 不丂世丆丞丐且丛丗
	{
		[JsonProperty("l")]
		internal 丝且世丝丐业丏丂丟 Level; //Field offset: 0x10
		[JsonProperty("c")]
		internal 丝且世丝丐业丏丂丟 Capacity; //Field offset: 0x18
		[JsonProperty("w")]
		internal Dictionary<ItemRarity, List<丝且世丝丐业丏丂丟>> Weights; //Field offset: 0x20

		public 不丂世丆丞丐且丛丗() { }

	}

	internal class 业一世下丑与丝不东
	{
		internal class 与丗一与东丅丘丁丁
		{
			[JsonProperty(PropertyName = "t", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
			internal ModuleType Type; //Field offset: 0x10
			[JsonProperty(PropertyName = "c", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
			internal ModuleCategory Category; //Field offset: 0x14

			public 与丗一与东丅丘丁丁() { }

		}

		[JsonProperty("m")]
		internal List<与丗一与东丅丘丁丁> Modules; //Field offset: 0x10
		[JsonProperty("g")]
		internal string Gadget; //Field offset: 0x18

		internal bool 七且且业专万丘三七
		{
			 get { } //Length: 77
		}

		internal string 上丆丏丅世丏丄万丑
		{
			 get { } //Length: 185
		}

		internal List<丒七丄丌丙丐丄丞丘> 业下东丅一丏丏丞丂
		{
			 get { } //Length: 801
		}

		public 业一世下丑与丝不东() { }

		internal bool 与丏丏丝丞丐丑丟丕() { }

		internal string 丐丘三丈不丏丑丘与() { }

		internal List<丒七丄丌丙丐丄丞丘> 且上不一丆七丁业下() { }

	}

	[JsonProperty("modules")]
	internal List<ModuleDataV1> Modules_v1; //Field offset: 0x10
	[JsonProperty("modules_v2")]
	internal List<ModuleData> Modules_v2; //Field offset: 0x18
	[JsonProperty("storage")]
	internal List<丝丐丆丐丟丆万丛丛> Storages; //Field offset: 0x20
	[JsonProperty("energy")]
	internal List<不丂世丆丞丐且丛丗> Energyes; //Field offset: 0x28
	[JsonProperty("common")]
	internal 不丟且丐丈与不丏专 CommonSettings; //Field offset: 0x30
	[JsonProperty("migrate")]
	internal GenerationPropertyes MigrateProperties; //Field offset: 0x38
	[JsonProperty("sets")]
	internal List<业一世下丑与丝不东> Sets; //Field offset: 0x40

	public ModulesContainer() { }

}
