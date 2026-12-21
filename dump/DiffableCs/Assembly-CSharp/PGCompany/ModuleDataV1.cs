namespace PGCompany;

public class ModuleDataV1 : IEquatable<ModuleDataV1>
{
	[JsonProperty("id")]
	internal string Id; //Field offset: 0x10
	[JsonProperty("s")]
	private 丅丂丈丄丆丟专丟万 _indexContainer; //Field offset: 0x18
	[JsonProperty("t")]
	internal ModuleType Type; //Field offset: 0x20
	[JsonProperty("c")]
	internal ModuleCategory Category; //Field offset: 0x24
	[JsonProperty("up")]
	internal 丅丂丈丄丆丟专丟万 Up; //Field offset: 0x28
	[JsonProperty("m")]
	private 丆一一丐丒丙丞丂丕 _modificatorContainer; //Field offset: 0x30
	[JsonConverter(typeof(丝与七七一丐丙丝丈))]
	[JsonProperty("dp")]
	internal 丘东丏不丟七丌一一 DetachPrice; //Field offset: 0x40
	[JsonConverter(typeof(丝与七七一丐丙丝丈))]
	[JsonProperty("dsp")]
	internal 丘东丏不丟七丌一一 DestroyPrice; //Field offset: 0x48
	[JsonConverter(typeof(丝与七七一丐丙丝丈))]
	[JsonProperty("upp")]
	internal 丘东丏不丟七丌一一 UpgradePrice; //Field offset: 0x50
	[JsonProperty("e")]
	internal 丅丂丈丄丆丟专丟万 Weight; //Field offset: 0x58
	[JsonProperty("u")]
	internal 丅丂丈丄丆丟专丟万 CountForUp; //Field offset: 0x60
	internal string modulIdNextUp; //Field offset: 0x68
	internal string modulIdLastUp; //Field offset: 0x70

	internal int Index
	{
		internal get { } //Length: 11
		internal set { } //Length: 30
	}

	internal float Modificator
	{
		internal get { } //Length: 74
		internal set { } //Length: 108
	}

	public ModuleDataV1() { }

	public override bool Equals(ModuleDataV1 丑丙与与万不世丈三) { }

	public virtual bool Equals(object 丅丆丏丄七丂丑世七) { }

	internal int get_Index() { }

	internal float get_Modificator() { }

	internal void set_Index(int 丒丂丐丘丂三丅丐丕) { }

	internal void set_Modificator(float 丒丂丐丘丂三丅丐丕) { }

}
