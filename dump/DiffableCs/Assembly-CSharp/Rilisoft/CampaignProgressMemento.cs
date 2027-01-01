namespace Rilisoft;

internal struct CampaignProgressMemento : IEquatable<CampaignProgressMemento>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<LevelProgressMemento, string> <>9__10_0; //Field offset: 0x8
		public static Func<LevelProgressMemento, bool> <>9__11_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 与丁万丆丕丌丑丈丈(LevelProgressMemento l) { }

		internal string 丛且丑丑世东且丈丆(LevelProgressMemento l) { }

	}

	[SerializeField]
	private List<LevelProgressMemento> levels; //Field offset: 0x0
	private bool _conflicted; //Field offset: 0x8

	internal bool Conflicted
	{
		 get { } //Length: 5
	}

	internal List<LevelProgressMemento> Levels
	{
		 get { } //Length: 118
	}

	internal CampaignProgressMemento(bool 丘丏丗丐丏丐专丈丘) { }

	public bool Equals(CampaignProgressMemento 丆丘丒丘与丝丗丗万) { }

	public override bool Equals(object 丛且丈丕丅上下世不) { }

	internal bool get_Conflicted() { }

	internal List<LevelProgressMemento> get_Levels() { }

	public override int GetHashCode() { }

	public override string ToString() { }

	internal static CampaignProgressMemento 一丐万丒丒世丕丞丑(CampaignProgressMemento 专丗东三丕丛业业且, CampaignProgressMemento 业七丛丌丐丅业丏丅) { }

	internal void 万专丝丘丒丄丙丅丅() { }

}
