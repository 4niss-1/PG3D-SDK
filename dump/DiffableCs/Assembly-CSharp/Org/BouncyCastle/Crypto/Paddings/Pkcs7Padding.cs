namespace Org.BouncyCastle.Crypto.Paddings;

public class Pkcs7Padding : IBlockCipherPadding
{

	public string PaddingName
	{
		 get { } //Length: 44
	}

	public Pkcs7Padding() { }

	public int AddPadding(byte[] input, int inOff) { }

	public string get_PaddingName() { }

	public void Init(SecureRandom random) { }

	public int PadCount(byte[] input) { }

}
