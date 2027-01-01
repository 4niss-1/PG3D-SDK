namespace Org.BouncyCastle.Crypto.Macs;

public class SipHash : IMac
{
	protected readonly int c; //Field offset: 0x10
	protected readonly int d; //Field offset: 0x14
	protected long k0; //Field offset: 0x18
	protected long k1; //Field offset: 0x20
	protected long v0; //Field offset: 0x28
	protected long v1; //Field offset: 0x30
	protected long v2; //Field offset: 0x38
	protected long v3; //Field offset: 0x40
	protected long m; //Field offset: 0x48
	protected int wordPos; //Field offset: 0x50
	protected int wordCount; //Field offset: 0x54

	public virtual string AlgorithmName
	{
		 get { } //Length: 123
	}

	public SipHash() { }

	public SipHash(int c, int d) { }

	protected virtual void ApplySipRounds(int n) { }

	public virtual void BlockUpdate(byte[] input, int offset, int length) { }

	public virtual long DoFinal() { }

	public virtual int DoFinal(byte[] output, int outOff) { }

	public virtual string get_AlgorithmName() { }

	public virtual int GetMacSize() { }

	public virtual void Init(ICipherParameters parameters) { }

	protected virtual void ProcessMessageWord() { }

	public virtual void Reset() { }

	protected static long RotateLeft(long x, int n) { }

	public virtual void Update(byte input) { }

}
