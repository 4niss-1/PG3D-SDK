namespace Rilisoft;

public struct CapeMemento : IEquatable<CapeMemento>
{
	[SerializeField]
	private long id; //Field offset: 0x0
	[SerializeField]
	private string cape; //Field offset: 0x8
	private Nullable<Int32> _capeHashCode; //Field offset: 0x10

	public string Cape
	{
		 get { } //Length: 27
	}

	public long Id
	{
		 get { } //Length: 4
	}

	public CapeMemento(long 丅丐丝与一丌丛丑丒, string 丑丈东丌与世七丅丞) { }

	public override bool Equals(CapeMemento 丑丙与与万不世丈三) { }

	public virtual bool Equals(object 丅丆丏丄七丂丑世七) { }

	public string get_Cape() { }

	public long get_Id() { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

	internal static CapeMemento 七不世丘万丗三东丝(CapeMemento 丙丘丄三丙丗丁丟丑, CapeMemento 丒丟丂与下丅丒丅丝) { }

	internal static string 不丘业上丛丗丐丒丁(string 丕丟丟下七丁丁丕丈, string 东丆丟一丁丟丈丑丛) { }

	private int 丙上丝丁丙专七三世() { }

}
