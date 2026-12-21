namespace PGCompany.DataObjects;

internal class 业专丁丌丕丒三丏丗
{
	[JsonProperty("id")]
	internal string Id; //Field offset: 0x10
	[JsonProperty("e")]
	internal bool Enabled; //Field offset: 0x18
	[JsonProperty("nmt")]
	internal bool NeedModifierTime; //Field offset: 0x19
	[JsonProperty("t")]
	internal 东七且专丐专丄丒丂 Type; //Field offset: 0x1C
	[JsonProperty("min_p")]
	internal 丅丂丈丄丆丟专丟万 MinProgress; //Field offset: 0x20
	[JsonProperty("max_p")]
	internal 丅丂丈丄丆丟专丟万 MaxProgress; //Field offset: 0x28
	[JsonProperty("min_o")]
	internal 丅丂丈丄丆丟专丟万 MinOffset; //Field offset: 0x30
	[JsonProperty("max_o")]
	internal 丅丂丈丄丆丟专丟万 MaxOffset; //Field offset: 0x38
	[JsonProperty("nel")]
	internal string NoEmojiLoc; //Field offset: 0x40
	[JsonProperty("wel")]
	internal string WithEmojiLoc; //Field offset: 0x48
	[JsonProperty("aa")]
	internal string AlertAction; //Field offset: 0x50
	[JsonProperty("ip1", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	[世且丑万不不丗丝丈(0)]
	internal 丅丂丈丄丆丟专丟万 IntParam1; //Field offset: 0x58

	public 业专丁丌丕丒三丏丗() { }

}
