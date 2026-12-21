namespace Rilisoft;

public struct SkinMemento : IEquatable<SkinMemento>
{
	[SerializeField]
	private string id; //Field offset: 0x0
	[SerializeField]
	private string name; //Field offset: 0x8
	[SerializeField]
	private string skin; //Field offset: 0x10
	private Nullable<Int32> _skinHashCode; //Field offset: 0x18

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

	public SkinMemento(string 丅丐丝与一丌丛丑丒, string 丆万丘丑七专丆七且, string 丗丙与丟丑丙丈丏下) { }

	public override bool Equals(SkinMemento 丑丙与与万不世丈三) { }

	public virtual bool Equals(object 丅丆丏丄七丂丑世七) { }

	public string get_Id() { }

	public string get_Name() { }

	public string get_Skin() { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

	private int 上下丈七丄丅丘丁下() { }

}
