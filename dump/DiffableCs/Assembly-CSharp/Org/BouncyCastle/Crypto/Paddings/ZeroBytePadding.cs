namespace Org.BouncyCastle.Crypto.Paddings;

public class ZeroBytePadding : IBlockCipherPadding
{

	public string PaddingName
	{
		 get { } //Length: 44
	}

	public ZeroBytePadding() { }

	public int AddPadding(byte[] input, int inOff) { }

	public string get_PaddingName() { }

	public void Init(SecureRandom random) { }

	public int PadCount(byte[] input) { }

}
