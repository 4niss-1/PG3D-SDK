namespace PGCompany;

[与丆一丟丌丑丄三丕(ConfigId::ClanWarV2Even (165), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
[与丆一丟丌丑丄三丕(ConfigId::ClanWarV2Odd (166), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 丘不三丐丁七丕丆下 : 不丏丟东丁丑丄丏丂
{
	public class 丄丄丛丅丒东世下丒
	{
		[JsonProperty("i")]
		internal 丅丂丈丄丆丟专丟万 Id; //Field offset: 0x10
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

		public 丄丄丛丅丒东世下丒() { }

	}

	public class 丈丄万丒丘丝一与且
	{
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x10
		[JsonProperty("sd")]
		internal DateTime StartDate; //Field offset: 0x18
		[JsonProperty("ed")]
		internal DateTime EndDate; //Field offset: 0x20
		[JsonConverter(typeof(丄丆丏上且丟业与丅))]
		[JsonProperty("trc")]
		internal 丅丂丈丄丆丟专丟万 TimeToRegClose; //Field offset: 0x28
		[JsonProperty("mprw")]
		internal 丅丂丈丄丆丟专丟万 MinPointsForReward; //Field offset: 0x30
		[JsonConverter(typeof(丄丆丏上且丟业与丅))]
		[JsonProperty("tr")]
		internal 丅丂丈丄丆丟专丟万 TimeRepeat; //Field offset: 0x38
		[JsonProperty("mprg")]
		internal 丅丂丈丄丆丟专丟万 MinPlayersForRegistration; //Field offset: 0x40
		[JsonConverter(typeof(丄丆丏上且丟业与丅))]
		[JsonProperty("tt")]
		internal 丅丂丈丄丆丟专丟万 TributeTime; //Field offset: 0x48
		[JsonConverter(typeof(丄丆丏上且丟业与丅))]
		[JsonProperty("trt")]
		internal 丅丂丈丄丆丟专丟万 TributeRewardTime; //Field offset: 0x50
		[JsonConverter(typeof(丄丆丏上且丟业与丅))]
		[JsonProperty("drg")]
		internal 丅丂丈丄丆丟专丟万 DelayRefreshGoblin; //Field offset: 0x58
		[JsonConverter(typeof(丄丆丏上且丟业与丅))]
		[JsonProperty("rtrg")]
		internal 丅丂丈丄丆丟专丟万 RepeatTimeRefreshGoblin; //Field offset: 0x60
		[JsonProperty("tw")]
		internal bool TechWorks; //Field offset: 0x68
		[JsonConverter(typeof(丄丆丏上且丟业与丅))]
		[JsonProperty("wrt")]
		internal int WarRepeatTime; //Field offset: 0x6C

		public 丈丄万丒丘丝一与且() { }

	}

	public class 丈丑丝七专世丛专丘
	{
		[JsonProperty("i")]
		internal 丅丂丈丄丆丟专丟万 Index; //Field offset: 0x10
		[JsonConverter(typeof(丄丘丆丅丈业下三不))]
		[JsonProperty("t")]
		internal 丁业不且丂丏丘三丏 Type; //Field offset: 0x18
		[JsonConverter(typeof(丄丘丆丅丈业下三不))]
		[JsonProperty("c")]
		internal 丐丗丂丏东与且世丗 Complexity; //Field offset: 0x1C
		[JsonProperty("ti")]
		internal 丅丂丈丄丆丟专丟万 TaskId; //Field offset: 0x20
		[JsonProperty("p")]
		internal 丅丂丈丄丆丟专丟万 Points; //Field offset: 0x28

		public 丈丑丝七专世丛专丘() { }

	}

	public class 上丟丄丂丄一丁丌丘
	{
		[JsonProperty("i")]
		internal 丅丂丈丄丆丟专丟万 Id; //Field offset: 0x10
		[JsonConverter(typeof(丄丘丆丅丈业下三不))]
		[JsonProperty("t")]
		internal 世七丄丂丄丌丂万丕 Type; //Field offset: 0x18
		[JsonConverter(typeof(三上丆丌丙三丙丛万))]
		[JsonProperty("sd")]
		internal 丅丂丈丄丆丟专丟万 StartDay; //Field offset: 0x1C
		[JsonProperty("st")]
		internal string StartTime; //Field offset: 0x28
		[JsonConverter(typeof(三上丆丌丙三丙丛万))]
		[JsonProperty("ed")]
		internal 丅丂丈丄丆丟专丟万 EndDay; //Field offset: 0x30
		[JsonProperty("et")]
		internal string EndTime; //Field offset: 0x38

		public 上丟丄丂丄一丁丌丘() { }

	}

	public class 丗业丘丘丁上不一且
	{
		[JsonProperty("i")]
		internal IntInterval Interval; //Field offset: 0x10
		[JsonProperty("t")]
		internal List<七丗丛丁丗与三不万> Tribute; //Field offset: 0x18

		public 丗业丘丘丁上不一且() { }

	}

	public class 世丄与丞专丐丝丕丝
	{
		[JsonConverter(typeof(丄丘丆丅丈业下三不))]
		[JsonProperty("d")]
		internal 与丒丟三丆不不丙丗 Division; //Field offset: 0x10
		[JsonConverter(typeof(丄丘丆丅丈业下三不))]
		[JsonProperty("t")]
		internal 丁业不且丂丏丘三丏 Type; //Field offset: 0x14
		[JsonConverter(typeof(丄丘丆丅丈业下三不))]
		[JsonProperty("c")]
		internal 丐丗丂丏东与且世丗 Complexity; //Field offset: 0x18
		[JsonProperty("tc")]
		internal 丅丂丈丄丆丟专丟万 TaskCount; //Field offset: 0x1C
		[JsonProperty("r", ItemConverterType = typeof(七丐丞丒业一一三世))]
		internal List<七丗丛丁丗与三不万> Rewards; //Field offset: 0x28

		public 世丄与丞专丐丝丕丝() { }

	}

	public class 丘不不世三一丈万丒
	{
		[JsonConverter(typeof(丄丘丆丅丈业下三不))]
		[JsonProperty("d")]
		internal 与丒丟三丆不不丙丗 Division; //Field offset: 0x10
		[JsonProperty("sp")]
		internal 丅丂丈丄丆丟专丟万 StartPoints; //Field offset: 0x14
		[JsonProperty("psl")]
		internal 丅丂丈丄丆丟专丟万 PointsStealLimit; //Field offset: 0x1C
		[JsonProperty("f")]
		internal 丅丂丈丄丆丟专丟万 Fuel; //Field offset: 0x24
		[JsonProperty("psp")]
		internal List<丅丂丈丄丆丟专丟万> PointsStealByPlace; //Field offset: 0x30
		[JsonProperty("srp")]
		internal List<丅丂丈丄丆丟专丟万> SilverRewardByPlace; //Field offset: 0x38

		public 丘不不世三一丈万丒() { }

	}

	[JsonProperty("cs")]
	internal 丈丄万丒丘丝一与且 CommonSettings; //Field offset: 0x10
	[JsonProperty("bt")]
	internal List<丄丄丛丅丒东世下丒> BaseTaskSettings; //Field offset: 0x18
	[JsonProperty("pt")]
	internal List<丈丑丝七专世丛专丘> PersonalTaskSettings; //Field offset: 0x20
	[JsonProperty("ct")]
	internal List<丈丑丝七专世丛专丘> ClanTaskSettings; //Field offset: 0x28
	[JsonProperty("es")]
	internal List<上丟丄丂丄一丁丌丘> EventSettings; //Field offset: 0x30
	[JsonProperty("frs")]
	internal List<丘不不世三一丈万丒> EventFortRaidSettings; //Field offset: 0x38
	[JsonProperty("tas")]
	internal List<世丄与丞专丐丝丕丝> TaskAdditionalSettings; //Field offset: 0x40
	[JsonProperty("rws")]
	internal List<List`1<List`1<七丗丛丁丗与三不万>>> DivisionRewards; //Field offset: 0x48
	[JsonProperty("dvs")]
	internal List<List`1<Int32>> DivisionUps; //Field offset: 0x50
	[JsonProperty("dhv")]
	internal List<List`1<Int32>> DivisionHaxPoints; //Field offset: 0x58
	[JsonProperty("dht")]
	internal List<List`1<丗业丘丘丁上不一且>> DivisionHaxTribute; //Field offset: 0x60

	public 丘不三丐丁七丕丆下() { }

	public override int 丂七三七丟丌丝不丌() { }

	public override int 下万上三丅丌丏丆万() { }

	public override List<List`1<List`1<七丗丛丁丗与三不万>>> 丑七上丄三丒三七七() { }

	public override int 丛丆丌下丗不丘与丅() { }

	public override List<List`1<Int32>> 丟丆上丟万东与一丅() { }

}
