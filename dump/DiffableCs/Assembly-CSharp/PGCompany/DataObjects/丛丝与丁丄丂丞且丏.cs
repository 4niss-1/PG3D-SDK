namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::BattleRoyal (149), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal class 丛丝与丁丄丂丞且丏
{
	internal class 丅丏三丈下专三丞丅
	{
		[JsonProperty("id")]
		internal int ID; //Field offset: 0x10
		[JsonProperty("lcl")]
		internal 东丒丘不七丆丆一丕[] ChestsContentLoadout; //Field offset: 0x18
		[JsonProperty("rw")]
		internal 与丒业万丗丝三世丑[] RarityWeight; //Field offset: 0x20

		public 丅丏三丈下专三丞丅() { }

	}

	internal class 三丏七丐与丝世七丏
	{
		[JsonProperty("i")]
		internal int zoneIndex; //Field offset: 0x10
		[JsonProperty("t")]
		internal int zoneTime; //Field offset: 0x14

		[Obsolete("this constructor only for serialization, use another", True)]
		internal 三丏七丐与丝世七丏() { }

		internal 三丏七丐与丝世七丏(int 丒丐丑万丝丗七丕丑, int 丐业丁丞不丕且与七) { }

	}

	internal enum 三丞丟丘丙与与专世
	{
		Weapon = 0,
		Medkit = 1,
		ArmorPlate = 2,
		Ammo = 3,
		Gadget = 4,
	}

	internal class 与丒业万丗丝三世丑
	{
		[JsonProperty("p")]
		internal readonly int probability; //Field offset: 0x10
		[JsonProperty("r")]
		internal readonly int rarity; //Field offset: 0x14

		[Obsolete("this constructor only for serialization, use another", True)]
		internal 与丒业万丗丝三世丑() { }

		internal 与丒业万丗丝三世丑(int 丒与丘丈丒下东丂丅, int 专丆万丘业世丌专与) { }

	}

	internal enum 丏丟丂丒丗丌丙丑下
	{
		Default = 0,
		Courier = 1,
		Average = 2,
		Trickster = 3,
	}

	internal enum 丕丁丏丐丞丟万丌业
	{
		Rare = 0,
		Epic = 1,
		Legendary = 2,
		Mythic = 3,
	}

	internal class 丛丕上下与丐丗丌七
	{
		[JsonProperty("id")]
		internal string ID; //Field offset: 0x10
		[JsonProperty("ut")]
		internal int UsingTime; //Field offset: 0x18
		[JsonProperty("h")]
		internal Nullable<int> Heal; //Field offset: 0x1C
		[JsonProperty("a")]
		internal Nullable<int> Armor; //Field offset: 0x24
		[JsonProperty("q")]
		internal int Quantity; //Field offset: 0x2C
		[JsonProperty("mc")]
		internal int MaxCount; //Field offset: 0x30

		public 丛丕上下与丐丗丌七() { }

	}

	internal class 东丒丘不七丆丆一丕
	{
		[JsonProperty("p")]
		internal readonly int probability; //Field offset: 0x10
		[JsonProperty("lc")]
		internal readonly int[] contents; //Field offset: 0x18

		[Obsolete("this constructor only for serialization, use another", True)]
		internal 东丒丘不七丆丆一丕() { }

		internal 东丒丘不七丆丆一丕(int 丒与丘丈丒下东丂丅, int[] 丈丕丟丂七丏下丂丙) { }

	}

	internal class 丝不丗七丟丆丝万不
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
		internal List<三丏七丐与丝世七丏> ZoneBotSpawnTime; //Field offset: 0x30
		[JsonProperty("pq")]
		internal int PlayerEquip; //Field offset: 0x38
		[JsonProperty("misr")]
		internal int MinSpawnRadius; //Field offset: 0x3C
		[JsonProperty("masr")]
		internal int MaxSpawnRadius; //Field offset: 0x40
		[JsonProperty("se")]
		internal int PlayerBotSpawnEquip; //Field offset: 0x44
		[JsonProperty("e")]
		internal List<string> Equip; //Field offset: 0x48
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

		public 丝不丗七丟丆丝万不() { }

	}

	[JsonIgnore]
	internal static readonly Dictionary<string, 丙丛丈专丗且一丞万> 不丄丂一丏丙不丏下; //Field offset: 0x0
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
	internal Dictionary<int, 丅丏三丈下专三丞丅> ChestsContentLoadout; //Field offset: 0x30
	[JsonProperty("wr")]
	internal Dictionary<int, string[]> WeaponsRarity; //Field offset: 0x38
	[JsonProperty("gr")]
	internal Dictionary<int, int[]> GadgetsRarity; //Field offset: 0x40
	[JsonProperty("cbl")]
	internal List<丛丕上下与丐丗丌七> ConsumablesBalanceLoadout; //Field offset: 0x48
	[JsonProperty("b")]
	internal Dictionary<int, 丝不丗七丟丆丝万不> IntBotsLoadout; //Field offset: 0x50

	[JsonIgnore]
	internal Dictionary<丏丟丂丒丗丌丙丑下, 丝不丗七丟丆丝万不> 世丛丂丂丐丞丌丏丄
	{
		 get { } //Length: 423
	}

	private static 丛丝与丁丄丂丞且丏() { }

	public 丛丝与丁丄丂丞且丏() { }

	internal Dictionary<丏丟丂丒丗丌丙丑下, 丝不丗七丟丆丝万不> 丁丈下与丗丅三丂不() { }

	internal 与丒业万丗丝三世丑[] 丐专丒世且东丗丘七(丙丛丈专丗且一丞万 丅丂东业丟丛丝上丏) { }

	internal 与丒业万丗丝三世丑[] 丐专丒世且东丗丘七(int 丅丂东业丟丛丝上丏) { }

	internal string[] 专上七万丑丙三丑丘(丕丁丏丐丞丟万丌业 专丆万丘业世丌专与) { }

	internal string[] 专上七万丑丙三丑丘(int 专丆万丘业世丌专与) { }

	internal 东丒丘不七丆丆一丕[] 丝丁丏上丝丞丟丂丂(丙丛丈专丗且一丞万 丅丂东业丟丛丝上丏) { }

	internal int[] 丞丛丝万东七丒丘丏() { }

}
