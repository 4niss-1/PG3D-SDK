namespace Org.BouncyCastle.Crypto.Macs;

public class CMac : IMac
{
	private const byte CONSTANT_128; //Field offset: 0x0
	private const byte CONSTANT_64; //Field offset: 0x0
	private byte[] ZEROES; //Field offset: 0x10
	private byte[] mac; //Field offset: 0x18
	private byte[] buf; //Field offset: 0x20
	private int bufOff; //Field offset: 0x28
	private IBlockCipher cipher; //Field offset: 0x30
	private int macSize; //Field offset: 0x38
	private byte[] L; //Field offset: 0x40
	private byte[] Lu; //Field offset: 0x48
	private byte[] Lu2; //Field offset: 0x50

	public string AlgorithmName
	{
		 get { } //Length: 70
	}

	public CMac(IBlockCipher cipher) { }

	public CMac(IBlockCipher cipher, int macSizeInBits) { }

	public void BlockUpdate(byte[] inBytes, int inOff, int len) { }

	public int DoFinal(byte[] outBytes, int outOff) { }

	private static byte[] DoubleLu(byte[] input) { }

	public string get_AlgorithmName() { }

	public int GetMacSize() { }

	public void Init(ICipherParameters parameters) { }

	public void Reset() { }

	private static int ShiftLeft(byte[] block, byte[] output) { }

	public void Update(byte input) { }

}
