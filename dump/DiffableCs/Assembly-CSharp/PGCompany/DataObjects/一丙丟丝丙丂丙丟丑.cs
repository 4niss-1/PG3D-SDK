namespace PGCompany.DataObjects;

internal sealed class 一丙丟丝丙丂丙丟丑
{
	[JsonProperty("i")]
	internal 丝且世丝丐业丏丂丟 Index; //Field offset: 0x10
	[JsonProperty(PropertyName = "d", ItemConverterType = typeof(丝不上上丌七下七世), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丝且世丝丐业丏丂丟> AdsDelay; //Field offset: 0x18
	[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<string> Slots; //Field offset: 0x20

	public 一丙丟丝丙丂丙丟丑() { }

}
