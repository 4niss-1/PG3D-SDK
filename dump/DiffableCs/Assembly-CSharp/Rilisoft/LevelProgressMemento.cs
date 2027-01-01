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
		 get { } //Length: 4
		 set { } //Length: 4
	}

	internal int GemCount
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	internal string LevelId
	{
		 get { } //Length: 66
		 set { } //Length: 56
	}

	internal int StarCount
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public LevelProgressMemento(string 下东丅丁与下上丌丅) { }

	public bool Equals(LevelProgressMemento 丆丘丒丘与丝丗丗万) { }

	public override bool Equals(object 丛且丈丕丅上下世不) { }

	internal int get_CoinCount() { }

	internal int get_GemCount() { }

	internal string get_LevelId() { }

	internal int get_StarCount() { }

	public override int GetHashCode() { }

	internal void set_CoinCount(int 丁丗世下七丒丑丏丒) { }

	internal void set_GemCount(int 丁丗世下七丒丑丏丒) { }

	internal void set_LevelId(string 丁丗世下七丒丑丏丒) { }

	internal void set_StarCount(int 丁丗世下七丒丑丏丒) { }

	public override string ToString() { }

	internal static LevelProgressMemento 一丐万丒丒世丕丞丑(LevelProgressMemento 专丗东三丕丛业业且, LevelProgressMemento 业七丛丌丐丅业丏丅) { }

}
