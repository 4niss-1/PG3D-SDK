namespace Progress;

internal class DailyTierProgress : ICloneable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<DailyTierOffersSettingKey, string> <>9__11_0; //Field offset: 0x8
		public static Func<DailyTierOffersSettingKey, DailyTierOffersSettingKey> <>9__12_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal DailyTierOffersSettingKey 丏七专不七丌与丁丘(DailyTierOffersSettingKey s) { }

		internal string 东专丈与专丌丆丈丏(DailyTierOffersSettingKey i) { }

	}

	internal class DailyTierOffersSettingKey : IEquatable<DailyTierOffersSettingKey>
	{
		private const char SEPARATOR; //Field offset: 0x0
		[JsonProperty("c")]
		private 丝且世丝丐业丏丂丟 _costContainer; //Field offset: 0x10
		[JsonProperty("i")]
		private 丝且世丝丐业丏丂丟 _indexContainer; //Field offset: 0x18
		[CompilerGenerated]
		private string <Raw>k__BackingField; //Field offset: 0x20

		internal int Cost
		{
			 get { } //Length: 11
			private set { } //Length: 30
		}

		internal int Index
		{
			 get { } //Length: 11
			private set { } //Length: 30
		}

		[JsonProperty("r")]
		internal string Raw
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		[Obsolete("constructor only for serializator", True)]
		internal DailyTierOffersSettingKey() { }

		internal DailyTierOffersSettingKey(string 且七丕丏丒丅丝七丑) { }

		internal DailyTierOffersSettingKey(int 专丁丆丁丌丙丏丘三, int 丒丐丑万丝丗七丕丑) { }

		public bool Equals(DailyTierOffersSettingKey 丆丘丒丘与丝丗丗万) { }

		public override bool Equals(object 丛且丈丕丅上下世不) { }

		internal int get_Cost() { }

		internal int get_Index() { }

		[CompilerGenerated]
		internal string get_Raw() { }

		public override int GetHashCode() { }

		private void set_Cost(int 丁丗世下七丒丑丏丒) { }

		private void set_Index(int 丁丗世下七丒丑丏丒) { }

		[CompilerGenerated]
		private void set_Raw(string value) { }

		public override string ToString() { }

	}

	[JsonProperty("s")]
	private 丝且世丝丐业丏丂丟 _seasonIdContainer; //Field offset: 0x10
	[JsonProperty("i")]
	private 丝且世丝丐业丏丂丟 _generateIndexContainer; //Field offset: 0x18
	[JsonProperty("t")]
	internal string TierKey; //Field offset: 0x20
	[JsonProperty("ss")]
	internal List<DailyTierOffersSettingKey> SelectedSettings; //Field offset: 0x28

	internal int GenerateIndex
	{
		 get { } //Length: 11
		 set { } //Length: 30
	}

	internal int SeasonId
	{
		 get { } //Length: 11
		 set { } //Length: 30
	}

	public DailyTierProgress() { }

	public object Clone() { }

	internal int get_GenerateIndex() { }

	internal int get_SeasonId() { }

	internal void set_GenerateIndex(int 丁丗世下七丒丑丏丒) { }

	internal void set_SeasonId(int 丁丗世下七丒丑丏丒) { }

	internal static Dictionary<string, object> 丂丑业丑三丌不下丙(DailyTierProgress 丙丆专业不丄丛丌一, DailyTierProgress 丏丏丂一东丑丄世丁) { }

	internal static Dictionary<string, object> 万下专下丒丏丗上且(DailyTierProgress 丒丕一丐丑且丗丄丞) { }

}
