namespace Rilisoft;

public struct SkinMemento : IEquatable<SkinMemento>
{
	[SerializeField]
	private string id; //Field offset: 0x0
	[SerializeField]
	private string name; //Field offset: 0x8
	[SerializeField]
	private string skin; //Field offset: 0x10
	private Nullable<int> _skinHashCode; //Field offset: 0x18

	public string Id
	{
		 get { } //Length: 26
	}

	public string Name
	{
		 get { } //Length: 27
	}

	public string Skin
	{
		 get { } //Length: 27
	}

	public SkinMemento(string 不丟丏丑丆丄丝丛丑, string 丐丆不丞丕东丂不一, string 且一丝且万三丒丘不) { }

	public bool Equals(SkinMemento 丆丘丒丘与丝丗丗万) { }

	public override bool Equals(object 丛且丈丕丅上下世不) { }

	public string get_Id() { }

	public string get_Name() { }

	public string get_Skin() { }

	public override int GetHashCode() { }

	public override string ToString() { }

	private int 丁一丗世丘三东丕丂() { }

}
