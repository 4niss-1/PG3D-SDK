namespace PGCompany;

public class ModuleData : IEquatable<ModuleData>
{
	internal enum ModuleCategory : int
	{
		None = 0,
		Primary = 1,
		Backup = 2,
		Melee = 3,
		Special = 4,
		Sniper = 5,
		Premium = 6,
		Armor = 7,
	}

	internal enum ModuleRarity : int
	{
		None = 0,
		Common = 1,
		Uncommon = 2,
		Rare = 3,
		Epic = 4,
		Legendary = 5,
		Mythic = 6,
		Armor = 7,
	}

	internal enum ModuleType : int
	{
		None = 0,
		Kinetic = 1,
		Energy = 2,
		Magic = 3,
		Accelerator = 4,
		Regenerator = 5,
		Camouflage = 6,
		Bandoleer = 7,
		Stock = 8,
		Magazine = 9,
		Drummagazine = 10,
		Luckybullet = 11,
		Belt = 12,
		Alloy = 13,
		Astraledge = 14,
		Sharpening = 15,
		Battery = 16,
		Gears = 17,
		Voodoo = 18,
		Grip = 19,
		Lenses = 20,
		Muzzlebrake = 21,
		Shrapnel = 22,
		Pouch = 23,
		Jetfuel = 24,
	}

	public class 丙丅丝丈业丌东丏与
	{
		[JsonProperty("m")]
		internal float Modificator; //Field offset: 0x10
		[JsonConverter(typeof(丝与七七一丐丙丝丈))]
		[JsonProperty("upp")]
		internal 丘东丏不丟七丌一一 UpgradePrice; //Field offset: 0x18
		[JsonProperty("u")]
		internal 丅丂丈丄丆丟专丟万 CountForUp; //Field offset: 0x20

		public 丙丅丝丈业丌东丏与() { }

	}

	[JsonProperty("id")]
	internal string Id; //Field offset: 0x10
	[JsonProperty("s")]
	private 丅丂丈丄丆丟专丟万 _indexContainer; //Field offset: 0x18
	[JsonProperty("t")]
	internal ModuleType Type; //Field offset: 0x20
	[JsonProperty("c")]
	internal ModuleCategory Category; //Field offset: 0x24
	[JsonProperty("p")]
	internal ModulePointData PointData; //Field offset: 0x28
	[JsonProperty("ups")]
	internal Dictionary<Int32, 丙丅丝丈业丌东丏与> Ups; //Field offset: 0x30
	[JsonProperty("pr")]
	private 丅丂丈丄丆丟专丟万 _price; //Field offset: 0x38

	internal int Index
	{
		internal get { } //Length: 11
		internal set { } //Length: 30
	}

	internal int Price
	{
		internal get { } //Length: 11
		internal set { } //Length: 30
	}

	public ModuleData() { }

	public override bool Equals(ModuleData 丑丙与与万不世丈三) { }

	public virtual bool Equals(object 丅丆丏丄七丂丑世七) { }

	internal int get_Index() { }

	internal int get_Price() { }

	internal void set_Index(int 丒丂丐丘丂三丅丐丕) { }

	internal void set_Price(int 丒丂丐丘丂三丅丐丕) { }

}
