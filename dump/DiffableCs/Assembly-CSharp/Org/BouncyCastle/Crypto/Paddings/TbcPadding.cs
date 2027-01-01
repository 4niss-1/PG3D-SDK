namespace Org.BouncyCastle.Crypto.Paddings;

public class TbcPadding : IBlockCipherPadding
{

	public string PaddingName
	{
		 get { } //Length: 44
	}

	public TbcPadding() { }

	public virtual int AddPadding(byte[] input, int inOff) { }

	public string get_PaddingName() { }

	public virtual void Init(SecureRandom random) { }

	public virtual int PadCount(byte[] input) { }

}
