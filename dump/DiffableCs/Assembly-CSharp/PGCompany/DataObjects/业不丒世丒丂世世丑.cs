namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::EventCenterForB (220), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
[与丆一丟丌丑丄三丕(ConfigId::EventCenterForC (225), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
[与丆一丟丌丑丄三丕(ConfigId::EventCenter (202), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
public class 业不丒世丒丂世世丑
{
	public class 丑丐下七一一丈丐丆
	{
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x10
		[JsonProperty("sc")]
		internal string ShowInCalendar; //Field offset: 0x18
		[JsonProperty("i")]
		internal 丅丂丈丄丆丟专丟万 EventId; //Field offset: 0x20
		[JsonProperty("sd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal DateTime StartDate; //Field offset: 0x28
		[JsonProperty("ed", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal DateTime EndDate; //Field offset: 0x30
		[JsonProperty("p")]
		internal int Priority; //Field offset: 0x38
		[JsonProperty("et")]
		internal 世下七下三丕下上万 EventType; //Field offset: 0x3C
		[JsonProperty("bvn")]
		internal string BannerViewName; //Field offset: 0x40
		[JsonProperty("buvn")]
		internal string TabViewName; //Field offset: 0x48
		[JsonProperty("mivn")]
		internal string MainInfoViewName; //Field offset: 0x50
		[JsonProperty("mavn")]
		internal string MainActiveViewName; //Field offset: 0x58
		[JsonProperty("lvn")]
		internal string LobbyViewName; //Field offset: 0x60
		[JsonProperty("lvn1")]
		internal string LobbyAdditional1ViewName; //Field offset: 0x68
		[JsonProperty("lvn2")]
		internal string LobbyAdditional2ViewName; //Field offset: 0x70
		[JsonProperty("s")]
		internal string Style; //Field offset: 0x78
		[JsonProperty("sp")]
		internal bool ShowPresentation; //Field offset: 0x80
		[JsonProperty("sсa", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal bool ShowCharacter; //Field offset: 0x81

		public 丑丐下七一一丈丐丆() { }

	}

	public class 世丌丞丞上丒丝丑丄
	{
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x10
		[JsonProperty("i")]
		internal 丅丂丈丄丆丟专丟万 GroupId; //Field offset: 0x14
		[JsonProperty("p")]
		internal int Priority; //Field offset: 0x1C
		[JsonProperty("en")]
		internal List<String> Entries; //Field offset: 0x20
		[JsonProperty("buvn")]
		internal string TabViewName; //Field offset: 0x28
		[JsonProperty("mvn")]
		internal string MainViewName; //Field offset: 0x30
		[JsonProperty("s")]
		internal string Style; //Field offset: 0x38

		public 世丌丞丞上丒丝丑丄() { }

	}

	[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool IsEventCenterActive; //Field offset: 0x10
	[JsonProperty("c", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool IsCalendarActive; //Field offset: 0x11
	[JsonProperty("sfp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int PresentationShowFrequency; //Field offset: 0x14
	[JsonProperty("sip", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int PresentationShowInterval; //Field offset: 0x18
	[JsonProperty("blo", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int BannerLevelOpen; //Field offset: 0x1C
	[JsonProperty("s", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丑丐下七一一丈丐丆> EntriesSettings; //Field offset: 0x20
	[JsonProperty("gs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<世丌丞丞上丒丝丑丄> GroupsSettings; //Field offset: 0x28

	public 业不丒世丒丂世世丑() { }

}
