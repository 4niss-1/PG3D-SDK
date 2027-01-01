namespace Org.BouncyCastle.Crypto.Encodings;

public class OaepEncoding : IAsymmetricBlockCipher
{
	private byte[] defHash; //Field offset: 0x10
	private IDigest hash; //Field offset: 0x18
	private IDigest mgf1Hash; //Field offset: 0x20
	private IAsymmetricBlockCipher engine; //Field offset: 0x28
	private SecureRandom random; //Field offset: 0x30
	private bool forEncryption; //Field offset: 0x38

	public string AlgorithmName
	{
		 get { } //Length: 100
	}

	public OaepEncoding(IAsymmetricBlockCipher cipher) { }

	public OaepEncoding(IAsymmetricBlockCipher cipher, IDigest hash) { }

	public OaepEncoding(IAsymmetricBlockCipher cipher, IDigest hash, byte[] encodingParams) { }

	public OaepEncoding(IAsymmetricBlockCipher cipher, IDigest hash, IDigest mgf1Hash, byte[] encodingParams) { }

	private byte[] DecodeBlock(byte[] inBytes, int inOff, int inLen) { }

	private byte[] EncodeBlock(byte[] inBytes, int inOff, int inLen) { }

	public string get_AlgorithmName() { }

	public int GetInputBlockSize() { }

	public int GetOutputBlockSize() { }

	public IAsymmetricBlockCipher GetUnderlyingCipher() { }

	public void Init(bool forEncryption, ICipherParameters param) { }

	private void ItoOSP(int i, byte[] sp) { }

	private byte[] maskGeneratorFunction1(byte[] Z, int zOff, int zLen, int length) { }

	public byte[] ProcessBlock(byte[] inBytes, int inOff, int inLen) { }

}
