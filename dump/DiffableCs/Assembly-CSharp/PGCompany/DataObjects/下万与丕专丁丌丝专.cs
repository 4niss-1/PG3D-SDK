namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::Christmas2023 (193), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal class 下万与丕专丁丌丝专
{
	internal class 丄丆世丗业丐丑丐丕
	{
		[JsonProperty("n")]
		internal string name; //Field offset: 0x10
		[JsonProperty("d")]
		internal int duration; //Field offset: 0x18
		[JsonProperty("l")]
		internal List<丗丏丌丝下业丆丞丒> levels; //Field offset: 0x20

		public 丄丆世丗业丐丑丐丕() { }

	}

	internal class 丑丂七不丘丒丑下丞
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

		public 丑丂七不丘丒丑下丞() { }

	}

	internal class 丑与丞不丄东七丞丛
	{
		[JsonProperty("t")]
		internal string type; //Field offset: 0x10
		[JsonProperty("s")]
		internal int scores; //Field offset: 0x18
		[JsonProperty("w")]
		internal string weaponType; //Field offset: 0x20

		public 丑与丞不丄东七丞丛() { }

	}

	internal class 丗丏丌丝下业丆丞丒
	{
		[JsonProperty("k")]
		internal int kill; //Field offset: 0x10
		[JsonProperty("b")]
		internal int bonus; //Field offset: 0x14
		[JsonProperty("p")]
		internal int penalty; //Field offset: 0x18

		public 丗丏丌丝下业丆丞丒() { }

	}

	internal class 丟专丐丆七三丏万丙
	{
		[JsonProperty("an")]
		internal int activation; //Field offset: 0x10
		[JsonProperty("a")]
		internal int active; //Field offset: 0x14
		[JsonProperty("r")]
		internal int reload; //Field offset: 0x18

		public 丟专丐丆七三丏万丙() { }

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
	internal 丑丂七不丘丒丑下丞 modeData; //Field offset: 0x30
	[JsonProperty("lb")]
	internal List<丑与丞不丄东七丞丛> leaderboards; //Field offset: 0x38
	[JsonProperty("st")]
	internal List<丄丆世丗业丐丑丐丕> statuses; //Field offset: 0x40
	[JsonProperty("o")]
	internal 丟专丐丆七三丏万丙 objectsStateTimesData; //Field offset: 0x48

	public 下万与丕专丁丌丝专() { }

}
