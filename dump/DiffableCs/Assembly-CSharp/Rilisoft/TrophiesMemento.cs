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

	public TrophiesMemento(int 丙上丙业万丈一丁丏, int 丒丞丑丏丕下丟丌丑, int 丘专丈丈丙丛丆丗丅) { }

	public TrophiesMemento(int 丙上丙业万丈一丁丏, int 丒丞丑丏丕下丟丌丑, int 丘专丈丈丙丛丆丗丅, bool 丘丑丞与丈丗丆丛东) { }

	public override bool Equals(TrophiesMemento 丑丙与与万不世丈三) { }

	public virtual bool Equals(object 丅丆丏丄七丂丑世七) { }

	public bool get_Conflicted() { }

	public int get_Season() { }

	public int get_Trophies() { }

	public int get_TrophiesNegative() { }

	public int get_TrophiesPositive() { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

	internal static TrophiesMemento 业业丙不丝一丕与丈(TrophiesMemento 丙丘丄三丙丗丁丟丑, TrophiesMemento 丒丟丂与下丅丒丅丝) { }

}
