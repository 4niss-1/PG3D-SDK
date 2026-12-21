namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::PumpkinHuntingMobSpawn (191), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
[与丆一丟丌丑丄三丕(ConfigId::Christmas2023MobSpawn (194), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal class 一丟丅丈且丙丗丁丞
{
	public class 不东上三丏三三业丝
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

		public 不东上三丏三三业丝() { }

	}

	public class 专丂东下丑丙上丏丄
	{
		[JsonProperty("n")]
		internal int normal; //Field offset: 0x10
		[JsonProperty("s")]
		internal int strong; //Field offset: 0x14
		[JsonProperty("e")]
		internal int elite; //Field offset: 0x18
		[JsonProperty("b")]
		internal int boss; //Field offset: 0x1C

		public 专丂东下丑丙上丏丄() { }

	}

	public class 丕丈丂丝丘且丞丄三
	{
		[JsonProperty("p")]
		internal string pointId; //Field offset: 0x10
		[JsonProperty("g")]
		internal string groupdId; //Field offset: 0x18
		[JsonProperty("r")]
		internal 丘丁且丕业丗丄七丁 respawnType; //Field offset: 0x20
		[JsonProperty("cn")]
		internal string startCondition; //Field offset: 0x28
		[JsonProperty("sc")]
		internal Nullable<Int32> singleCountMob; //Field offset: 0x30
		[JsonProperty("c")]
		internal int countMob; //Field offset: 0x38
		[JsonProperty("sd")]
		internal int spawnDelay; //Field offset: 0x3C
		[JsonProperty("rd")]
		internal int roundDelay; //Field offset: 0x40
		[JsonProperty("cr")]
		internal Nullable<Int32> countRound; //Field offset: 0x44
		[JsonProperty("ec")]
		internal string endCondition; //Field offset: 0x50

		public 丕丈丂丝丘且丞丄三() { }

	}

	public class 世丄东东东万丆七万
	{
		[JsonProperty("p")]
		internal List<丙丟丛丙世丂一下丁> mobs; //Field offset: 0x10

		public 世丄东东东万丆七万() { }

	}

	public enum 丘丁且丕业丗丄七丁 : int
	{
		Group = 0,
		Single = 1,
		Wave = 2,
	}

	public class 丙丑与与丌丘不丁丐
	{
		[JsonProperty("k")]
		internal int kinetic; //Field offset: 0x10
		[JsonProperty("e")]
		internal int energy; //Field offset: 0x14
		[JsonProperty("m")]
		internal int magic; //Field offset: 0x18

		public 丙丑与与丌丘不丁丐() { }

	}

	public class 丙丟丛丙世丂一下丁
	{
		[JsonProperty("m")]
		internal string mobId; //Field offset: 0x10
		[JsonProperty("w")]
		internal int weight; //Field offset: 0x18
		[JsonProperty("p")]
		internal List<丛丙万丙三不丝丏七> powerTypeWeights; //Field offset: 0x20
		[JsonProperty("d")]
		internal List<丛丙万丙三不丝丏七> damageTypeWeights; //Field offset: 0x28

		public 丙丟丛丙世丂一下丁() { }

	}

	public class 丛丁上丁丒丙丞一丗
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
		internal List<String> abilities; //Field offset: 0x38

		public 丛丁上丁丒丙丞一丗() { }

	}

	public class 丛丅专三丗一一丑丛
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

		public 丛丅专三丗一一丑丛() { }

	}

	public class 丛丙万丙三不丝丏七
	{
		[JsonProperty("t")]
		internal string type; //Field offset: 0x10
		[JsonProperty("w")]
		internal int weight; //Field offset: 0x18

		public 丛丙万丙三不丝丏七() { }

	}

	[JsonProperty("m")]
	internal Dictionary<String, 丛丁上丁丒丙丞一丗> mobsSettings; //Field offset: 0x10
	[JsonProperty("p")]
	internal Dictionary<String, 丛丅专三丗一一丑丛> mobsPresets; //Field offset: 0x18
	[JsonProperty("a")]
	internal Dictionary<String, 不东上三丏三三业丝> abilities; //Field offset: 0x20
	[JsonProperty("g")]
	internal Dictionary<String, 世丄东东东万丆七万> groups; //Field offset: 0x28
	[JsonProperty("r")]
	internal List<丕丈丂丝丘且丞丄三> respawns; //Field offset: 0x30

	public 一丟丅丈且丙丗丁丞() { }

}
