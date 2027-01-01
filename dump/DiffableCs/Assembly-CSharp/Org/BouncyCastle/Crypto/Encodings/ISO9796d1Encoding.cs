namespace Org.BouncyCastle.Crypto.Encodings;

public class ISO9796d1Encoding : IAsymmetricBlockCipher
{
	private static readonly BigInteger Sixteen; //Field offset: 0x0
	private static readonly BigInteger Six; //Field offset: 0x8
	private static readonly byte[] shadows; //Field offset: 0x10
	private static readonly byte[] inverse; //Field offset: 0x18
	private readonly IAsymmetricBlockCipher engine; //Field offset: 0x10
	private bool forEncryption; //Field offset: 0x18
	private int bitSize; //Field offset: 0x1C
	private int padBits; //Field offset: 0x20
	private BigInteger modulus; //Field offset: 0x28

	public string AlgorithmName
	{
		 get { } //Length: 100
	}

	private static ISO9796d1Encoding() { }

	public ISO9796d1Encoding(IAsymmetricBlockCipher cipher) { }

	private byte[] DecodeBlock(byte[] input, int inOff, int inLen) { }

	private byte[] EncodeBlock(byte[] input, int inOff, int inLen) { }

	public string get_AlgorithmName() { }

	public int GetInputBlockSize() { }

	public int GetOutputBlockSize() { }

	public int GetPadBits() { }

	public IAsymmetricBlockCipher GetUnderlyingCipher() { }

	public void Init(bool forEncryption, ICipherParameters parameters) { }

	public byte[] ProcessBlock(byte[] input, int inOff, int length) { }

	public void SetPadBits(int padBits) { }

}
