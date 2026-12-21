namespace PGCompany.LootBoxSystem;

[JsonObject(MemberSerialization::OptIn (1))]
internal sealed class 丝万丒丅丒且丅丗丌
{
	[JsonProperty("i")]
	internal 丅丂丈丄丆丟专丟万 Item; //Field offset: 0x10
	[JsonProperty("t")]
	internal 丛丝下丐丆世三丗丗 Type; //Field offset: 0x18
	[JsonProperty("pu", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string PrefabGui; //Field offset: 0x20
	[JsonProperty("oi", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string OfferIcon; //Field offset: 0x28
	[JsonProperty("pn", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string PrefabName; //Field offset: 0x30
	[JsonProperty("pi", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string PrefabIcon; //Field offset: 0x38
	[JsonProperty("tt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string TextTitle; //Field offset: 0x40
	[JsonProperty("td", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string TextDescription; //Field offset: 0x48
	[JsonProperty("o", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 与丆业业不丁且丄一 OpenAnimationType; //Field offset: 0x50
	[JsonProperty("r", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 一一丕丂不丑丛丘丏 RewardShowCaseType; //Field offset: 0x54
	[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool ShowObtained; //Field offset: 0x58
	[JsonProperty("ga", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string GuiApplyer; //Field offset: 0x60
	[JsonProperty("bo", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool BulkOpen; //Field offset: 0x68
	[JsonProperty("ip", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string ImagePattern; //Field offset: 0x70
	[JsonProperty("ao", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool AutoOpen; //Field offset: 0x78
	[JsonProperty("pp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string PrefabPresentation; //Field offset: 0x80

	internal int 丕丁丘丆下丞一丐一
	{
		internal get { } //Length: 11
	}

	public 丝万丒丅丒且丅丗丌() { }

	internal int 丘丐上且且一专丝丗() { }

}
