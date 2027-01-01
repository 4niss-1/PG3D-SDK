namespace PGCompany;

public class ModuleDataV1 : IEquatable<ModuleDataV1>
{
	[JsonProperty("id")]
	internal string Id; //Field offset: 0x10
	[JsonProperty("s")]
	private 丝且世丝丐业丏丂丟 _indexContainer; //Field offset: 0x18
	[JsonProperty("t")]
	internal ModuleType Type; //Field offset: 0x20
	[JsonProperty("c")]
	internal ModuleCategory Category; //Field offset: 0x24
	[JsonProperty("up")]
	internal 丝且世丝丐业丏丂丟 Up; //Field offset: 0x28
	[JsonProperty("m")]
	private 丈世三世丞世世东丕 _modificatorContainer; //Field offset: 0x30
	[JsonConverter(typeof(万东丛丛丅下丆三丑))]
	[JsonProperty("dp")]
	internal 丕万丑丗丏丟万东丟 DetachPrice; //Field offset: 0x40
	[JsonConverter(typeof(万东丛丛丅下丆三丑))]
	[JsonProperty("dsp")]
	internal 丕万丑丗丏丟万东丟 DestroyPrice; //Field offset: 0x48
	[JsonConverter(typeof(万东丛丛丅下丆三丑))]
	[JsonProperty("upp")]
	internal 丕万丑丗丏丟万东丟 UpgradePrice; //Field offset: 0x50
	[JsonProperty("e")]
	internal 丝且世丝丐业丏丂丟 Weight; //Field offset: 0x58
	[JsonProperty("u")]
	internal 丝且世丝丐业丏丂丟 CountForUp; //Field offset: 0x60
	internal string modulIdNextUp; //Field offset: 0x68
	internal string modulIdLastUp; //Field offset: 0x70

	internal int Index
	{
		 get { } //Length: 11
		 set { } //Length: 30
	}

	internal float Modificator
	{
		 get { } //Length: 74
		 set { } //Length: 108
	}

	public ModuleDataV1() { }

	public bool Equals(ModuleDataV1 丆丘丒丘与丝丗丗万) { }

	public override bool Equals(object 丛且丈丕丅上下世不) { }

	internal int get_Index() { }

	internal float get_Modificator() { }

	internal void set_Index(int 丁丗世下七丒丑丏丒) { }

	internal void set_Modificator(float 丁丗世下七丒丑丏丒) { }

}
