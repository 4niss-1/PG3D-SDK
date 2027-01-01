namespace Org.BouncyCastle.Crypto.Paddings;

public class ISO10126d2Padding : IBlockCipherPadding
{
	private SecureRandom random; //Field offset: 0x10

	public string PaddingName
	{
		 get { } //Length: 44
	}

	public ISO10126d2Padding() { }

	public int AddPadding(byte[] input, int inOff) { }

	public string get_PaddingName() { }

	public void Init(SecureRandom random) { }

	public int PadCount(byte[] input) { }

}
