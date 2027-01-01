namespace PGCompany;

public class ModuleData : IEquatable<ModuleData>
{
	public enum ModuleCategory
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

	public enum ModuleRarity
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

	public enum ModuleType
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

	internal class 世不与专下与丂丐丅
	{
		[JsonProperty("m")]
		internal float Modificator; //Field offset: 0x10
		[JsonConverter(typeof(万东丛丛丅下丆三丑))]
		[JsonProperty("upp")]
		internal 丕万丑丗丏丟万东丟 UpgradePrice; //Field offset: 0x18
		[JsonProperty("u")]
		internal 丝且世丝丐业丏丂丟 CountForUp; //Field offset: 0x20

		public 世不与专下与丂丐丅() { }

	}

	[JsonProperty("id")]
	internal string Id; //Field offset: 0x10
	[JsonProperty("s")]
	private 丝且世丝丐业丏丂丟 _indexContainer; //Field offset: 0x18
	[JsonProperty("t")]
	internal ModuleType Type; //Field offset: 0x20
	[JsonProperty("c")]
	internal ModuleCategory Category; //Field offset: 0x24
	[JsonProperty("p")]
	internal ModulePointData PointData; //Field offset: 0x28
	[JsonProperty("ups")]
	internal Dictionary<int, 世不与专下与丂丐丅> Ups; //Field offset: 0x30
	[JsonProperty("pr")]
	private 丝且世丝丐业丏丂丟 _price; //Field offset: 0x38

	internal int Index
	{
		 get { } //Length: 11
		 set { } //Length: 30
	}

	internal int Price
	{
		 get { } //Length: 11
		 set { } //Length: 30
	}

	public ModuleData() { }

	public bool Equals(ModuleData 丆丘丒丘与丝丗丗万) { }

	public override bool Equals(object 丛且丈丕丅上下世不) { }

	internal int get_Index() { }

	internal int get_Price() { }

	internal void set_Index(int 丁丗世下七丒丑丏丒) { }

	internal void set_Price(int 丁丗世下七丒丑丏丒) { }

}
