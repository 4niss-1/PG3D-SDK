namespace Progress;

internal class DailyTierProgress : ICloneable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<DailyTierOffersSettingKey, String> <>9__11_0; //Field offset: 0x8
		public static Func<DailyTierOffersSettingKey, DailyTierOffersSettingKey> <>9__12_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string 丒七七丆不专业丛丈(DailyTierOffersSettingKey i) { }

		internal DailyTierOffersSettingKey 丝丑不丁丏东丅丄丛(DailyTierOffersSettingKey s) { }

	}

	public class DailyTierOffersSettingKey : IEquatable<DailyTierOffersSettingKey>
	{
		private const char SEPARATOR; //Field offset: 0x0
		[JsonProperty("c")]
		private 丅丂丈丄丆丟专丟万 _costContainer; //Field offset: 0x10
		[JsonProperty("i")]
		private 丅丂丈丄丆丟专丟万 _indexContainer; //Field offset: 0x18
		[CompilerGenerated]
		private string <Raw>k__BackingField; //Field offset: 0x20

		internal int Cost
		{
			internal get { } //Length: 11
			private set { } //Length: 30
		}

		internal int Index
		{
			internal get { } //Length: 11
			private set { } //Length: 30
		}

		[JsonProperty("r")]
		internal string Raw
		{
			[CompilerGenerated]
			internal get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		[Obsolete("constructor only for serializator", True)]
		internal DailyTierOffersSettingKey() { }

		internal DailyTierOffersSettingKey(string 丂丙丞丄丗丌丗丆业) { }

		internal DailyTierOffersSettingKey(int 丛丘丝丌且丞丌世丅, int 丄三东丂丘丅丅丄一) { }

		public override bool Equals(DailyTierOffersSettingKey 丑丙与与万不世丈三) { }

		public virtual bool Equals(object 丅丆丏丄七丂丑世七) { }

		internal int get_Cost() { }

		internal int get_Index() { }

		[CompilerGenerated]
		internal string get_Raw() { }

		public virtual int GetHashCode() { }

		private void set_Cost(int 丒丂丐丘丂三丅丐丕) { }

		private void set_Index(int 丒丂丐丘丂三丅丐丕) { }

		[CompilerGenerated]
		private void set_Raw(string value) { }

		public virtual string ToString() { }

	}

	[JsonProperty("s")]
	private 丅丂丈丄丆丟专丟万 _seasonIdContainer; //Field offset: 0x10
	[JsonProperty("i")]
	private 丅丂丈丄丆丟专丟万 _generateIndexContainer; //Field offset: 0x18
	[JsonProperty("t")]
	internal string TierKey; //Field offset: 0x20
	[JsonProperty("ss")]
	internal List<DailyTierOffersSettingKey> SelectedSettings; //Field offset: 0x28

	internal int GenerateIndex
	{
		internal get { } //Length: 11
		internal set { } //Length: 30
	}

	internal int SeasonId
	{
		internal get { } //Length: 11
		internal set { } //Length: 30
	}

	public DailyTierProgress() { }

	public override object Clone() { }

	internal int get_GenerateIndex() { }

	internal int get_SeasonId() { }

	internal void set_GenerateIndex(int 丒丂丐丘丂三丅丐丕) { }

	internal void set_SeasonId(int 丒丂丐丘丂三丅丐丕) { }

	internal static Dictionary<String, Object> 丁丞一丒业三东丅丕(DailyTierProgress 丅丒丁且三丑丂东丈, DailyTierProgress 丐且丏丟三丕丛东丐) { }

	internal static Dictionary<String, Object> 三丆丅丘丒丝丗丗丘(DailyTierProgress 丝丐丛东丌丈业丂与) { }

}
