namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::ClassSystem (135), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal class 上丈万不丈丁世丆丌
{
	internal class 三丕丏东丒丞且丞丟
	{
		[JsonProperty("ch")]
		internal string charID; //Field offset: 0x10
		[JsonProperty("n")]
		internal Dictionary<string, string> names; //Field offset: 0x18
		[JsonProperty("d")]
		internal Dictionary<string, string> descriptions; //Field offset: 0x20

		public 三丕丏东丒丞且丞丟() { }

	}

	internal class 丟业七丄与且丒与世
	{
		[JsonProperty("ch")]
		internal string charID; //Field offset: 0x10
		[JsonProperty("chc")]
		internal string charClass; //Field offset: 0x18
		[JsonProperty("av")]
		internal Nullable<int> avatarID; //Field offset: 0x20
		[JsonProperty("hp")]
		internal int hp; //Field offset: 0x28
		[JsonProperty("a")]
		internal int armor; //Field offset: 0x2C
		[JsonProperty("mw")]
		internal Nullable<int> mainWeaponID; //Field offset: 0x30
		[JsonProperty("mwd")]
		internal double MW_DMGcoef; //Field offset: 0x38
		[JsonProperty("mwh")]
		internal double MW_HeadshotCoef; //Field offset: 0x40
		[JsonProperty("sw")]
		internal Nullable<int> secondWeaponID; //Field offset: 0x48
		[JsonProperty("swd")]
		internal double SW_DMGcoef; //Field offset: 0x50
		[JsonProperty("swh")]
		internal double SW_HeadshotCoef; //Field offset: 0x58
		[JsonProperty("g")]
		internal Nullable<int> gadgetID; //Field offset: 0x60
		[JsonProperty("gc")]
		internal double gadgetCDCoef; //Field offset: 0x68
		[JsonProperty("sc")]
		internal double speedCoef; //Field offset: 0x70
		[JsonProperty("s")]
		internal double scale; //Field offset: 0x78
		[JsonProperty("jic")]
		internal double jumpImpulseCoef; //Field offset: 0x80
		[JsonProperty("h")]
		internal Nullable<int> hatID; //Field offset: 0x88
		[JsonProperty("m")]
		internal Nullable<int> maskID; //Field offset: 0x90
		[JsonProperty("c")]
		internal Nullable<int> capeID; //Field offset: 0x98
		[JsonProperty("b")]
		internal Nullable<int> bootsID; //Field offset: 0xA0
		[JsonProperty("p")]
		internal Nullable<int> petID; //Field offset: 0xA8
		[JsonProperty("g2")]
		internal Nullable<int> gadget2ID; //Field offset: 0xB0
		[JsonProperty("g2c")]
		internal double gadget2CDCoef; //Field offset: 0xB8

		public 丟业七丄与且丒与世() { }

	}

	[JsonProperty("dn")]
	internal string defaultLoadout; //Field offset: 0x10
	[JsonProperty("el")]
	internal Dictionary<string, 丟业七丄与且丒与世> enemiesLoadouts; //Field offset: 0x18
	[JsonProperty("ell")]
	internal Dictionary<string, 三丕丏东丒丞且丞丟> enemiesLocalsLoadouts; //Field offset: 0x20

	public 上丈万不丈丁世丆丌() { }

}
