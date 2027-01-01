namespace Org.BouncyCastle.Crypto;

public abstract class BufferedCipherBase : IBufferedCipher
{
	protected static readonly byte[] EmptyBuffer; //Field offset: 0x0

	public abstract string AlgorithmName
	{
		 get { } //Length: 0
	}

	private static BufferedCipherBase() { }

	protected BufferedCipherBase() { }

	public virtual int DoFinal(byte[] input, int inOff, int length, byte[] output, int outOff) { }

	public virtual int DoFinal(byte[] input, byte[] output, int outOff) { }

	public virtual int DoFinal(byte[] output, int outOff) { }

	public abstract byte[] DoFinal(byte[] input, int inOff, int length) { }

	public virtual byte[] DoFinal(byte[] input) { }

	public abstract byte[] DoFinal() { }

	public abstract string get_AlgorithmName() { }

	public abstract int GetBlockSize() { }

	public abstract int GetOutputSize(int inputLen) { }

	public abstract int GetUpdateOutputSize(int inputLen) { }

	public abstract void Init(bool forEncryption, ICipherParameters parameters) { }

	public virtual int ProcessByte(byte input, byte[] output, int outOff) { }

	public abstract byte[] ProcessByte(byte input) { }

	public virtual byte[] ProcessBytes(byte[] input) { }

	public virtual int ProcessBytes(byte[] input, int inOff, int length, byte[] output, int outOff) { }

	public abstract byte[] ProcessBytes(byte[] input, int inOff, int length) { }

	public virtual int ProcessBytes(byte[] input, byte[] output, int outOff) { }

	public abstract void Reset() { }

}
