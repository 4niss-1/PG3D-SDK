namespace PGCompany;

internal sealed class 丌丏丂下丒丏丁丏丝
{
	[JsonConverter(typeof(丌下丕东丗丕丄丒丙))]
	[JsonProperty("id")]
	internal 丈三业丑丒丑丘丈丑 TutorialId; //Field offset: 0x10
	[JsonProperty("en")]
	internal 丝且世丝丐业丏丂丟 _enabled; //Field offset: 0x14
	[JsonConverter(typeof(丌下丕东丗丕丄丒丙))]
	[JsonProperty("stt")]
	internal 丈丑丌丏丄丂丄世业 StartTriggerType; //Field offset: 0x1C
	[JsonProperty("sp")]
	internal List<string> StartPlaces; //Field offset: 0x20
	[JsonProperty("cs")]
	internal List<GameConditionSettings> GameConditionSettings; //Field offset: 0x28
	[JsonProperty("ss")]
	internal 东不且下丒丑丘丂丟 StepsSettings; //Field offset: 0x30
	[JsonProperty("p")]
	internal 丝且世丝丐业丏丂丟 _priority; //Field offset: 0x38

	[JsonIgnore]
	internal int 且上丆丙丘一丄不丘
	{
		 get { } //Length: 11
	}

	[JsonIgnore]
	internal bool 丘世业专下与丞丒丒
	{
		 get { } //Length: 85
	}

	public 丌丏丂下丒丏丁丏丝() { }

	internal bool 与丛丟丐丌万丝丑丛() { }

	internal int 丏丘丁丅下世丑丁丗() { }

}
