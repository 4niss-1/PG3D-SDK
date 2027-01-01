namespace Org.BouncyCastle.Crypto.Encodings;

public class Pkcs1Encoding : IAsymmetricBlockCipher
{
	public const string StrictLengthEnabledProperty; //Field offset: 0x0
	private const int HeaderLength; //Field offset: 0x0
	private static readonly bool[] strictLengthEnabled; //Field offset: 0x0
	private SecureRandom random; //Field offset: 0x10
	private IAsymmetricBlockCipher engine; //Field offset: 0x18
	private bool forEncryption; //Field offset: 0x20
	private bool forPrivateKey; //Field offset: 0x21
	private bool useStrictLength; //Field offset: 0x22
	private int pLen; //Field offset: 0x24
	private byte[] fallback; //Field offset: 0x28

	public string AlgorithmName
	{
		 get { } //Length: 100
	}

	public static bool StrictLengthEnabled
	{
		 get { } //Length: 107
		 set { } //Length: 109
	}

	private static Pkcs1Encoding() { }

	public Pkcs1Encoding(IAsymmetricBlockCipher cipher) { }

	public Pkcs1Encoding(IAsymmetricBlockCipher cipher, int pLen) { }

	public Pkcs1Encoding(IAsymmetricBlockCipher cipher, byte[] fallback) { }

	private static int CheckPkcs1Encoding(byte[] encoded, int pLen) { }

	private byte[] DecodeBlock(byte[] input, int inOff, int inLen) { }

	private byte[] DecodeBlockOrRandom(byte[] input, int inOff, int inLen) { }

	private byte[] EncodeBlock(byte[] input, int inOff, int inLen) { }

	public string get_AlgorithmName() { }

	public static bool get_StrictLengthEnabled() { }

	public int GetInputBlockSize() { }

	public int GetOutputBlockSize() { }

	public IAsymmetricBlockCipher GetUnderlyingCipher() { }

	public void Init(bool forEncryption, ICipherParameters parameters) { }

	public byte[] ProcessBlock(byte[] input, int inOff, int length) { }

	public static void set_StrictLengthEnabled(bool value) { }

}
