namespace Org.BouncyCastle.Crypto.Macs;

public class ISO9797Alg3Mac : IMac
{
	private byte[] mac; //Field offset: 0x10
	private byte[] buf; //Field offset: 0x18
	private int bufOff; //Field offset: 0x20
	private IBlockCipher cipher; //Field offset: 0x28
	private IBlockCipherPadding padding; //Field offset: 0x30
	private int macSize; //Field offset: 0x38
	private KeyParameter lastKey2; //Field offset: 0x40
	private KeyParameter lastKey3; //Field offset: 0x48

	public string AlgorithmName
	{
		 get { } //Length: 44
	}

	public ISO9797Alg3Mac(IBlockCipher cipher) { }

	public ISO9797Alg3Mac(IBlockCipher cipher, IBlockCipherPadding padding) { }

	public ISO9797Alg3Mac(IBlockCipher cipher, int macSizeInBits) { }

	public ISO9797Alg3Mac(IBlockCipher cipher, int macSizeInBits, IBlockCipherPadding padding) { }

	public void BlockUpdate(byte[] input, int inOff, int len) { }

	public int DoFinal(byte[] output, int outOff) { }

	public string get_AlgorithmName() { }

	public int GetMacSize() { }

	public void Init(ICipherParameters parameters) { }

	public void Reset() { }

	public void Update(byte input) { }

}
