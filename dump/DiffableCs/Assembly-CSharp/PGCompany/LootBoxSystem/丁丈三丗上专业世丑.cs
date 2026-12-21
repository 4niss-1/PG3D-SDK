namespace PGCompany.LootBoxSystem;

[JsonObject(MemberSerialization::OptIn (1))]
[与丆一丟丌丑丄三丕(ConfigId::LootBoxesProviderUniversal (157), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 丁丈三丗上专业世丑
{
	[JsonProperty("rd")]
	internal List<东丘三丆丘丈万业东> LootBoxRateDatas; //Field offset: 0x10
	[JsonProperty("id")]
	internal List<东三丐一一丞且丙且> LootBoxItemDatas; //Field offset: 0x18
	[JsonProperty("af")]
	internal List<丝世丅丗丘东下丂丘> LootBoxAttrFilter; //Field offset: 0x20
	[JsonProperty("am")]
	internal List<丏丝丞丆丑与丌上不> LootBoxAttrModifier; //Field offset: 0x28

	public 丁丈三丗上专业世丑() { }

}
