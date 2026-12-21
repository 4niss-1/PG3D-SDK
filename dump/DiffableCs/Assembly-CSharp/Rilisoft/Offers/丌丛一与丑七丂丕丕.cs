namespace Rilisoft.Offers;

internal class 丌丛一与丑七丂丕丕
{
	[JsonProperty("id")]
	internal string Id; //Field offset: 0x10
	[JsonProperty(PropertyName = "rs", ItemConverterType = typeof(丕世丆丄丙丐丏丕丈))]
	internal List<OfferItem> SingleRewards; //Field offset: 0x18
	[JsonProperty(PropertyName = "rp", ItemConverterType = typeof(丕世丆丄丙丐丏丕丈))]
	internal List<OfferItem> RepeatableRewards; //Field offset: 0x20
	[JsonProperty("tw")]
	internal int TemporaryWeaponIndex; //Field offset: 0x28

	public 丌丛一与丑七丂丕丕() { }

}
