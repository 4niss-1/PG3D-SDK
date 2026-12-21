namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::DefendTheTower (174), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal class 丘丈丛丐下丕丒丆丐
{
	public class 七丘下丛世丘丝且丈
	{
		[JsonProperty("h")]
		internal float hp; //Field offset: 0x10
		[JsonProperty("a")]
		internal float armor; //Field offset: 0x14
		[JsonProperty("d")]
		internal float departureTimer; //Field offset: 0x18

		public 七丘下丛世丘丝且丈() { }

	}

	public class 不丂不丏丌丑世丑东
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
		internal 丅丂丈丄丆丟专丟万 reward; //Field offset: 0x30
		[JsonProperty("ra")]
		internal bool randomize; //Field offset: 0x38
		[JsonProperty("ab")]
		internal List<丟丘丕丝三丈不专丂> abilities; //Field offset: 0x40

		public 不丂不丏丌丑世丑东() { }

	}

	public class 丏丘丑一三丈丄丙丌
	{
		[JsonProperty("h")]
		internal float hpCoef; //Field offset: 0x10
		[JsonProperty("d")]
		internal float damageCoef; //Field offset: 0x14
		[JsonProperty("a")]
		internal int abilityAmount; //Field offset: 0x18

		public 丏丘丑一三丈丄丙丌() { }

	}

	public class 丐丞丆东且专上丗丟
	{
		[JsonProperty("v", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Single> value; //Field offset: 0x10
		[JsonProperty("r", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Single> radius; //Field offset: 0x18
		[JsonProperty("c", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Single> cooldown; //Field offset: 0x20
		[JsonProperty("d", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Single> duration; //Field offset: 0x28
		[JsonProperty("ch", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Single> chance; //Field offset: 0x30

		public 丐丞丆东且专上丗丟() { }

	}

	public class 丗丅上丑丒丛丕下下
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

		public 丗丅上丑丒丛丕下下() { }

	}

	public class 丗丙三三下下丟丑万
	{
		[JsonProperty("sp")]
		internal List<丙丈丌且丘丟东万丈> spawnPoints; //Field offset: 0x10
		[JsonProperty("b")]
		internal string bossId; //Field offset: 0x18
		[JsonProperty("pd")]
		internal float playerDamageCoef; //Field offset: 0x20

		public 丗丙三三下下丟丑万() { }

	}

	public class 丘丏丅丈丁一万丆与
	{
		[JsonProperty("t")]
		internal string type; //Field offset: 0x10
		[JsonProperty("r")]
		internal bool reselected; //Field offset: 0x18
		[JsonProperty("c")]
		internal int count; //Field offset: 0x1C
		[JsonProperty("g")]
		internal string gadgetName; //Field offset: 0x20

		public 丘丏丅丈丁一万丆与() { }

	}

	public class 丘世上丄丑丈不丛七
	{
		[JsonProperty("c")]
		internal int mobCount; //Field offset: 0x10
		[JsonProperty("ch")]
		internal int mobChance; //Field offset: 0x14
		[JsonProperty("p")]
		internal List<Int32> mobPresetsChance; //Field offset: 0x18
		[JsonProperty("m")]
		internal List<Int32> mobModuleChance; //Field offset: 0x20

		public 丘世上丄丑丈不丛七() { }

	}

	public class 丙丈丌且丘丟东万丈
	{
		[JsonProperty("m")]
		internal Dictionary<String, 丘世上丄丑丈不丛七> mobs; //Field offset: 0x10
		[JsonProperty("i")]
		internal int interval; //Field offset: 0x18
		[JsonProperty("d")]
		internal int spawnDelay; //Field offset: 0x1C
		[JsonProperty("s")]
		internal int squadCount; //Field offset: 0x20

		public 丙丈丌且丘丟东万丈() { }

	}

	public class 业下丏丆丏业丝丆世
	{
		[JsonProperty("n")]
		internal 丅丁丈丈丗与丈丌与 nameEvent; //Field offset: 0x10
		[JsonProperty("s")]
		internal int scores; //Field offset: 0x14
		[JsonProperty("r")]
		internal int row; //Field offset: 0x18
		[JsonProperty("w")]
		internal string weaponType; //Field offset: 0x20

		public 业下丏丆丏业丝丆世() { }

	}

	public enum 丞丒世丈下丆专丐不 : byte
	{
		Normal = 0,
		Strong = 1,
		Elite = 2,
	}

	[JsonProperty("wb")]
	internal List<丘丏丅丈丁一万丆与> waveBonuses; //Field offset: 0x10
	[JsonProperty("m")]
	internal Dictionary<String, 不丂不丏丌丑世丑东> mobsSettings; //Field offset: 0x18
	[JsonProperty("p")]
	internal List<丏丘丑一三丈丄丙丌> mobsPresets; //Field offset: 0x20
	[JsonProperty("a")]
	internal Dictionary<Byte, 丐丞丆东且专上丗丟> abilitySettings; //Field offset: 0x28
	[JsonProperty("tp")]
	internal 七丘下丛世丘丝且丈 trainParams; //Field offset: 0x30
	[JsonProperty("ws")]
	internal List<丗丙三三下下丟丑万> waves; //Field offset: 0x38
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
	internal List<业下丏丆丏业丝丆世> scoreEvents; //Field offset: 0x68
	[JsonProperty("md")]
	internal 丗丅上丑丒丛丕下下 modeData; //Field offset: 0x70
	[JsonProperty("wr")]
	internal List<String> waveRewards; //Field offset: 0x78
	[JsonProperty("jw")]
	internal float waitForPlayersTime; //Field offset: 0x80
	[JsonProperty("mp")]
	internal int minPlayers; //Field offset: 0x84
	[JsonProperty("wsc")]
	internal float waveScaling; //Field offset: 0x88

	public 丘丈丛丐下丕丒丆丐() { }

	internal static List<七丗丛丁丗与三不万> 业丞上东丛与丆丞丛(string 丂丙丞丄丗丌丗丆业) { }

}
