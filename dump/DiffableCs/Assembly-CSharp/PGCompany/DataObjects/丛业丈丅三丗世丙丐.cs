namespace PGCompany.DataObjects;

[JsonObject(MemberSerialization::OptIn (1))]
internal class 丛业丈丅三丗世丙丐
{
	[JsonProperty("c")]
	internal List<丅丂丈丄丆丟专丟万> Counts; //Field offset: 0x10
	[JsonProperty("p")]
	internal int Parity; //Field offset: 0x18
	[JsonProperty("t")]
	internal GiftCategoryType ItemType; //Field offset: 0x1C

	public 丛业丈丅三丗世丙丐() { }

}
