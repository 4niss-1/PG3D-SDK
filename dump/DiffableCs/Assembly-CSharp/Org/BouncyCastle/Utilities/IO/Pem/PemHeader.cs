namespace Org.BouncyCastle.Utilities.IO.Pem;

public class PemHeader
{
	private string name; //Field offset: 0x10
	private string val; //Field offset: 0x18

	public virtual string Name
	{
		 get { } //Length: 5
	}

	public virtual string Value
	{
		 get { } //Length: 5
	}

	public PemHeader(string name, string val) { }

	public override bool Equals(object obj) { }

	public virtual string get_Name() { }

	public virtual string get_Value() { }

	public override int GetHashCode() { }

	private int GetHashCode(string s) { }

}
