namespace Org.BouncyCastle.Crypto.Engines;

public class IesEngine
{
	private readonly IBasicAgreement agree; //Field offset: 0x10
	private readonly IDerivationFunction kdf; //Field offset: 0x18
	private readonly IMac mac; //Field offset: 0x20
	private readonly BufferedBlockCipher cipher; //Field offset: 0x28
	private readonly byte[] macBuf; //Field offset: 0x30
	private bool forEncryption; //Field offset: 0x38
	private ICipherParameters privParam; //Field offset: 0x40
	private ICipherParameters pubParam; //Field offset: 0x48
	private IesParameters param; //Field offset: 0x50

	public IesEngine(IBasicAgreement agree, IDerivationFunction kdf, IMac mac) { }

	public IesEngine(IBasicAgreement agree, IDerivationFunction kdf, IMac mac, BufferedBlockCipher cipher) { }

	private byte[] DecryptBlock(byte[] in_enc, int inOff, int inLen, byte[] z) { }

	private byte[] EncryptBlock(byte[] input, int inOff, int inLen, byte[] z) { }

	private byte[] GenerateKdfBytes(KdfParameters kParam, int length) { }

	public virtual void Init(bool forEncryption, ICipherParameters privParameters, ICipherParameters pubParameters, ICipherParameters iesParameters) { }

	public virtual byte[] ProcessBlock(byte[] input, int inOff, int inLen) { }

}
