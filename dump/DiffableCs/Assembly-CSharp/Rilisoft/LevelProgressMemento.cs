namespace Rilisoft;

internal sealed class LevelProgressMemento : IEquatable<LevelProgressMemento>
{
	[SerializeField]
	private string levelId; //Field offset: 0x10
	[SerializeField]
	private int coinCount; //Field offset: 0x18
	[SerializeField]
	private int gemCount; //Field offset: 0x1C
	[SerializeField]
	private int starCount; //Field offset: 0x20

	internal int CoinCount
	{
		internal get { } //Length: 4
		internal set { } //Length: 4
	}

	internal int GemCount
	{
		internal get { } //Length: 4
		internal set { } //Length: 4
	}

	internal string LevelId
	{
		internal get { } //Length: 66
		internal set { } //Length: 56
	}

	internal int StarCount
	{
		internal get { } //Length: 4
		internal set { } //Length: 4
	}

	public LevelProgressMemento(string 丗丒丏丞丒丗丕丕丄) { }

	public override bool Equals(LevelProgressMemento 丑丙与与万不世丈三) { }

	public virtual bool Equals(object 丅丆丏丄七丂丑世七) { }

	internal int get_CoinCount() { }

	internal int get_GemCount() { }

	internal string get_LevelId() { }

	internal int get_StarCount() { }

	public virtual int GetHashCode() { }

	internal void set_CoinCount(int 丒丂丐丘丂三丅丐丕) { }

	internal void set_GemCount(int 丒丂丐丘丂三丅丐丕) { }

	internal void set_LevelId(string 丒丂丐丘丂三丅丐丕) { }

	internal void set_StarCount(int 丒丂丐丘丂三丅丐丕) { }

	public virtual string ToString() { }

	internal static LevelProgressMemento 业业丙不丝一丕与丈(LevelProgressMemento 丙丘丄三丙丗丁丟丑, LevelProgressMemento 丒丟丂与下丅丒丅丝) { }

}
