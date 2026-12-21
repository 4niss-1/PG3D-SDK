namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::Christmas2023 (193), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal class 三丟丛丆与丗丑丟丐
{
	public class 一丘丞丟世东丈丘丐
	{
		[JsonProperty("k")]
		internal int kill; //Field offset: 0x10
		[JsonProperty("b")]
		internal int bonus; //Field offset: 0x14
		[JsonProperty("p")]
		internal int penalty; //Field offset: 0x18

		public 一丘丞丟世东丈丘丐() { }

	}

	public class 七专丆上东丗丗丝丙
	{
		[JsonProperty("t")]
		internal string type; //Field offset: 0x10
		[JsonProperty("s")]
		internal int scores; //Field offset: 0x18
		[JsonProperty("w")]
		internal string weaponType; //Field offset: 0x20

		public 七专丆上东丗丗丝丙() { }

	}

	public class 丆七东丂丝丐丕万丗
	{
		[JsonProperty("an")]
		internal int activation; //Field offset: 0x10
		[JsonProperty("a")]
		internal int active; //Field offset: 0x14
		[JsonProperty("r")]
		internal int reload; //Field offset: 0x18

		public 丆七东丂丝丐丕万丗() { }

	}

	public class 丘丟丁丏万丄且世万
	{
		[JsonProperty("e")]
		internal bool isEnable; //Field offset: 0x10
		[JsonProperty("s")]
		internal DateTime startDate; //Field offset: 0x18
		[JsonProperty("ed")]
		internal DateTime endDate; //Field offset: 0x20
		[JsonProperty("pe")]
		internal DateTime popupEnd; //Field offset: 0x28
		[JsonProperty("pr")]
		internal string participationRewards; //Field offset: 0x30
		[JsonProperty("br")]
		internal string bonusRerollPrice; //Field offset: 0x38
		[JsonProperty("li")]
		internal int leaderboardIntervalSeconds; //Field offset: 0x40

		public 丘丟丁丏万丄且世万() { }

	}

	public class 业专不万丞一一丗万
	{
		[JsonProperty("n")]
		internal string name; //Field offset: 0x10
		[JsonProperty("d")]
		internal int duration; //Field offset: 0x18
		[JsonProperty("l")]
		internal List<一丘丞丟世东丈丘丐> levels; //Field offset: 0x20

		public 业专不万丞一一丗万() { }

	}

	[JsonProperty("m")]
	internal int mapTime; //Field offset: 0x10
	[JsonProperty("a")]
	internal int autoRespawnTimer; //Field offset: 0x14
	[JsonProperty("s")]
	internal int shardLimit; //Field offset: 0x18
	[JsonProperty("l")]
	internal int lootLifeTime; //Field offset: 0x1C
	[JsonProperty("pl")]
	internal int playerLimit; //Field offset: 0x20
	[JsonProperty("ps")]
	internal int playerStartLimit; //Field offset: 0x24
	[JsonProperty("b")]
	internal int blockingEntry; //Field offset: 0x28
	[JsonProperty("md")]
	internal 丘丟丁丏万丄且世万 modeData; //Field offset: 0x30
	[JsonProperty("lb")]
	internal List<七专丆上东丗丗丝丙> leaderboards; //Field offset: 0x38
	[JsonProperty("st")]
	internal List<业专不万丞一一丗万> statuses; //Field offset: 0x40
	[JsonProperty("o")]
	internal 丆七东丂丝丐丕万丗 objectsStateTimesData; //Field offset: 0x48

	public 三丟丛丆与丗丑丟丐() { }

}
