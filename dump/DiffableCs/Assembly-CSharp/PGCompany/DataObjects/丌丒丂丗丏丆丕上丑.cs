namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::EventCenterV2ForC (234), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
[世丞下丛不且专三丕(ConfigId::EventCenterV2ForB (233), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
[世丞下丛不且专三丕(ConfigId::EventCenterV2 (232), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
public class 丌丒丂丗丏丆丕上丑
{
	internal class 丈丌丆下万丏丞七丞
	{
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x10
		[JsonProperty("sc")]
		internal string ShowInCalendar; //Field offset: 0x18
		[JsonProperty("i")]
		internal 丝且世丝丐业丏丂丟 EventId; //Field offset: 0x20
		[JsonProperty("sd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal DateTime StartDate; //Field offset: 0x28
		[JsonProperty("ed", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal DateTime EndDate; //Field offset: 0x30
		[JsonProperty("p")]
		internal int Priority; //Field offset: 0x38
		[JsonProperty("et")]
		internal 专一丏丗下丛丝丂东 EventType; //Field offset: 0x3C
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
		[JsonProperty("sdd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal DateTime StartDistributionDate; //Field offset: 0x88
		[JsonProperty("edd", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal DateTime EndDistributionDate; //Field offset: 0x90
		[JsonProperty("ex", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Expression; //Field offset: 0x98
		[JsonProperty("seg", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal string Segment; //Field offset: 0xA0
		[JsonProperty("gi", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int GroupId; //Field offset: 0xA8

		public 丈丌丆下万丏丞七丞() { }

	}

	internal class 丌业万丐一万丞丁丈
	{
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x10
		[JsonProperty("i")]
		internal 丝且世丝丐业丏丂丟 GroupId; //Field offset: 0x14
		[JsonProperty("p")]
		internal int Priority; //Field offset: 0x1C
		[JsonProperty("en")]
		internal List<string> Entries; //Field offset: 0x20
		[JsonProperty("buvn")]
		internal string TabViewName; //Field offset: 0x28
		[JsonProperty("mvn")]
		internal string MainViewName; //Field offset: 0x30
		[JsonProperty("s")]
		internal string Style; //Field offset: 0x38

		public 丌业万丐一万丞丁丈() { }

	}

	internal class 丝丅东不丆丗且丘丈
	{
		[JsonProperty("e")]
		internal bool IsEnable; //Field offset: 0x10
		[JsonProperty("seg")]
		internal string Segment; //Field offset: 0x18
		[JsonProperty("ex")]
		internal string Expression; //Field offset: 0x20
		[JsonProperty("p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
		internal int Priority; //Field offset: 0x28

		public 丝丅东不丆丗且丘丈() { }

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
	internal List<丈丌丆下万丏丞七丞> EntriesSettings; //Field offset: 0x20
	[JsonProperty("gs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丌业万丐一万丞丁丈> GroupsSettings; //Field offset: 0x28
	[JsonProperty("segs", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal List<丝丅东不丆丗且丘丈> SegmentsSettings; //Field offset: 0x30

	public 丌丒丂丗丏丆丕上丑() { }

}
