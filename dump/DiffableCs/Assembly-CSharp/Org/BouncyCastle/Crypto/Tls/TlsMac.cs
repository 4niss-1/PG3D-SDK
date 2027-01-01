namespace Org.BouncyCastle.Crypto.Tls;

public class TlsMac
{
	protected readonly TlsContext context; //Field offset: 0x10
	protected readonly byte[] secret; //Field offset: 0x18
	protected readonly IMac mac; //Field offset: 0x20
	protected readonly int digestBlockSize; //Field offset: 0x28
	protected readonly int digestOverhead; //Field offset: 0x2C
	protected readonly int macLength; //Field offset: 0x30

	public virtual byte[] MacSecret
	{
		 get { } //Length: 5
	}

	public virtual int Size
	{
		 get { } //Length: 4
	}

	public TlsMac(TlsContext context, IDigest digest, byte[] key, int keyOff, int keyLen) { }

	public virtual byte[] CalculateMac(long seqNo, byte type, byte[] message, int offset, int length) { }

	public virtual byte[] CalculateMacConstantTime(long seqNo, byte type, byte[] message, int offset, int length, int fullLength, byte[] dummyData) { }

	public virtual byte[] get_MacSecret() { }

	public virtual int get_Size() { }

	protected virtual int GetDigestBlockCount(int inputLength) { }

	protected virtual byte[] Truncate(byte[] bs) { }

}
