namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::Christmas2023MobSpawn (194), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
[世丞下丛不且专三丕(ConfigId::PumpkinHuntingMobSpawn (191), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal class 与七丝业丄一丛丙丆
{
	internal class 丈丅丆丅丆丟七专且
	{
		[JsonProperty("n")]
		internal int normal; //Field offset: 0x10
		[JsonProperty("s")]
		internal int strong; //Field offset: 0x14
		[JsonProperty("e")]
		internal int elite; //Field offset: 0x18
		[JsonProperty("b")]
		internal int boss; //Field offset: 0x1C

		public 丈丅丆丅丆丟七专且() { }

	}

	internal class 三且丗丑三丟丌丅丞
	{
		[JsonProperty("p")]
		internal List<丘三丘丑与丕丝专七> mobs; //Field offset: 0x10

		public 三且丗丑三丟丌丅丞() { }

	}

	internal enum 丌丕三世与丐丝丗业
	{
		Group = 0,
		Single = 1,
		Wave = 2,
	}

	internal class 不专东丞七专世东东
	{
		[JsonProperty("h")]
		internal int hp; //Field offset: 0x10
		[JsonProperty("b")]
		internal int baseDamage; //Field offset: 0x14
		[JsonProperty("s")]
		internal int speed; //Field offset: 0x18
		[JsonProperty("o")]
		internal int objectAttackRange; //Field offset: 0x1C
		[JsonProperty("a")]
		internal int aggroRadius; //Field offset: 0x20
		[JsonProperty("d")]
		internal int detectRadius; //Field offset: 0x24
		[JsonProperty("as")]
		internal int attackSpeed; //Field offset: 0x28
		[JsonProperty("ad")]
		internal int attackDistance; //Field offset: 0x2C
		[JsonProperty("rw")]
		internal int reward; //Field offset: 0x30
		[JsonProperty("ab")]
		internal List<string> abilities; //Field offset: 0x38

		public 不专东丞七专世东东() { }

	}

	internal class 丑业与丐丒丕丙丕上
	{
		[JsonProperty("t")]
		internal string type; //Field offset: 0x10
		[JsonProperty("w")]
		internal int weight; //Field offset: 0x18

		public 丑业与丐丒丕丙丕上() { }

	}

	internal class 专丁丞上不丆丂丕丏
	{
		[JsonProperty("h")]
		internal float hpCoeff; //Field offset: 0x10
		[JsonProperty("b")]
		internal float attackCoeff; //Field offset: 0x14
		[JsonProperty("s")]
		internal int amountAbility; //Field offset: 0x18
		[JsonProperty("o")]
		internal float rewardCoeff; //Field offset: 0x1C
		[JsonProperty("sc")]
		internal float scaleCoeff; //Field offset: 0x20

		public 专丁丞上不丆丂丕丏() { }

	}

	internal class 且丛东三世丄丝丞丘
	{
		[JsonProperty("p")]
		internal string pointId; //Field offset: 0x10
		[JsonProperty("g")]
		internal string groupdId; //Field offset: 0x18
		[JsonProperty("r")]
		internal 丌丕三世与丐丝丗业 respawnType; //Field offset: 0x20
		[JsonProperty("cn")]
		internal string startCondition; //Field offset: 0x28
		[JsonProperty("sc")]
		internal Nullable<int> singleCountMob; //Field offset: 0x30
		[JsonProperty("c")]
		internal int countMob; //Field offset: 0x38
		[JsonProperty("sd")]
		internal int spawnDelay; //Field offset: 0x3C
		[JsonProperty("rd")]
		internal int roundDelay; //Field offset: 0x40
		[JsonProperty("cr")]
		internal Nullable<int> countRound; //Field offset: 0x44
		[JsonProperty("ec")]
		internal string endCondition; //Field offset: 0x50

		public 且丛东三世丄丝丞丘() { }

	}

	internal class 丘三丘丑与丕丝专七
	{
		[JsonProperty("m")]
		internal string mobId; //Field offset: 0x10
		[JsonProperty("w")]
		internal int weight; //Field offset: 0x18
		[JsonProperty("p")]
		internal List<丑业与丐丒丕丙丕上> powerTypeWeights; //Field offset: 0x20
		[JsonProperty("d")]
		internal List<丑业与丐丒丕丙丕上> damageTypeWeights; //Field offset: 0x28

		public 丘三丘丑与丕丝专七() { }

	}

	internal class 丝下万世不丗丒不丁
	{
		[JsonProperty("k")]
		internal int kinetic; //Field offset: 0x10
		[JsonProperty("e")]
		internal int energy; //Field offset: 0x14
		[JsonProperty("m")]
		internal int magic; //Field offset: 0x18

		public 丝下万世不丗丒不丁() { }

	}

	internal class 丟丏世丕且丟丟丂丑
	{
		[JsonProperty("v")]
		internal float value; //Field offset: 0x10
		[JsonProperty("r")]
		internal int radius; //Field offset: 0x14
		[JsonProperty("cd")]
		internal int cooldown; //Field offset: 0x18
		[JsonProperty("d")]
		internal int duration; //Field offset: 0x1C
		[JsonProperty("c")]
		internal int chance; //Field offset: 0x20

		public 丟丏世丕且丟丟丂丑() { }

	}

	[JsonProperty("m")]
	internal Dictionary<string, 不专东丞七专世东东> mobsSettings; //Field offset: 0x10
	[JsonProperty("p")]
	internal Dictionary<string, 专丁丞上不丆丂丕丏> mobsPresets; //Field offset: 0x18
	[JsonProperty("a")]
	internal Dictionary<string, 丟丏世丕且丟丟丂丑> abilities; //Field offset: 0x20
	[JsonProperty("g")]
	internal Dictionary<string, 三且丗丑三丟丌丅丞> groups; //Field offset: 0x28
	[JsonProperty("r")]
	internal List<且丛东三世丄丝丞丘> respawns; //Field offset: 0x30

	public 与七丝业丄一丛丙丆() { }

}
