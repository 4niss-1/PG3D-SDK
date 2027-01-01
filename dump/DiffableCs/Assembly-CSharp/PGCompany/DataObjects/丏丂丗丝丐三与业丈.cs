namespace PGCompany.DataObjects;

[JsonObject(MemberSerialization::OptIn (1))]
public class 丏丂丗丝丐三与业丈
{
	[JsonProperty("On")]
	public Nullable<bool> enabled; //Field offset: 0x10
	[JsonProperty("WD")]
	public Nullable<bool> weaponDex; //Field offset: 0x12
	[JsonProperty("T")]
	public Nullable<bool> ticketsAvailable; //Field offset: 0x14
	[JsonProperty("L")]
	public int level; //Field offset: 0x18
	[JsonProperty("L3")]
	public int level3; //Field offset: 0x1C
	[JsonProperty("G")]
	public int grade; //Field offset: 0x20
	[JsonProperty("PC")]
	public float priceCoeff; //Field offset: 0x24
	[JsonProperty("BC")]
	public Nullable<int> buyCurrency; //Field offset: 0x28
	[JsonProperty("UC")]
	public Nullable<int> upgradeCurrency; //Field offset: 0x30
	[JsonProperty("AA")]
	public bool almanachAdsAvailable; //Field offset: 0x38
	[JsonProperty("AvA")]
	public Nullable<int> availableForBuy; //Field offset: 0x3C
	[JsonProperty("HC")]
	public Nullable<int> hiddenFromCraft; //Field offset: 0x44
	[JsonProperty("CR")]
	public Nullable<int> craftableWithoutSet; //Field offset: 0x4C

	public 丏丂丗丝丐三与业丈() { }

}
