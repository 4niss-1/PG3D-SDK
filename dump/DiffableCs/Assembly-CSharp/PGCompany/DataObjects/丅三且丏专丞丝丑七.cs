namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::ArmRace (120), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal class 丅三且丏专丞丝丑七
{
	public class 七业七上丟丁世丞丅
	{
		[JsonProperty("p")]
		internal int points; //Field offset: 0x10
		[JsonProperty("r")]
		internal 七丗丛丁丗与三不万 reward; //Field offset: 0x18

		public 七业七上丟丁世丞丅() { }

	}

	public class 三万上丟上世丙与丁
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
		internal List<丑丕丗丌丑上丏丘七> weapons; //Field offset: 0x28

		public 三万上丟上世丙与丁() { }

	}

	public class 丑丕丗丌丑上丏丘七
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

		public 丑丕丗丌丑上丏丘七(string 丅业丅上丂不丕丕丟, Nullable<ItemRarity> 丕丆丐专丅一专上专, bool 丆丏丅丗丟丞丈丏丆, int 且丈丕丙七且丒丙东) { }

		public 丑丕丗丌丑上丏丘七() { }

	}

	public class 业一丈丈丂丕万丂丑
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

		public 业一丈丈丂丕万丂丑() { }

	}

	[JsonProperty("l")]
	internal List<三万上丟上世丙与丁> loadouts; //Field offset: 0x10
	[JsonProperty("md")]
	internal 业一丈丈丂丕万丂丑 modeData; //Field offset: 0x18
	[JsonProperty("rd")]
	internal List<七业七上丟丁世丞丅> road; //Field offset: 0x20

	public 丅三且丏专丞丝丑七() { }

}
