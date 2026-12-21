namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::BattleRoyal (149), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal class 丘业丅丄且丂丝丅丝
{
	public class 丁与东丞丞上丄不三
	{
		[JsonProperty("p")]
		internal readonly int probability; //Field offset: 0x10
		[JsonProperty("r")]
		internal readonly int rarity; //Field offset: 0x14

		[Obsolete("this constructor only for serialization, use another", True)]
		internal 丁与东丞丞上丄不三() { }

		internal 丁与东丞丞上丄不三(int 丗丕东七丟丘丒丗上, int 丕丆丐专丅一专上专) { }

	}

	public class 三东三丕丅丕丛且丌
	{
		[JsonProperty("be")]
		internal bool BotIsEnable; //Field offset: 0x10
		[JsonProperty("mnn")]
		internal int MinBotsNumber; //Field offset: 0x14
		[JsonProperty("mxn")]
		internal int MaxBotsNumber; //Field offset: 0x18
		[JsonProperty("wd")]
		internal float WeaponDamage; //Field offset: 0x1C
		[JsonProperty("s")]
		internal float Speed; //Field offset: 0x20
		[JsonProperty("h")]
		internal int Health; //Field offset: 0x24
		[JsonProperty("a")]
		internal int Armor; //Field offset: 0x28
		[JsonProperty("zst")]
		internal List<东且丘丘丒世万七丄> ZoneBotSpawnTime; //Field offset: 0x30
		[JsonProperty("pq")]
		internal int PlayerEquip; //Field offset: 0x38
		[JsonProperty("misr")]
		internal int MinSpawnRadius; //Field offset: 0x3C
		[JsonProperty("masr")]
		internal int MaxSpawnRadius; //Field offset: 0x40
		[JsonProperty("se")]
		internal int PlayerBotSpawnEquip; //Field offset: 0x44
		[JsonProperty("e")]
		internal List<String> Equip; //Field offset: 0x48
		[JsonProperty("gu")]
		internal int GadgetBotUsage; //Field offset: 0x50
		[JsonProperty("fs")]
		internal int FakeShot; //Field offset: 0x54
		[JsonProperty("pc")]
		internal int PlayerBotChaising; //Field offset: 0x58
		[JsonProperty("st")]
		internal int ChanceToChoosePlayer; //Field offset: 0x5C
		[JsonProperty("dim")]
		internal int DodgeInMelee; //Field offset: 0x60
		[JsonProperty("dir")]
		internal int DodgeInRange; //Field offset: 0x64
		[JsonProperty("jim")]
		internal int JumpInMelee; //Field offset: 0x68
		[JsonProperty("jod")]
		internal int JumpInRange; //Field offset: 0x6C
		[JsonProperty("mnfa")]
		internal int MinRandomValueForAim; //Field offset: 0x70
		[JsonProperty("mxfa")]
		internal int MaxRandomValueForAim; //Field offset: 0x74
		[JsonProperty("pbs")]
		internal int PauseBetweenShots; //Field offset: 0x78
		[JsonProperty("ctw")]
		internal int SwitchTarget; //Field offset: 0x7C
		[JsonProperty("cta")]
		internal int SwitchTargetWhenBeenAttacked; //Field offset: 0x80
		[JsonProperty("cwo")]
		internal int ChangeWeaponWhenOutOfAmmo; //Field offset: 0x84
		[JsonProperty("cwc")]
		internal int ChangeWeaponToMeleeInCloseRange; //Field offset: 0x88
		[JsonProperty("tr")]
		internal int MinTurnRate; //Field offset: 0x8C
		[JsonProperty("mxtr")]
		internal int MaxTurnRate; //Field offset: 0x90
		[JsonProperty("rws")]
		internal int RotateWhenStand; //Field offset: 0x94
		[JsonProperty("ard")]
		internal int AggroRadius; //Field offset: 0x98
		[JsonProperty("ct")]
		internal int ChaisingTime; //Field offset: 0x9C

		public 三东三丕丅丕丛且丌() { }

	}

	public class 三东丙丏丁丂丘专不
	{
		[JsonProperty("id")]
		internal string ID; //Field offset: 0x10
		[JsonProperty("ut")]
		internal int UsingTime; //Field offset: 0x18
		[JsonProperty("h")]
		internal Nullable<Int32> Heal; //Field offset: 0x1C
		[JsonProperty("a")]
		internal Nullable<Int32> Armor; //Field offset: 0x24
		[JsonProperty("q")]
		internal int Quantity; //Field offset: 0x2C
		[JsonProperty("mc")]
		internal int MaxCount; //Field offset: 0x30

		public 三东丙丏丁丂丘专不() { }

	}

	public class 下丂丞丒丏丁丏丝不
	{
		[JsonProperty("id")]
		internal int ID; //Field offset: 0x10
		[JsonProperty("lcl")]
		internal 且下丏且与丛丅丈丁[] ChestsContentLoadout; //Field offset: 0x18
		[JsonProperty("rw")]
		internal 丁与东丞丞上丄不三[] RarityWeight; //Field offset: 0x20

		public 下丂丞丒丏丁丏丝不() { }

	}

	public enum 丐丁七丂丙万丁万丒 : byte
	{
		Weapon = 0,
		Medkit = 1,
		ArmorPlate = 2,
		Ammo = 3,
		Gadget = 4,
	}

	public enum 丑丟丞上丕丗丁丄丑 : int
	{
		Default = 0,
		Courier = 1,
		Average = 2,
		Trickster = 3,
	}

	public class 且下丏且与丛丅丈丁
	{
		[JsonProperty("p")]
		internal readonly int probability; //Field offset: 0x10
		[JsonProperty("lc")]
		internal readonly Int32[] contents; //Field offset: 0x18

		[Obsolete("this constructor only for serialization, use another", True)]
		internal 且下丏且与丛丅丈丁() { }

		internal 且下丏且与丛丅丈丁(int 丗丕东七丟丘丒丗上, Int32[] 不七丂丅丅丄一丅丒) { }

	}

	public enum 丙下三丂三万丅丄丛 : byte
	{
		Rare = 0,
		Epic = 1,
		Legendary = 2,
		Mythic = 3,
	}

	public class 东且丘丘丒世万七丄
	{
		[JsonProperty("i")]
		internal int zoneIndex; //Field offset: 0x10
		[JsonProperty("t")]
		internal int zoneTime; //Field offset: 0x14

		[Obsolete("this constructor only for serialization, use another", True)]
		internal 东且丘丘丒世万七丄() { }

		internal 东且丘丘丒世万七丄(int 丄三东丂丘丅丅丄一, int 丄且丙丐上丞丅且丅) { }

	}

	[JsonIgnore]
	internal static readonly Dictionary<String, 丆丛东丅东丆丂丙丂> 与丁东丕丕不丝丙一; //Field offset: 0x0
	[JsonProperty("dcl")]
	internal int defaultChestLoadout; //Field offset: 0x10
	[JsonProperty("dwr")]
	internal int defaultWeaponRarity; //Field offset: 0x14
	[JsonProperty("dgr")]
	internal int defaultGadgetRarity; //Field offset: 0x18
	[JsonProperty("dnn")]
	internal string defaultConsumableId; //Field offset: 0x20
	[JsonProperty("dbl")]
	internal int defaultBotClass; //Field offset: 0x28
	[JsonProperty("ccl")]
	internal Dictionary<Int32, 下丂丞丒丏丁丏丝不> ChestsContentLoadout; //Field offset: 0x30
	[JsonProperty("wr")]
	internal Dictionary<Int32, String[]> WeaponsRarity; //Field offset: 0x38
	[JsonProperty("gr")]
	internal Dictionary<Int32, Int32[]> GadgetsRarity; //Field offset: 0x40
	[JsonProperty("cbl")]
	internal List<三东丙丏丁丂丘专不> ConsumablesBalanceLoadout; //Field offset: 0x48
	[JsonProperty("b")]
	internal Dictionary<Int32, 三东三丕丅丕丛且丌> IntBotsLoadout; //Field offset: 0x50

	[JsonIgnore]
	internal Dictionary<丑丟丞上丕丗丁丄丑, 三东三丕丅丕丛且丌> 丝丂丕上且丘不世丙
	{
		internal get { } //Length: 423
	}

	private static 丘业丅丄且丂丝丅丝() { }

	public 丘业丅丄且丂丝丅丝() { }

	internal 丁与东丞丞上丄不三[] 丄三不丞一不东丅丄(丆丛东丅东丆丂丙丂 丛丂丕丅不丘专丂三) { }

	internal 丁与东丞丞上丄不三[] 丄三不丞一不东丅丄(int 丛丂丕丅不丘专丂三) { }

	internal Dictionary<丑丟丞上丕丗丁丄丑, 三东三丕丅丕丛且丌> 三丙世丝丄丕丌七与() { }

	internal Int32[] 不丅丞丞丅丑丙丝丙() { }

	internal 且下丏且与丛丅丈丁[] 不丐丗上丘丕世世上(丆丛东丅东丆丂丙丂 丛丂丕丅不丘专丂三) { }

	internal String[] 丝不丘丞丐与丈丙丛(丙下三丂三万丅丄丛 丕丆丐专丅一专上专) { }

	internal String[] 丝不丘丞丐与丈丙丛(int 丕丆丐专丅一专上专) { }

}
