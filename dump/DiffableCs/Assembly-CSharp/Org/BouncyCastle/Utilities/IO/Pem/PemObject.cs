namespace Org.BouncyCastle.Utilities.IO.Pem;

public class PemObject : PemObjectGenerator
{
	private string type; //Field offset: 0x10
	private IList headers; //Field offset: 0x18
	private byte[] content; //Field offset: 0x20

	public byte[] Content
	{
		 get { } //Length: 5
	}

	public IList Headers
	{
		 get { } //Length: 5
	}

	public string Type
	{
		 get { } //Length: 5
	}

	public PemObject(string type, byte[] content) { }

	public PemObject(string type, IList headers, byte[] content) { }

	public PemObject Generate() { }

	public byte[] get_Content() { }

	public IList get_Headers() { }

	public string get_Type() { }

}
