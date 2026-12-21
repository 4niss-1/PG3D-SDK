namespace PGCompany.DataObjects;

[与丆一丟丌丑丄三丕(ConfigId::PlayerLimits (266), 丛丆丆丝一不七不丂::NewtonSoftJson (1), True)]
internal sealed class 丕丕丂丝丘丏一丙三
{
	public sealed class 一世丗不业丌七专丐 : 丄业丈丁业丒丝三丒
	{
		[JsonProperty(PropertyName = "minPerTeam", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> MinPerTeam; //Field offset: 0x28
		[JsonProperty(PropertyName = "start", NullValueHandling = NullValueHandling::Ignore (1))]
		internal string Start; //Field offset: 0x30
		[JsonProperty(PropertyName = "maxWarmUp", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> MaxWarmUp; //Field offset: 0x38
		[JsonProperty(PropertyName = "maps", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Dictionary<String, 丄业丈丁业丒丝三丒> Maps; //Field offset: 0x40

		public 一世丗不业丌七专丐() { }

	}

	public class 丄业丈丁业丒丝三丒
	{
		[JsonProperty(PropertyName = "min", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> Min; //Field offset: 0x10
		[JsonProperty(PropertyName = "max", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> Max; //Field offset: 0x18
		[JsonProperty(PropertyName = "timer", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Single> Timer; //Field offset: 0x20

		public 丄业丈丁业丒丝三丒() { }

	}

	public sealed class 丑丄上丆七三丝东丁
	{
		[JsonProperty(PropertyName = "minToStart", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> MinToStart; //Field offset: 0x10
		[JsonProperty(PropertyName = "maxSize", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> MaxSize; //Field offset: 0x18
		[JsonProperty(PropertyName = "fullSize", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> FullSize; //Field offset: 0x20
		[JsonProperty(PropertyName = "siegeRoomMax", NullValueHandling = NullValueHandling::Ignore (1))]
		internal Nullable<Int32> SiegeRoomMax; //Field offset: 0x28

		public 丑丄上丆七三丝东丁() { }

	}

	internal const string 丒丛七下丕丘丞丗业; //Field offset: 0x0
	internal const string 丂东丒丙不丝丄三丁; //Field offset: 0x0
	[JsonProperty("v")]
	internal int Version; //Field offset: 0x10
	[JsonProperty(PropertyName = "modes", NullValueHandling = NullValueHandling::Ignore (1))]
	internal Dictionary<String, 一世丗不业丌七专丐> Modes; //Field offset: 0x18
	[JsonProperty(PropertyName = "squad", NullValueHandling = NullValueHandling::Ignore (1))]
	internal 丑丄上丆七三丝东丁 Squad; //Field offset: 0x20

	public 丕丕丂丝丘丏一丙三() { }

}
