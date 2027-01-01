namespace Org.BouncyCastle.Crypto.Macs;

public class HMac : IMac
{
	private const byte IPAD; //Field offset: 0x0
	private const byte OPAD; //Field offset: 0x0
	private readonly IDigest digest; //Field offset: 0x10
	private readonly int digestSize; //Field offset: 0x18
	private readonly int blockLength; //Field offset: 0x1C
	private IMemoable ipadState; //Field offset: 0x20
	private IMemoable opadState; //Field offset: 0x28
	private readonly byte[] inputPad; //Field offset: 0x30
	private readonly byte[] outputBuf; //Field offset: 0x38

	public virtual string AlgorithmName
	{
		 get { } //Length: 100
	}

	public HMac(IDigest digest) { }

	public virtual void BlockUpdate(byte[] input, int inOff, int len) { }

	public virtual int DoFinal(byte[] output, int outOff) { }

	public virtual string get_AlgorithmName() { }

	public virtual int GetMacSize() { }

	public virtual IDigest GetUnderlyingDigest() { }

	public virtual void Init(ICipherParameters parameters) { }

	public virtual void Reset() { }

	public virtual void Update(byte input) { }

	private static void XorPad(byte[] pad, int len, byte n) { }

}
