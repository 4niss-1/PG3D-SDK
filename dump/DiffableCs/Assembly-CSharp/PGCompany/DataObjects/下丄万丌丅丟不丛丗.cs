namespace PGCompany.DataObjects;

internal class 下丄万丌丅丟不丛丗
{
	[JsonProperty("FString")]
	internal string FString; //Field offset: 0x10
	[JsonProperty("FInt")]
	internal int FInt; //Field offset: 0x18
	[JsonProperty("FFloat")]
	internal float FFloat; //Field offset: 0x1C
	[JsonProperty("FOfferItemType")]
	internal OfferItemType FOfferItemType; //Field offset: 0x20
	[JsonProperty("FItemParams")]
	internal 丅万丟丂丆丙且一丂 FItemParams; //Field offset: 0x28
	[JsonProperty("FItemPrice")]
	internal 丕万丑丗丏丟万东丟 FItemPrice; //Field offset: 0x68
	[JsonProperty("FSaltedInt")]
	internal 丝且世丝丐业丏丂丟 FSaltedInt; //Field offset: 0x70
	[JsonProperty("FCompoundTag")]
	internal 丒丒下东上业丄丌不 FCompoundTag; //Field offset: 0x78
	[JsonProperty("LInt")]
	internal List<int> LInt; //Field offset: 0x80
	[JsonProperty("LOfferItemType")]
	internal List<OfferItemType> LOfferItemType; //Field offset: 0x88
	[JsonProperty("LCompoundTag")]
	internal List<丒丒下东上业丄丌不> LCompoundTag; //Field offset: 0x90
	[JsonProperty("LItemPrice")]
	internal List<丕万丑丗丏丟万东丟> LItemPrice; //Field offset: 0x98
	[JsonProperty("LSaltedInt")]
	internal List<丝且世丝丐业丏丂丟> LSaltedInt; //Field offset: 0xA0
	[JsonProperty("DIntInt")]
	internal Dictionary<int, int> DIntInt; //Field offset: 0xA8
	[JsonProperty("DIntOfferItemType")]
	internal Dictionary<int, OfferItemType> DIntOfferItemType; //Field offset: 0xB0
	[JsonProperty("DOfferItemTypeItemPrice")]
	internal Dictionary<OfferItemType, 丕万丑丗丏丟万东丟> DOfferItemTypeItemPrice; //Field offset: 0xB8
	[JsonProperty("DStringSaltedInt")]
	internal Dictionary<string, 丝且世丝丐业丏丂丟> DStringSaltedInt; //Field offset: 0xC0

	public 下丄万丌丅丟不丛丗() { }

}
