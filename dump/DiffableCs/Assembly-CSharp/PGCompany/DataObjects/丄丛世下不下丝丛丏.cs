namespace PGCompany.DataObjects;

[世丞下丛不且专三丕(ConfigId::PlayerLimits (266), 丄丏上丂且东不丄丐::NewtonSoftJson (1), True)]
internal sealed class 丄丛世下不下丝丛丏
{
	internal class 丗丗世不丏丕一丕一
	{
		[JsonProperty(PropertyName = "min", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<int> Min; //Field offset: 0x10
		[JsonProperty(PropertyName = "max", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<int> Max; //Field offset: 0x18
		[JsonProperty(PropertyName = "timer", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<float> Timer; //Field offset: 0x20

		public 丗丗世不丏丕一丕一() { }

	}

	internal sealed class 且丘七专丕丂丕丗万 : 丗丗世不丏丕一丕一
	{
		[JsonProperty(PropertyName = "minPerTeam", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<int> MinPerTeam; //Field offset: 0x28
		[JsonProperty(PropertyName = "start", NullValueHandling = NullValueHandling::Ignore (1))]
		internal string Start; //Field offset: 0x30
		[JsonProperty(PropertyName = "maxWarmUp", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<int> MaxWarmUp; //Field offset: 0x38
		[JsonProperty(PropertyName = "maps", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Dictionary<string, 丗丗世不丏丕一丕一> Maps; //Field offset: 0x40

		public 且丘七专丕丂丕丗万() { }

	}

	internal sealed class 业下丙丟丂世三三七
	{
		[JsonProperty(PropertyName = "minToStart", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<int> MinToStart; //Field offset: 0x10
		[JsonProperty(PropertyName = "maxSize", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<int> MaxSize; //Field offset: 0x18
		[JsonProperty(PropertyName = "fullSize", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<int> FullSize; //Field offset: 0x20
		[JsonProperty(PropertyName = "siegeRoomMax", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<int> SiegeRoomMax; //Field offset: 0x28

		public 业下丙丟丂世三三七() { }

	}

	internal const string 丒七丞七与东丟上丂; //Field offset: 0x0
	internal const string 七专丗一万丂丅丕丘; //Field offset: 0x0
	[JsonProperty("v")]
	internal int Version; //Field offset: 0x10
	[JsonProperty(PropertyName = "modes", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Dictionary<string, 且丘七专丕丂丕丗万> Modes; //Field offset: 0x18
	[JsonProperty(PropertyName = "squad", NullValueHandling = NullValueHandling::Ignore (1))]
	internal 业下丙丟丂世三三七 Squad; //Field offset: 0x20

	public 丄丛世下不下丝丛丏() { }

}
