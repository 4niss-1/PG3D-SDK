namespace Org.BouncyCastle.Crypto.Macs;

public class CfbBlockCipherMac : IMac
{
	private byte[] mac; //Field offset: 0x10
	private byte[] Buffer; //Field offset: 0x18
	private int bufOff; //Field offset: 0x20
	private MacCFBBlockCipher cipher; //Field offset: 0x28
	private IBlockCipherPadding padding; //Field offset: 0x30
	private int macSize; //Field offset: 0x38

	public string AlgorithmName
	{
		 get { } //Length: 163
	}

	public CfbBlockCipherMac(IBlockCipher cipher) { }

	public CfbBlockCipherMac(IBlockCipher cipher, IBlockCipherPadding padding) { }

	public CfbBlockCipherMac(IBlockCipher cipher, int cfbBitSize, int macSizeInBits) { }

	public CfbBlockCipherMac(IBlockCipher cipher, int cfbBitSize, int macSizeInBits, IBlockCipherPadding padding) { }

	public void BlockUpdate(byte[] input, int inOff, int len) { }

	public int DoFinal(byte[] output, int outOff) { }

	public string get_AlgorithmName() { }

	public int GetMacSize() { }

	public void Init(ICipherParameters parameters) { }

	public void Reset() { }

	public void Update(byte input) { }

}
