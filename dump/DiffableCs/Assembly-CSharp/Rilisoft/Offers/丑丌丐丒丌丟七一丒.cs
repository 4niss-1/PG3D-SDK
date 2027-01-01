namespace Rilisoft.Offers;

internal class 丑丌丐丒丌丟七一丒
{
	[JsonProperty("id")]
	internal string Id; //Field offset: 0x10
	[JsonProperty(PropertyName = "rs", ItemConverterType = typeof(业丐丏丞上丈一丑丙))]
	internal List<OfferItem> SingleRewards; //Field offset: 0x18
	[JsonProperty(PropertyName = "rp", ItemConverterType = typeof(业丐丏丞上丈一丑丙))]
	internal List<OfferItem> RepeatableRewards; //Field offset: 0x20
	[JsonProperty("tw")]
	internal int TemporaryWeaponIndex; //Field offset: 0x28

	public 丑丌丐丒丌丟七一丒() { }

}
