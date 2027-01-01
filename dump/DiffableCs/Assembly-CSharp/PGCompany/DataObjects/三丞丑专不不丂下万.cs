namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::DefendTheTower (174), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal class 三丞丑专不不丂下万
{
	internal class 丄业丙丈业三丄丕与
	{
		[JsonProperty("e")]
		internal bool isEnable; //Field offset: 0x10
		[JsonProperty("s")]
		internal DateTime startDate; //Field offset: 0x18
		[JsonProperty("ed")]
		internal DateTime endDate; //Field offset: 0x20
		[JsonProperty("pe")]
		internal DateTime popupEnd; //Field offset: 0x28
		[JsonProperty("lr")]
		internal DateTime lastTimeRewardDate; //Field offset: 0x30
		[JsonProperty("pr")]
		internal string participationRewards; //Field offset: 0x38
		[JsonProperty("br")]
		internal string bonusRerollPrice; //Field offset: 0x40
		[JsonProperty("sm")]
		internal int matchScoreLimit; //Field offset: 0x48
		[JsonProperty("li")]
		internal int leaderboardInterval; //Field offset: 0x4C

		public 丄业丙丈业三丄丕与() { }

	}

	internal class 丅丈丟专丒丕万世万
	{
		[JsonProperty("t")]
		internal string type; //Field offset: 0x10
		[JsonProperty("r")]
		internal bool reselected; //Field offset: 0x18
		[JsonProperty("c")]
		internal int count; //Field offset: 0x1C
		[JsonProperty("g")]
		internal string gadgetName; //Field offset: 0x20

		public 丅丈丟专丒丕万世万() { }

	}

	internal class 丅丛世万丁且七丐丂
	{
		[JsonProperty("m")]
		internal Dictionary<string, 业下丘且丗丙丆丄丒> mobs; //Field offset: 0x10
		[JsonProperty("i")]
		internal int interval; //Field offset: 0x18
		[JsonProperty("d")]
		internal int spawnDelay; //Field offset: 0x1C
		[JsonProperty("s")]
		internal int squadCount; //Field offset: 0x20

		public 丅丛世万丁且七丐丂() { }

	}

	internal class 丆丈丆丙丗丞丂丑丐
	{
		[JsonProperty("v", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<float> value; //Field offset: 0x10
		[JsonProperty("r", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<float> radius; //Field offset: 0x18
		[JsonProperty("c", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<float> cooldown; //Field offset: 0x20
		[JsonProperty("d", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<float> duration; //Field offset: 0x28
		[JsonProperty("ch", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<float> chance; //Field offset: 0x30

		public 丆丈丆丙丗丞丂丑丐() { }

	}

	internal enum 上丕丑丞丒上丛丂丂
	{
		Normal = 0,
		Strong = 1,
		Elite = 2,
	}

	internal class 丐上丛丘三不下业丑
	{
		[JsonProperty("h")]
		internal float hpCoef; //Field offset: 0x10
		[JsonProperty("d")]
		internal float damageCoef; //Field offset: 0x14
		[JsonProperty("a")]
		internal int abilityAmount; //Field offset: 0x18

		public 丐上丛丘三不下业丑() { }

	}

	internal class 专上丞丕丞丒丙丞丆
	{
		[JsonProperty("n")]
		internal 丂丞不丕丝万万三下 nameEvent; //Field offset: 0x10
		[JsonProperty("s")]
		internal int scores; //Field offset: 0x14
		[JsonProperty("r")]
		internal int row; //Field offset: 0x18
		[JsonProperty("w")]
		internal string weaponType; //Field offset: 0x20

		public 专上丞丕丞丒丙丞丆() { }

	}

	internal class 专丞万丌不丛丑业丙
	{
		[JsonProperty("h")]
		internal float hp; //Field offset: 0x10
		[JsonProperty("d")]
		internal float baseDamage; //Field offset: 0x14
		[JsonProperty("s")]
		internal float speed; //Field offset: 0x18
		[JsonProperty("ar")]
		internal float objectAttackRange; //Field offset: 0x1C
		[JsonProperty("agr")]
		internal float aggroRadius; //Field offset: 0x20
		[JsonProperty("dr")]
		internal float detectRadius; //Field offset: 0x24
		[JsonProperty("ats")]
		internal float attackSpeed; //Field offset: 0x28
		[JsonProperty("atd")]
		internal float attackDistance; //Field offset: 0x2C
		[JsonProperty("re")]
		internal 丝且世丝丐业丏丂丟 reward; //Field offset: 0x30
		[JsonProperty("ra")]
		internal bool randomize; //Field offset: 0x38
		[JsonProperty("ab")]
		internal List<丒一丞丒丛丘丐丐上> abilities; //Field offset: 0x40

		public 专丞万丌不丛丑业丙() { }

	}

	internal class 世丝三丝业丟与且丆
	{
		[JsonProperty("h")]
		internal float hp; //Field offset: 0x10
		[JsonProperty("a")]
		internal float armor; //Field offset: 0x14
		[JsonProperty("d")]
		internal float departureTimer; //Field offset: 0x18

		public 世丝三丝业丟与且丆() { }

	}

	internal class 业下丘且丗丙丆丄丒
	{
		[JsonProperty("c")]
		internal int mobCount; //Field offset: 0x10
		[JsonProperty("ch")]
		internal int mobChance; //Field offset: 0x14
		[JsonProperty("p")]
		internal List<int> mobPresetsChance; //Field offset: 0x18
		[JsonProperty("m")]
		internal List<int> mobModuleChance; //Field offset: 0x20

		public 业下丘且丗丙丆丄丒() { }

	}

	internal class 丝下丗丒丁丘丈丂丐
	{
		[JsonProperty("sp")]
		internal List<丅丛世万丁且七丐丂> spawnPoints; //Field offset: 0x10
		[JsonProperty("b")]
		internal string bossId; //Field offset: 0x18
		[JsonProperty("pd")]
		internal float playerDamageCoef; //Field offset: 0x20

		public 丝下丗丒丁丘丈丂丐() { }

	}

	[JsonProperty("wb")]
	internal List<丅丈丟专丒丕万世万> waveBonuses; //Field offset: 0x10
	[JsonProperty("m")]
	internal Dictionary<string, 专丞万丌不丛丑业丙> mobsSettings; //Field offset: 0x18
	[JsonProperty("p")]
	internal List<丐上丛丘三不下业丑> mobsPresets; //Field offset: 0x20
	[JsonProperty("a")]
	internal Dictionary<byte, 丆丈丆丙丗丞丂丑丐> abilitySettings; //Field offset: 0x28
	[JsonProperty("tp")]
	internal 世丝三丝业丟与且丆 trainParams; //Field offset: 0x30
	[JsonProperty("ws")]
	internal List<丝下丗丒丁丘丈丂丐> waves; //Field offset: 0x38
	[JsonProperty("rp")]
	internal float respawnTimer; //Field offset: 0x40
	[JsonProperty("arp")]
	internal float autoRespawnTimer; //Field offset: 0x44
	[JsonProperty("la")]
	internal int livesAmount; //Field offset: 0x48
	[JsonProperty("lr")]
	internal int livesRestoration; //Field offset: 0x4C
	[JsonProperty("kt")]
	internal float knockoutTime; //Field offset: 0x50
	[JsonProperty("rv")]
	internal float revivingTime; //Field offset: 0x54
	[JsonProperty("f")]
	internal int firstWaveDelay; //Field offset: 0x58
	[JsonProperty("w")]
	internal int waveDelay; //Field offset: 0x5C
	[JsonProperty("msk")]
	internal int mobSelfKillTimer; //Field offset: 0x60
	[JsonProperty("tr")]
	internal int timerToResetRow; //Field offset: 0x64
	[JsonProperty("se")]
	internal List<专上丞丕丞丒丙丞丆> scoreEvents; //Field offset: 0x68
	[JsonProperty("md")]
	internal 丄业丙丈业三丄丕与 modeData; //Field offset: 0x70
	[JsonProperty("wr")]
	internal List<string> waveRewards; //Field offset: 0x78
	[JsonProperty("jw")]
	internal float waitForPlayersTime; //Field offset: 0x80
	[JsonProperty("mp")]
	internal int minPlayers; //Field offset: 0x84
	[JsonProperty("wsc")]
	internal float waveScaling; //Field offset: 0x88

	public 三丞丑专不不丂下万() { }

	internal static List<丅万丟丂丆丙且一丂> 与丌专丟万七丕世业(string 且七丕丏丒丅丝七丑) { }

}
