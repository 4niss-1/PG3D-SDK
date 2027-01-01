namespace PGCompany;

[世丞下丛不且专三丕(ConfigId::ClanWarV2Even (165), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
[世丞下丛不且专三丕(ConfigId::ClanWarV2Odd (166), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 丄丂丕丆且下下七下 : 丆一丁丐下世丏丆丆
{
	internal class 丄丛丝丈丏丒丝丟丕
	{
		[JsonProperty("i")]
		internal IntInterval Interval; //Field offset: 0x10
		[JsonProperty("t")]
		internal List<丅万丟丂丆丙且一丂> Tribute; //Field offset: 0x18

		public 丄丛丝丈丏丒丝丟丕() { }

	}

	internal class 丅丁丑不丟与丕丝一
	{
		[JsonConverter(typeof(东丐丑丅丙七丑丁丐))]
		[JsonProperty("d")]
		internal 丒丘丁丆东三丑丝丌 Division; //Field offset: 0x10
		[JsonProperty("sp")]
		internal 丝且世丝丐业丏丂丟 StartPoints; //Field offset: 0x14
		[JsonProperty("psl")]
		internal 丝且世丝丐业丏丂丟 PointsStealLimit; //Field offset: 0x1C
		[JsonProperty("f")]
		internal 丝且世丝丐业丏丂丟 Fuel; //Field offset: 0x24
		[JsonProperty("psp")]
		internal List<丝且世丝丐业丏丂丟> PointsStealByPlace; //Field offset: 0x30
		[JsonProperty("srp")]
		internal List<丝且世丝丐业丏丂丟> SilverRewardByPlace; //Field offset: 0x38

		public 丅丁丑不丟与丕丝一() { }

	}

	internal class 丅上丙丂世丌丈丝七
	{
		[JsonProperty("i")]
		internal 丝且世丝丐业丏丂丟 Id; //Field offset: 0x10
		[JsonConverter(typeof(东丐丑丅丙七丑丁丐))]
		[JsonProperty("t")]
		internal 丈丒丏丘东一丑丒与 Type; //Field offset: 0x18
		[JsonConverter(typeof(丞丌丞丛一丄丟丕不))]
		[JsonProperty("sd")]
		internal 丝且世丝丐业丏丂丟 StartDay; //Field offset: 0x1C
		[JsonProperty("st")]
		internal string StartTime; //Field offset: 0x28
		[JsonConverter(typeof(丞丌丞丛一丄丟丕不))]
		[JsonProperty("ed")]
		internal 丝且世丝丐业丏丂丟 EndDay; //Field offset: 0x30
		[JsonProperty("et")]
		internal string EndTime; //Field offset: 0x38

		public 丅上丙丂世丌丈丝七() { }

	}

	internal class 丒专丙下丝且丈七不
	{
		[JsonConverter(typeof(东丐丑丅丙七丑丁丐))]
		[JsonProperty("d")]
		internal 丒丘丁丆东三丑丝丌 Division; //Field offset: 0x10
		[JsonConverter(typeof(东丐丑丅丙七丑丁丐))]
		[JsonProperty("t")]
		internal 与丕丌下下下下丐且 Type; //Field offset: 0x14
		[JsonConverter(typeof(东丐丑丅丙七丑丁丐))]
		[JsonProperty("c")]
		internal 世丙上万世三丒万丝 Complexity; //Field offset: 0x18
		[JsonProperty("tc")]
		internal 丝且世丝丐业丏丂丟 TaskCount; //Field offset: 0x1C
		[JsonProperty("r", ItemConverterType = typeof(丘丞万且丆丌丘且丟))]
		internal List<丅万丟丂丆丙且一丂> Rewards; //Field offset: 0x28

		public 丒专丙下丝且丈七不() { }

	}

	internal class 专三且世丙且丐与丘
	{
		[JsonProperty("i")]
		internal 丝且世丝丐业丏丂丟 Index; //Field offset: 0x10
		[JsonConverter(typeof(东丐丑丅丙七丑丁丐))]
		[JsonProperty("t")]
		internal 与丕丌下下下下丐且 Type; //Field offset: 0x18
		[JsonConverter(typeof(东丐丑丅丙七丑丁丐))]
		[JsonProperty("c")]
		internal 世丙上万世三丒万丝 Complexity; //Field offset: 0x1C
		[JsonProperty("ti")]
		internal 丝且世丝丐业丏丂丟 TaskId; //Field offset: 0x20
		[JsonProperty("p")]
		internal 丝且世丝丐业丏丂丟 Points; //Field offset: 0x28

		public 专三且世丙且丐与丘() { }

	}

	internal class 丘且且丌丕丟丂世丒
	{
		[JsonProperty("i")]
		internal 丝且世丝丐业丏丂丟 Id; //Field offset: 0x10
		[JsonProperty("tx")]
		internal string Texture; //Field offset: 0x18
		[JsonProperty("d")]
		internal string Description; //Field offset: 0x20
		[JsonProperty("as")]
		internal GameTaskActionSettings ActionSettings; //Field offset: 0x28
		[JsonProperty("sp")]
		internal bool ShowProgress; //Field offset: 0x30
		[JsonProperty("ra")]
		internal bool IsRandomAvailable; //Field offset: 0x31
		[JsonProperty("sa")]
		internal bool IsSquadAvailable; //Field offset: 0x32

		public 丘且且丌丕丟丂世丒() { }

	}

	internal class 丞三不丁不丛万丂且
	{
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x10
		[JsonProperty("sd")]
		internal DateTime StartDate; //Field offset: 0x18
		[JsonProperty("ed")]
		internal DateTime EndDate; //Field offset: 0x20
		[JsonConverter(typeof(丝不上上丌七下七世))]
		[JsonProperty("trc")]
		internal 丝且世丝丐业丏丂丟 TimeToRegClose; //Field offset: 0x28
		[JsonProperty("mprw")]
		internal 丝且世丝丐业丏丂丟 MinPointsForReward; //Field offset: 0x30
		[JsonConverter(typeof(丝不上上丌七下七世))]
		[JsonProperty("tr")]
		internal 丝且世丝丐业丏丂丟 TimeRepeat; //Field offset: 0x38
		[JsonProperty("mprg")]
		internal 丝且世丝丐业丏丂丟 MinPlayersForRegistration; //Field offset: 0x40
		[JsonConverter(typeof(丝不上上丌七下七世))]
		[JsonProperty("tt")]
		internal 丝且世丝丐业丏丂丟 TributeTime; //Field offset: 0x48
		[JsonConverter(typeof(丝不上上丌七下七世))]
		[JsonProperty("trt")]
		internal 丝且世丝丐业丏丂丟 TributeRewardTime; //Field offset: 0x50
		[JsonConverter(typeof(丝不上上丌七下七世))]
		[JsonProperty("drg")]
		internal 丝且世丝丐业丏丂丟 DelayRefreshGoblin; //Field offset: 0x58
		[JsonConverter(typeof(丝不上上丌七下七世))]
		[JsonProperty("rtrg")]
		internal 丝且世丝丐业丏丂丟 RepeatTimeRefreshGoblin; //Field offset: 0x60
		[JsonProperty("tw")]
		internal bool TechWorks; //Field offset: 0x68
		[JsonConverter(typeof(丝不上上丌七下七世))]
		[JsonProperty("wrt")]
		internal int WarRepeatTime; //Field offset: 0x6C

		public 丞三不丁不丛万丂且() { }

	}

	[JsonProperty("cs")]
	internal 丞三不丁不丛万丂且 CommonSettings; //Field offset: 0x10
	[JsonProperty("bt")]
	internal List<丘且且丌丕丟丂世丒> BaseTaskSettings; //Field offset: 0x18
	[JsonProperty("pt")]
	internal List<专三且世丙且丐与丘> PersonalTaskSettings; //Field offset: 0x20
	[JsonProperty("ct")]
	internal List<专三且世丙且丐与丘> ClanTaskSettings; //Field offset: 0x28
	[JsonProperty("es")]
	internal List<丅上丙丂世丌丈丝七> EventSettings; //Field offset: 0x30
	[JsonProperty("frs")]
	internal List<丅丁丑不丟与丕丝一> EventFortRaidSettings; //Field offset: 0x38
	[JsonProperty("tas")]
	internal List<丒专丙下丝且丈七不> TaskAdditionalSettings; //Field offset: 0x40
	[JsonProperty("rws")]
	internal List<List<List<丅万丟丂丆丙且一丂>>> DivisionRewards; //Field offset: 0x48
	[JsonProperty("dvs")]
	internal List<List<int>> DivisionUps; //Field offset: 0x50
	[JsonProperty("dhv")]
	internal List<List<int>> DivisionHaxPoints; //Field offset: 0x58
	[JsonProperty("dht")]
	internal List<List<丄丛丝丈丏丒丝丟丕>> DivisionHaxTribute; //Field offset: 0x60

	public 丄丂丕丆且下下七下() { }

	public int 且丕三丞丁不丝丂丅() { }

	public int 丕丂丗丁丟丛业丒丌() { }

	public List<List<int>> 业丘丄丟丕一丂专丙() { }

	public List<List<List<丅万丟丂丆丙且一丂>>> 东丗丒下丏丙丅丞上() { }

	public int 丟丆丈且丏不七丒丅() { }

}
