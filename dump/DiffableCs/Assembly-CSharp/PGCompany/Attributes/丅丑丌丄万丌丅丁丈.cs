namespace PGCompany.Attributes;

internal class 丅丑丌丄万丌丅丁丈
{
	[JsonProperty("i")]
	internal 丝且世丝丐业丏丂丟 AttributeIndex; //Field offset: 0x10
	[JsonProperty("t")]
	internal 丅丏下丙万万丈丂丅 Type; //Field offset: 0x18
	[JsonProperty("v")]
	internal 丝且世丝丐业丏丂丟 Value; //Field offset: 0x1C
	[JsonProperty("f", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Nullable<decimal> FractionalValue; //Field offset: 0x28
	[JsonIgnore]
	internal string 丆丌丙丒丄丐丞丘丏; //Field offset: 0x40

	internal decimal 丙丄与丙与专丘丝三
	{
		 get { } //Length: 187
	}

	public 丅丑丌丄万丌丅丁丈() { }

	internal bool 丒且丛且丏上上丙三() { }

	internal decimal 丛丂丌且丈丈丏业丒() { }

}
