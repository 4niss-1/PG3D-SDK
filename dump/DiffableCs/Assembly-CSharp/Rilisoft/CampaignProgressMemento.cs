namespace Rilisoft;

internal struct CampaignProgressMemento : IEquatable<CampaignProgressMemento>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<LevelProgressMemento, String> <>9__10_0; //Field offset: 0x8
		public static Func<LevelProgressMemento, Boolean> <>9__11_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool 万丌上不丑丙三与丅(LevelProgressMemento l) { }

		internal string 丈丁丘丑上不业丁一(LevelProgressMemento l) { }

	}

	[SerializeField]
	private List<LevelProgressMemento> levels; //Field offset: 0x0
	private bool _conflicted; //Field offset: 0x8

	internal bool Conflicted
	{
		internal get { } //Length: 5
	}

	internal List<LevelProgressMemento> Levels
	{
		internal get { } //Length: 118
	}

	internal CampaignProgressMemento(bool 丘丑丞与丈丗丆丛东) { }

	public override bool Equals(CampaignProgressMemento 丑丙与与万不世丈三) { }

	public virtual bool Equals(object 丅丆丏丄七丂丑世七) { }

	internal bool get_Conflicted() { }

	internal List<LevelProgressMemento> get_Levels() { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

	internal static CampaignProgressMemento 业业丙不丝一丕与丈(CampaignProgressMemento 丙丘丄三丙丗丁丟丑, CampaignProgressMemento 丒丟丂与下丅丒丅丝) { }

	internal void 东上三丄上丈丙丆丟() { }

}
