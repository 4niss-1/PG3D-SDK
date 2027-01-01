namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::ArmRace (120), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal class 丄丂丄三一专丌丌丛
{
	internal class 上丛丞丌与丌丝丑上
	{
		[JsonProperty("p")]
		internal int points; //Field offset: 0x10
		[JsonProperty("r")]
		internal 丅万丟丂丆丙且一丂 reward; //Field offset: 0x18

		public 上丛丞丌与丌丝丑上() { }

	}

	internal class 丐丏丏上丐下丆业世
	{
		[JsonProperty("s")]
		internal DateTime startDate; //Field offset: 0x10
		[JsonProperty("ed")]
		internal DateTime endDate; //Field offset: 0x18
		[JsonProperty("lr")]
		internal DateTime lastTimeRewardDate; //Field offset: 0x20
		[JsonProperty("li")]
		internal int leaderboardIntervalSeconds; //Field offset: 0x28
		[JsonProperty("sn")]
		internal int season; //Field offset: 0x2C

		public 丐丏丏上丐下丆业世() { }

	}

	internal class 丕丆丛世上丝七丏丈
	{
		[JsonProperty("n")]
		internal string presetName; //Field offset: 0x10
		[JsonProperty("ro")]
		internal int roundTime; //Field offset: 0x18
		[JsonProperty("l")]
		internal int loadingTime; //Field offset: 0x1C
		[JsonProperty("re")]
		internal int respawnTime; //Field offset: 0x20
		[JsonProperty("w")]
		internal List<丞与丄三下东丟丑三> weapons; //Field offset: 0x28

		public 丕丆丛世上丝七丏丈() { }

	}

	internal class 丞与丄三下东丟丑三
	{
		[JsonProperty("w")]
		internal string weaponId; //Field offset: 0x10
		[JsonProperty("r")]
		public Nullable<ItemRarity> rare; //Field offset: 0x18
		[JsonProperty("g")]
		internal bool eventGun; //Field offset: 0x20
		[JsonProperty("k")]
		internal int killsToUpgrade; //Field offset: 0x24
		[JsonProperty("sp")]
		internal int StepPoints; //Field offset: 0x28

		public 丞与丄三下东丟丑三(string 丟丗与丁不丕世丞丑, Nullable<ItemRarity> 专丆万丘业世丌专与, bool 丏丘丟丅不万丅丝三, int 丟丑丂丑世丛丆与上) { }

		public 丞与丄三下东丟丑三() { }

	}

	[JsonProperty("l")]
	internal List<丕丆丛世上丝七丏丈> loadouts; //Field offset: 0x10
	[JsonProperty("md")]
	internal 丐丏丏上丐下丆业世 modeData; //Field offset: 0x18
	[JsonProperty("rd")]
	internal List<上丛丞丌与丌丝丑上> road; //Field offset: 0x20

	public 丄丂丄三一专丌丌丛() { }

}
