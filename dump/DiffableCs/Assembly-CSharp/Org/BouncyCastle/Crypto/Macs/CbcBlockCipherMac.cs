namespace Org.BouncyCastle.Crypto.Macs;

public class CbcBlockCipherMac : IMac
{
	private byte[] buf; //Field offset: 0x10
	private int bufOff; //Field offset: 0x18
	private IBlockCipher cipher; //Field offset: 0x20
	private IBlockCipherPadding padding; //Field offset: 0x28
	private int macSize; //Field offset: 0x30

	public string AlgorithmName
	{
		 get { } //Length: 70
	}

	public CbcBlockCipherMac(IBlockCipher cipher) { }

	public CbcBlockCipherMac(IBlockCipher cipher, IBlockCipherPadding padding) { }

	public CbcBlockCipherMac(IBlockCipher cipher, int macSizeInBits) { }

	public CbcBlockCipherMac(IBlockCipher cipher, int macSizeInBits, IBlockCipherPadding padding) { }

	public void BlockUpdate(byte[] input, int inOff, int len) { }

	public int DoFinal(byte[] output, int outOff) { }

	public string get_AlgorithmName() { }

	public int GetMacSize() { }

	public void Init(ICipherParameters parameters) { }

	public void Reset() { }

	public void Update(byte input) { }

}
