namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::Extraction (183), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal class 丙丑丏丄丄下丙上丝
{
	internal class 一丘丄上丑业丌丐丗
	{
		[JsonProperty("n")]
		internal string name; //Field offset: 0x10
		[JsonProperty("c")]
		internal string category; //Field offset: 0x18
		[JsonProperty("p")]
		internal int price; //Field offset: 0x20
		[JsonProperty("a")]
		internal int altPrice; //Field offset: 0x24

		public 一丘丄上丑业丌丐丗() { }

	}

	internal class 丁下不七丘丙丞丙丟
	{
		[JsonProperty("mn")]
		internal int min; //Field offset: 0x10
		[JsonProperty("mx")]
		internal int max; //Field offset: 0x14
		[JsonProperty("r")]
		internal int reward; //Field offset: 0x18

		public 丁下不七丘丙丞丙丟() { }

	}

	internal class 丅丄丌专丁丘不上丐
	{
		[JsonProperty("d")]
		internal int damage; //Field offset: 0x10
		[JsonProperty("h")]
		internal double headshotCoef; //Field offset: 0x18
		[JsonProperty("ac")]
		internal int ammoInClip; //Field offset: 0x20
		[JsonProperty("a")]
		internal int ammo; //Field offset: 0x24
		[JsonProperty("s")]
		internal double shootingSpeed; //Field offset: 0x28
		[JsonProperty("sm")]
		internal double speedModif; //Field offset: 0x30
		[JsonProperty("m")]
		internal int shopMobility; //Field offset: 0x38
		[JsonProperty("r")]
		internal double reloadSpeed; //Field offset: 0x40
		[JsonProperty("sr")]
		internal int shootingRange; //Field offset: 0x48
		[JsonProperty("rs")]
		internal double rocketSpeed; //Field offset: 0x50

		public 丅丄丌专丁丘不上丐() { }

	}

	internal class 与丏上丈与丕丆不丑
	{
		[JsonProperty("d")]
		internal double damageCoef; //Field offset: 0x10
		[JsonProperty("h")]
		internal double hpCoef; //Field offset: 0x18

		public 与丏上丈与丕丆不丑() { }

	}

	internal class 丏业丆丈丐丆丁丄万
	{
		[JsonProperty("n")]
		internal string name; //Field offset: 0x10
		[JsonProperty("h")]
		internal int healthPoints; //Field offset: 0x18
		[JsonProperty("d")]
		internal int damage; //Field offset: 0x1C
		[JsonProperty("s")]
		internal int speed; //Field offset: 0x20
		[JsonProperty("a")]
		internal int aggroRadius; //Field offset: 0x24
		[JsonProperty("r")]
		internal int reward; //Field offset: 0x28
		[JsonProperty("dr")]
		internal int detectRadius; //Field offset: 0x2C
		[JsonProperty("ar")]
		internal int attackSpeed; //Field offset: 0x30
		[JsonProperty("ad")]
		internal double attackDistance; //Field offset: 0x38

		public 丏业丆丈丐丆丁丄万() { }

	}

	[JsonProperty("e")]
	internal int evacuationStart; //Field offset: 0x10
	[JsonProperty("md")]
	internal int matchDuration; //Field offset: 0x14
	[JsonProperty("b")]
	internal int bossSpawn; //Field offset: 0x18
	[JsonProperty("i")]
	internal int invinciblityTime; //Field offset: 0x1C
	[JsonProperty("rb")]
	internal int respawnBan; //Field offset: 0x20
	[JsonProperty("rp")]
	internal List<int> respawnPrice; //Field offset: 0x28
	[JsonProperty("mp")]
	internal int minPointsForReward; //Field offset: 0x30
	[JsonProperty("si")]
	internal 丌万且与万丒丕丄与 shopData; //Field offset: 0x38
	[JsonProperty("m")]
	internal List<丏业丆丈丐丆丁丄万> monsters; //Field offset: 0x40
	[JsonProperty("sd")]
	internal DateTime startDate; //Field offset: 0x48
	[JsonProperty("ed")]
	internal DateTime endDate; //Field offset: 0x50
	[JsonProperty("l")]
	internal string lastRewardDate; //Field offset: 0x58
	[JsonProperty("p")]
	internal string participationReward; //Field offset: 0x60
	[JsonProperty("ie")]
	internal bool isEnabled; //Field offset: 0x68
	[JsonProperty("pr")]
	internal List<丁下不七丘丙丞丙丟> pointsRewards; //Field offset: 0x70
	[JsonProperty("ws")]
	internal Dictionary<int, 丅丄丌专丁丘不上丐> extractionWeaponSettings; //Field offset: 0x78
	[JsonProperty("h")]
	internal int playerHealth; //Field offset: 0x80
	[JsonProperty("ps")]
	internal Dictionary<int, 与丏上丈与丕丆不丑> multiplicatorPointSettings; //Field offset: 0x88
	[JsonProperty("tr")]
	internal int timeToRegen; //Field offset: 0x90
	[JsonProperty("hrp")]
	internal double healthRegenPercent; //Field offset: 0x98
	[JsonProperty("hrt")]
	internal double healthRegenTime; //Field offset: 0xA0
	[JsonProperty("me")]
	internal int minPointsForEvacuation; //Field offset: 0xA8
	[JsonProperty("te")]
	internal int timeToEvacuation; //Field offset: 0xAC

	public 丙丑丏丄丄下丙上丝() { }

}
