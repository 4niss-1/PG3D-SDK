namespace PGCompany.DataObjects;

[JsonObject(MemberSerialization::OptIn (1))]
internal class 丅三丝不丟下丏下三
{
	private string 丒丅丝上丝丆业丌丞; //Field offset: 0x10
	[JsonProperty("i", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int ItemIndexTable; //Field offset: 0x18
	[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string ItemIdTable; //Field offset: 0x20
	[JsonProperty("r", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool HasReceipt; //Field offset: 0x28
	[JsonProperty("t")]
	internal GiftCategoryType ItemType; //Field offset: 0x2C
	[JsonProperty("s")]
	internal GiftSettingType Setting; //Field offset: 0x30
	[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool ItemEnabled; //Field offset: 0x34

	internal string 丟丑丄丘丄丑丒与下
	{
		 get { } //Length: 95
	}

	public 丅三丝不丟下丏下三() { }

	internal string 丝三丟与上丗万一丏() { }

}
