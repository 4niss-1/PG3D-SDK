namespace Org.BouncyCastle.Crypto.Paddings;

public class ISO7816d4Padding : IBlockCipherPadding
{

	public string PaddingName
	{
		 get { } //Length: 44
	}

	public ISO7816d4Padding() { }

	public int AddPadding(byte[] input, int inOff) { }

	public string get_PaddingName() { }

	public void Init(SecureRandom random) { }

	public int PadCount(byte[] input) { }

}
