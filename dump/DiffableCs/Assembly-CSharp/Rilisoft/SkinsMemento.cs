namespace Rilisoft;

public struct SkinsMemento : IEquatable<SkinsMemento>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SkinMemento, string> <>9__14_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string 丛丆三丄丆丄下丂丂(SkinMemento s) { }

	}

	private readonly bool _conflicted; //Field offset: 0x0
	[SerializeField]
	private CapeMemento cape; //Field offset: 0x8
	[SerializeField]
	private List<SkinMemento> skins; //Field offset: 0x20
	[SerializeField]
	private List<string> deletedSkins; //Field offset: 0x28

	public CapeMemento Cape
	{
		 get { } //Length: 21
	}

	public bool Conflicted
	{
		 get { } //Length: 4
	}

	public List<string> DeletedSkins
	{
		 get { } //Length: 122
	}

	public List<SkinMemento> Skins
	{
		 get { } //Length: 122
	}

	public SkinsMemento(IEnumerable<SkinMemento> 丛与丛上丟七丘丒世, IEnumerable<string> 丟丞丈专不与业丐不, CapeMemento 下丒丘丝七丗丗丛七) { }

	public SkinsMemento(IEnumerable<SkinMemento> 丛与丛上丟七丘丒世, IEnumerable<string> 丟丞丈专不与业丐不, CapeMemento 下丒丘丝七丗丗丛七, bool 丘丏丗丐丏丐专丈丘) { }

	public bool Equals(SkinsMemento 丆丘丒丘与丝丗丗万) { }

	public override bool Equals(object 丛且丈丕丅上下世不) { }

	public CapeMemento get_Cape() { }

	public bool get_Conflicted() { }

	public List<string> get_DeletedSkins() { }

	public List<SkinMemento> get_Skins() { }

	public override int GetHashCode() { }

	public override string ToString() { }

	internal static SkinsMemento 一丐万丒丒世丕丞丑(SkinsMemento 专丗东三丕丛业业且, SkinsMemento 业七丛丌丐丅业丏丅) { }

	public Dictionary<string, SkinMemento> 世丁丛丝万七世上丈() { }

}
