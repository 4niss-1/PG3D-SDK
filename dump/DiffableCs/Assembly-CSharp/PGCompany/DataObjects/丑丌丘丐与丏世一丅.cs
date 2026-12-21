namespace PGCompany.DataObjects;

internal sealed class 丑丌丘丐与丏世一丅
{
	[JsonProperty("i")]
	internal 丅丂丈丄丆丟专丟万 Index; //Field offset: 0x10
	[JsonProperty(PropertyName = "d", ItemConverterType = typeof(丄丆丏上且丟业与丅), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丅丂丈丄丆丟专丟万> AdsDelay; //Field offset: 0x18
	[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<String> Slots; //Field offset: 0x20

	public 丑丌丘丐与丏世一丅() { }

}
