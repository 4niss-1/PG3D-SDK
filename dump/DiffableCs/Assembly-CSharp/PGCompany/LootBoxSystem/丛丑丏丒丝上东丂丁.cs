namespace PGCompany.LootBoxSystem;

[JsonObject(MemberSerialization::OptIn (1))]
[与丆一丟丌丑丄三丕(ConfigId::LootBoxesProviderClan (158), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 丛丑丏丒丝上东丂丁
{
	public class 三丐丞丂丗丛上下且
	{
		[JsonProperty("i")]
		internal 丅丂丈丄丆丟专丟万 LootBoxIndex; //Field offset: 0x10
		[JsonProperty("r")]
		internal ItemRarity Rarity; //Field offset: 0x18
		[JsonProperty("d")]
		internal 万丛世且丄丗丗东丆 DropChance; //Field offset: 0x1C
		[JsonProperty("c")]
		internal 丅丂丈丄丆丟专丟万 BaseCount; //Field offset: 0x30
		[JsonProperty("w")]
		internal 丅丂丈丄丆丟专丟万 BaseWeight; //Field offset: 0x38
		[JsonProperty("ii")]
		internal List<丅丂丈丄丆丟专丟万> ItemIndexes; //Field offset: 0x40
		[JsonProperty("is")]
		internal List<世丙不下丌丕丑丑与> ItemsSettings; //Field offset: 0x48

		public 三丐丞丂丗丛上下且() { }

	}

	public class 专东下丐丛丝下专丁
	{
		[JsonProperty("c")]
		internal 丟东且下丟一上丄丄 Category; //Field offset: 0x10
		[JsonProperty("d")]
		internal 与丒丟三丆不不丙丗 Division; //Field offset: 0x14
		[JsonProperty("i")]
		internal 丅丂丈丄丆丟专丟万 LootBoxIndex; //Field offset: 0x18
		[JsonProperty("pr")]
		internal List<丅丂丈丄丆丟专丟万> Prices; //Field offset: 0x20
		[JsonProperty("po")]
		internal List<丅丂丈丄丆丟专丟万> Points; //Field offset: 0x28
		[JsonProperty("rs")]
		internal List<三丐丞丂丗丛上下且> LootBoxRaritySettings; //Field offset: 0x30

		public 专东下丐丛丝下专丁() { }

	}

	public class 世专与丄丝丙丏丏与
	{
		[JsonProperty("i")]
		internal 丅丂丈丄丆丟专丟万 LootBoxIndex; //Field offset: 0x10
		[JsonProperty("p")]
		internal 丅丂丈丄丆丟专丟万 Points; //Field offset: 0x18

		public 世专与丄丝丙丏丏与() { }

	}

	public class 世丙不下丌丕丑丑与
	{
		[JsonProperty("i")]
		internal 丅丂丈丄丆丟专丟万 ItemIndex; //Field offset: 0x10
		[JsonProperty("c")]
		internal 丅丂丈丄丆丟专丟万 Count; //Field offset: 0x18
		[JsonProperty("w")]
		internal 丅丂丈丄丆丟专丟万 Weight; //Field offset: 0x20

		public 世丙不下丌丕丑丑与() { }

	}

	[JsonProperty("s")]
	internal 世专与丄丝丙丏丏与 SuperLootBoxSettings; //Field offset: 0x10
	[JsonProperty("l")]
	internal List<专东下丐丛丝下专丁> LootBoxMainSettings; //Field offset: 0x18

	public 丛丑丏丒丝上东丂丁() { }

}
