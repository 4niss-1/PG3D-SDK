namespace Org.BouncyCastle.Crypto.Engines;

public class RC4Engine : IStreamCipher
{
	private static readonly int STATE_LENGTH; //Field offset: 0x0
	private byte[] engineState; //Field offset: 0x10
	private int x; //Field offset: 0x18
	private int y; //Field offset: 0x1C
	private byte[] workingKey; //Field offset: 0x20

	public virtual string AlgorithmName
	{
		 get { } //Length: 44
	}

	private static RC4Engine() { }

	public RC4Engine() { }

	public virtual string get_AlgorithmName() { }

	public virtual void Init(bool forEncryption, ICipherParameters parameters) { }

	public virtual void ProcessBytes(byte[] input, int inOff, int length, byte[] output, int outOff) { }

	public virtual void Reset() { }

	public virtual byte ReturnByte(byte input) { }

	private void SetKey(byte[] keyBytes) { }

}
