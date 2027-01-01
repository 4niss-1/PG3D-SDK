namespace PGCompany.LootBoxSystem;

[JsonObject(MemberSerialization::OptIn (1))]
[世丞下丛不且专三丕(ConfigId::LootBoxesProviderClan (158), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 丅三三业与丝万上丝
{
	internal class 一不一且丒丆丗一七
	{
		[JsonProperty("c")]
		internal 七丁丏丒三丁业业且 Category; //Field offset: 0x10
		[JsonProperty("d")]
		internal 丒丘丁丆东三丑丝丌 Division; //Field offset: 0x14
		[JsonProperty("i")]
		internal 丝且世丝丐业丏丂丟 LootBoxIndex; //Field offset: 0x18
		[JsonProperty("pr")]
		internal List<丝且世丝丐业丏丂丟> Prices; //Field offset: 0x20
		[JsonProperty("po")]
		internal List<丝且世丝丐业丏丂丟> Points; //Field offset: 0x28
		[JsonProperty("rs")]
		internal List<三丒丝丅三一丕丞丈> LootBoxRaritySettings; //Field offset: 0x30

		public 一不一且丒丆丗一七() { }

	}

	internal class 丈丑丌丟丐专丗丅专
	{
		[JsonProperty("i")]
		internal 丝且世丝丐业丏丂丟 ItemIndex; //Field offset: 0x10
		[JsonProperty("c")]
		internal 丝且世丝丐业丏丂丟 Count; //Field offset: 0x18
		[JsonProperty("w")]
		internal 丝且世丝丐业丏丂丟 Weight; //Field offset: 0x20

		public 丈丑丌丟丐专丗丅专() { }

	}

	internal class 三丒丝丅三一丕丞丈
	{
		[JsonProperty("i")]
		internal 丝且世丝丐业丏丂丟 LootBoxIndex; //Field offset: 0x10
		[JsonProperty("r")]
		internal ItemRarity Rarity; //Field offset: 0x18
		[JsonProperty("d")]
		internal 丏三一丌丞下丝丘且 DropChance; //Field offset: 0x1C
		[JsonProperty("c")]
		internal 丝且世丝丐业丏丂丟 BaseCount; //Field offset: 0x30
		[JsonProperty("w")]
		internal 丝且世丝丐业丏丂丟 BaseWeight; //Field offset: 0x38
		[JsonProperty("ii")]
		internal List<丝且世丝丐业丏丂丟> ItemIndexes; //Field offset: 0x40
		[JsonProperty("is")]
		internal List<丈丑丌丟丐专丗丅专> ItemsSettings; //Field offset: 0x48

		public 三丒丝丅三一丕丞丈() { }

	}

	internal class 丛丕丟丗丛不丌丆万
	{
		[JsonProperty("i")]
		internal 丝且世丝丐业丏丂丟 LootBoxIndex; //Field offset: 0x10
		[JsonProperty("p")]
		internal 丝且世丝丐业丏丂丟 Points; //Field offset: 0x18

		public 丛丕丟丗丛不丌丆万() { }

	}

	[JsonProperty("s")]
	internal 丛丕丟丗丛不丌丆万 SuperLootBoxSettings; //Field offset: 0x10
	[JsonProperty("l")]
	internal List<一不一且丒丆丗一七> LootBoxMainSettings; //Field offset: 0x18

	public 丅三三业与丝万上丝() { }

}
