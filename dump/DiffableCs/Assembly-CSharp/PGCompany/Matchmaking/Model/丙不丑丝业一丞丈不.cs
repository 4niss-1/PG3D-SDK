namespace PGCompany.Matchmaking.Model;

[世丞下丛不且专三丕(ConfigId::MMBots (147), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 丙不丑丝业一丞丈不
{
	internal class 与丞且丗与丆丆丙东
	{
		[JsonProperty("id")]
		internal string id; //Field offset: 0x10
		[JsonProperty("el")]
		internal List<int> equipmentLoadouts; //Field offset: 0x18
		[JsonProperty("t")]
		internal List<int> AI_Tiers; //Field offset: 0x20
		[JsonProperty("d")]
		internal int default_AI; //Field offset: 0x28
		[JsonProperty("mnkr")]
		internal float MinKillrate; //Field offset: 0x2C
		[JsonProperty("mxkr")]
		internal float MaxKillrate; //Field offset: 0x30
		[JsonProperty("ic")]
		internal int InteractionsCount; //Field offset: 0x34
		[JsonProperty("c")]
		internal int Clans; //Field offset: 0x38

		public 与丞且丗与丆丆丙东() { }

	}

	internal class 丙丝丌东丕丏业三东
	{
		[JsonProperty("mnfa")]
		internal float minRandomValueForAim; //Field offset: 0x10
		[JsonProperty("mxfa")]
		internal float maxRandomValueForAim; //Field offset: 0x14
		[JsonProperty("ar")]
		internal int attackRange; //Field offset: 0x18
		[JsonProperty("rsmn")]
		internal int rotationSpeedMinSkirmish; //Field offset: 0x1C
		[JsonProperty("rsmx")]
		internal int rotationSpeedMaxSkirmish; //Field offset: 0x20
		[JsonProperty("d")]
		internal int dodge; //Field offset: 0x24
		[JsonProperty("dm")]
		internal int dodgeWithMelee; //Field offset: 0x28
		[JsonProperty("jd")]
		internal int jumpOnDodje; //Field offset: 0x2C
		[JsonProperty("jdm")]
		internal int jumpOnDodjeWithMelee; //Field offset: 0x30
		[JsonProperty("sd")]
		internal int straightDodje; //Field offset: 0x34
		[JsonProperty("st")]
		internal int switchOnTarget; //Field offset: 0x38
		[JsonProperty("stt")]
		internal int switchOnTargetWhenHaveTarget; //Field offset: 0x3C
		[JsonProperty("tmw")]
		internal int takeMeleeWeapon; //Field offset: 0x40
		[JsonProperty("gfb")]
		internal int goForBonus; //Field offset: 0x44
		[JsonProperty("rws")]
		internal int rotateWhenStand; //Field offset: 0x48
		[JsonProperty("cpt")]
		internal int choosePlayerAsTarget; //Field offset: 0x4C
		[JsonProperty("ds")]
		internal int doDamageOnShoot; //Field offset: 0x50
		[JsonProperty("cwr")]
		internal int changeWeaponOnReload; //Field offset: 0x54
		[JsonProperty("ps")]
		internal int pauseOnShoot; //Field offset: 0x58
		[JsonProperty("tg")]
		internal int throwGrenade; //Field offset: 0x5C

		public 丙丝丌东丕丏业三东() { }

	}

	internal class 业丏东世丒专一丌丝
	{
		[JsonIgnore]
		private int[] 丏丄丐丟丛下丙万丘; //Field offset: 0x10
		[JsonProperty("p")]
		internal int primary; //Field offset: 0x18
		[JsonProperty("b")]
		internal int backup; //Field offset: 0x1C
		[JsonProperty("m")]
		internal int melee; //Field offset: 0x20
		[JsonProperty("sp")]
		internal int special; //Field offset: 0x24
		[JsonProperty("sn")]
		internal int sniper; //Field offset: 0x28
		[JsonProperty("h")]
		internal int heavy; //Field offset: 0x2C
		[JsonProperty("g")]
		internal int gadget; //Field offset: 0x30
		[JsonProperty("a")]
		internal int armor; //Field offset: 0x34

		[JsonIgnore]
		internal int[] 上万丑丝丗丌丐上丅
		{
			 get { } //Length: 175
		}

		public 业丏东世丒专一丌丝() { }

		internal int[] 丒丗丒丞业七七丙业() { }

	}

	[JsonProperty("dl")]
	internal string defaultLoadout; //Field offset: 0x10
	[JsonProperty("bpl")]
	internal List<与丞且丗与丆丆丙东> BotPresetsLoadouts; //Field offset: 0x18
	[JsonProperty("tl")]
	internal Dictionary<int, 丙丝丌东丕丏业三东> AI_TiersLoadouts; //Field offset: 0x20
	[JsonProperty("el")]
	internal Dictionary<int, 业丏东世丒专一丌丝> EquipmentLoadouts; //Field offset: 0x28
	[JsonProperty("cn")]
	internal List<string> ClanNames; //Field offset: 0x30
	[JsonProperty("n")]
	internal List<string> Names; //Field offset: 0x38
	[JsonProperty("a")]
	internal List<string> Avatars; //Field offset: 0x40
	[JsonProperty("sn")]
	internal List<string> SkinNames; //Field offset: 0x48

	public 丙不丑丝业一丞丈不() { }

}
