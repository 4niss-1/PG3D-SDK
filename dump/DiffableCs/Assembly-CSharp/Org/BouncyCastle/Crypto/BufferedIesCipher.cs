namespace Org.BouncyCastle.Crypto;

public class BufferedIesCipher : BufferedCipherBase
{
	private readonly IesEngine engine; //Field offset: 0x10
	private bool forEncryption; //Field offset: 0x18
	private MemoryStream buffer; //Field offset: 0x20

	public override string AlgorithmName
	{
		 get { } //Length: 44
	}

	public BufferedIesCipher(IesEngine engine) { }

	public override byte[] DoFinal() { }

	public override byte[] DoFinal(byte[] input, int inOff, int length) { }

	public override string get_AlgorithmName() { }

	public override int GetBlockSize() { }

	public override int GetOutputSize(int inputLen) { }

	public override int GetUpdateOutputSize(int inputLen) { }

	public override void Init(bool forEncryption, ICipherParameters parameters) { }

	public override byte[] ProcessByte(byte input) { }

	public override byte[] ProcessBytes(byte[] input, int inOff, int length) { }

	public override void Reset() { }

}
