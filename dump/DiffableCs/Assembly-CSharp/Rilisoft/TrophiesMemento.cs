namespace Rilisoft;

public struct TrophiesMemento : IEquatable<TrophiesMemento>
{
	private readonly bool _conflicted; //Field offset: 0x0
	[SerializeField]
	private int trophiesNegative; //Field offset: 0x4
	[SerializeField]
	private int trophiesPositive; //Field offset: 0x8
	[SerializeField]
	private int season; //Field offset: 0xC

	public bool Conflicted
	{
		 get { } //Length: 4
	}

	public int Season
	{
		 get { } //Length: 4
	}

	public int Trophies
	{
		 get { } //Length: 7
	}

	public int TrophiesNegative
	{
		 get { } //Length: 4
	}

	public int TrophiesPositive
	{
		 get { } //Length: 4
	}

	public TrophiesMemento(int 一下丝丐且丙丄丑不, int 丂且丟东丒三不丏丕, int 丙丗七丝丗丑丞丑丐) { }

	public TrophiesMemento(int 一下丝丐且丙丄丑不, int 丂且丟东丒三不丏丕, int 丙丗七丝丗丑丞丑丐, bool 丘丏丗丐丏丐专丈丘) { }

	public bool Equals(TrophiesMemento 丆丘丒丘与丝丗丗万) { }

	public override bool Equals(object 丛且丈丕丅上下世不) { }

	public bool get_Conflicted() { }

	public int get_Season() { }

	public int get_Trophies() { }

	public int get_TrophiesNegative() { }

	public int get_TrophiesPositive() { }

	public override int GetHashCode() { }

	public override string ToString() { }

	internal static TrophiesMemento 一丐万丒丒世丕丞丑(TrophiesMemento 专丗东三丕丛业业且, TrophiesMemento 业七丛丌丐丅业丏丅) { }

}
