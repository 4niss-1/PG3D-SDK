namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::HideFromMonster (179), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal class 丈且七三丅丆丗丞专
{
	internal class 丏丒丈上丈丘三世上
	{
		[JsonProperty("al")]
		internal string alive; //Field offset: 0x10
		[JsonProperty("dd")]
		internal string dead; //Field offset: 0x18

		public 丏丒丈上丈丘三世上() { }

	}

	internal class 世丅三不丞与丕世丝
	{
		[JsonProperty("ta")]
		internal float timerBeforeActivation; //Field offset: 0x10
		[JsonProperty("rg")]
		internal float range; //Field offset: 0x14
		[JsonProperty("bm")]
		internal float bonusMonsterSpeed; //Field offset: 0x18
		[JsonProperty("d")]
		internal float duration; //Field offset: 0x1C
		[JsonProperty("cb")]
		internal float cooldownBetweenActions; //Field offset: 0x20

		public 世丅三不丞与丕世丝() { }

	}

	[JsonProperty("m")]
	internal float matchTime; //Field offset: 0x10
	[JsonProperty("f")]
	internal float flaskOpenTimer; //Field offset: 0x14
	[JsonProperty("t")]
	internal int tasksPerPlayer; //Field offset: 0x18
	[JsonProperty("k")]
	internal float killDistance; //Field offset: 0x1C
	[JsonProperty("c")]
	internal float crewMemberSpeed; //Field offset: 0x20
	[JsonProperty("ms")]
	internal float monsterSpeed; //Field offset: 0x24
	[JsonProperty("cv")]
	internal float crewVisiblityRange; //Field offset: 0x28
	[JsonProperty("mv")]
	internal float monsterVisiblityRange; //Field offset: 0x2C
	[JsonProperty("mf")]
	internal int monsterFieldOfView; //Field offset: 0x30
	[JsonProperty("mtr")]
	internal float minTimeForReward; //Field offset: 0x34
	[JsonProperty("gs")]
	internal float ghostSpeed; //Field offset: 0x38
	[JsonProperty("b")]
	internal float boost; //Field offset: 0x3C
	[JsonProperty("bt")]
	internal float boostTime; //Field offset: 0x40
	[JsonProperty("bcd")]
	internal float boostCd; //Field offset: 0x44
	[JsonProperty("mts")]
	internal Dictionary<string, 世丅三不丞与丕世丝> mutations; //Field offset: 0x48
	[JsonProperty("r")]
	internal Dictionary<string, 丏丒丈上丈丘三世上> rewards; //Field offset: 0x50

	public 丈且七三丅丆丗丞专() { }

}
