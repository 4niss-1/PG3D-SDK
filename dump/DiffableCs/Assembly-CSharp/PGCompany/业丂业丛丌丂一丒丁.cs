namespace PGCompany;

internal sealed class 业丂业丛丌丂一丒丁
{
	[JsonProperty("si")]
	internal 丅丂丈丄丆丟专丟万 SeasonId; //Field offset: 0x10
	[JsonProperty("a", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 PopupAmount; //Field offset: 0x18
	[JsonConverter(typeof(丄丆丏上且丟业与丅))]
	[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 PopupCooldown; //Field offset: 0x20
	[JsonConverter(typeof(丄丆丏上且丟业与丅))]
	[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丅丂丈丄丆丟专丟万 PreviewTime; //Field offset: 0x28

	public 业丂业丛丌丂一丒丁() { }

}
